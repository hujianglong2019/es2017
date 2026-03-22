using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using NodeCanvas.DialogueTrees;
using DG.Tweening;
using System.Text.RegularExpressions;
using XL.Game.Language;

public class UICareerDialogue : UICareerBase
{
    public DialogueTreeController _dialogueTreeController;

    void OnStartDialogueByID(DialogueTree dialogue, Action callback)
    {
        if (null != dialogue)
        {
            OnStartDialogue(dialogue, "", (b) => { if (null != callback) callback(); });
        }
    }

    void OnStartDialogue(DialogueTree dialogue, string actorName, Action<bool> callback = null)
    {
        if (dialogue != null)
        {
            if (gameObject.activeSelf)
            {
                _dialogueTreeController.StopBehaviour();
            }
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerDialogue, UIManager.CanvasType.normal);
            if (actorName != "")
                _dialogueTreeController.name = actorName;
            _dialogueTreeController.graph = dialogue;
            _dialogueTreeController.StartDialogue((b)=> {

                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerDialogue, UIManager.CanvasType.normal);
                if (null != callback)
                    callback(b);

                if (!b)
                {
                    Utility.LogError("DialogueTree end excpetion!" + dialogue.name);
                }
            });
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        Start();

        EMCareerGameRender.Instance.ShowPersons(false);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
        //if (UIManager.Instance._careerUICount == 0)
        EMCareerGameRender.Instance.ShowPersons(true);
    }

    [System.Serializable]
    public class SubtitleDelays
    {
        public float characterDelay = 0.05f;
        public float sentenceDelay = 0.5f;
        public float commaDelay = 0.1f;
        public float finalDelay = 1.2f;
    }

    public GameObject _nameBg, _noNameBg;

    //Options...
    [Header("Input Options")]
    public bool skipOnInput;
    public bool waitForInput;

    //Group...
    [Header("Subtitles")]
    public RectTransform subtitlesGroup;
    public Text actorSpeech;
    public Text actorName;
    public RectTransform actorNameRect, actorNameBgRect;
    public Image actorPortrait;
    public RectTransform waitInputIndicator;
    public SubtitleDelays subtitleDelays = new SubtitleDelays();
    public List<AudioClip> typingSounds;

    //Group...
    [Header("Multiple Choice")]
    public RectTransform optionsGroup;
    public Button optionButton;
    private Dictionary<Button, int> cachedButtons;
    private Vector2 originalSubsPosition;
    private bool isWaitingChoice;

    private AudioSource _localSource;
    private AudioSource localSource
    {
        get { return _localSource != null ? _localSource : _localSource = gameObject.AddComponent<AudioSource>(); }
    }

    protected override void Awake()
    {
        base.Awake();
        _nameBg.SetActive(false);
        optionsGroup.gameObject.SetActive(false);
        optionButton.gameObject.SetActive(false);
    }

    public void InitListen()
    {
        ModDialogManager.OnStartDialogue += OnStartDialogue;
        ModDialogManager.OnStartDialogueByID += OnStartDialogueByID;
    }

    void OnEnable()
    {
        DialogueTree.OnDialogueStarted += OnDialogueStarted;
        DialogueTree.OnDialoguePaused += OnDialoguePaused;
        DialogueTree.OnDialogueFinished += OnDialogueFinished;
        DialogueTree.OnSubtitlesRequest += OnSubtitlesRequest;
        DialogueTree.OnMultipleChoiceRequest += OnMultipleChoiceRequest;
    }

    void OnDisable()
    {
        DialogueTree.OnDialogueStarted -= OnDialogueStarted;
        DialogueTree.OnDialoguePaused -= OnDialoguePaused;
        DialogueTree.OnDialogueFinished -= OnDialogueFinished;
        DialogueTree.OnSubtitlesRequest -= OnSubtitlesRequest;
        DialogueTree.OnMultipleChoiceRequest -= OnMultipleChoiceRequest;

        StopTypeSound();
    }

    void Start()
    {
        //subtitlesGroup.gameObject.SetActive(false);
        //_nameBg.SetActive(false);
        //optionsGroup.gameObject.SetActive(false);
        //optionButton.gameObject.SetActive(false);
        //waitInputIndicator.gameObject.SetActive(false);
        originalSubsPosition = subtitlesGroup.transform.position;
    }

    void LateUpdate()
    {
        if(_nameBg.activeSelf)
        {
            actorNameRect.anchoredPosition = new Vector2(-20, 0);
            float width = actorNameRect.sizeDelta.x + 80;
            if (width < 200) width = 200;
            actorNameBgRect.sizeDelta = new Vector2(width, actorNameBgRect.sizeDelta.y);
        }
    }

    void OnDialogueStarted(DialogueTree dlg)
    {

    }

    void OnDialoguePaused(DialogueTree dlg)
    {
        subtitlesGroup.gameObject.SetActive(false);
        optionsGroup.gameObject.SetActive(false);
    }

    void OnDialogueFinished(DialogueTree dlg)
    {
        subtitlesGroup.gameObject.SetActive(false);
        optionsGroup.gameObject.SetActive(false);
        if (cachedButtons != null)
        {
            foreach (var tempBtn in cachedButtons.Keys)
            {
                if (tempBtn != null)
                {
                    Destroy(tempBtn.gameObject);
                }
            }
            cachedButtons = null;
        }
    }

    void OnSubtitlesRequest(SubtitlesRequestInfo info)
    {
        this.GetComponent<RectTransform>().SetAsLastSibling();
        _info = info;
        StartCoroutine(Internal_OnSubtitlesRequestInfo(info));
    }

    private SubtitlesRequestInfo _info;
    public void Skip()
    {
        if (null != _info)
        {
            StopAllCoroutines();
            //subtitlesGroup.gameObject.SetActive(false);
            _info.Continue();
        }
    }

    public static string GetPatternTextPara(string text, string key)
    {
        string pattern = @"\{.*?\}";
        Regex rgx = new Regex(pattern, RegexOptions.IgnoreCase);
        while (true)
        {
            Match matche = rgx.Match(text);
            if (matche == null || matche.Value == "")
                break;

            string[] para = matche.Value.Replace("{", "").Replace("}", "").Split(':');
            string replaceWord = "";
            if (para.Length > 1)
            {
                if (para[0] ==  key)
                {
                    return para[1];
                }
            }
            text = text.Replace(matche.Value, replaceWord);
        }
        return "";
    }
    public static string GetPatternText(string text)
    {
        string pattern = @"\{.*?\}";
        Regex rgx = new Regex(pattern, RegexOptions.IgnoreCase);
        while (true)
        {
            Match matche = rgx.Match(text);
            if (matche == null || matche.Value == "")
                break;

            string[] para = matche.Value.Replace("{", "").Replace("}", "").Split(':');
            string replaceWord = "";
            string keyColor = "";
            if (para.Length > 0)
            {
                if (para[0] == "player")
                {
                    if (para[1] == "nickname")
                    {
                        replaceWord = Language.Instance.GetText(GameManager.Instance._careerGame._player._nickName);
                    }
                    else if (para[1] == "name")
                    {
                        replaceWord = Language.Instance.GetText(GameManager.Instance._careerGame._player._name);
                    }
                    keyColor = "<color=#238BFF>";
                }
                else if (para[0] == "playerteam")
                {
                    if (para[1] == "name")
                    {
                        replaceWord = Language.Instance.GetText(GameManager.Instance._careerGame._player._teamName);
                    }
                    keyColor = "<color=#238BFF>";
                }
                else if (para[0] == "npc")
                {
                    uint id = 0;
                    if (uint.TryParse(para[1], out id))
                    {
                        CfgCareerNPC npc = GameManager.Instance._careerGame._npcManager.GetNpc(id);
                        if (npc != null && para[2] == "nickname")
                        {
                            replaceWord = Language.Instance.GetText(npc._roleData._nickName);
                        }
                        else if (npc != null && para[2] == "name")
                        {
                            replaceWord = Language.Instance.GetText(npc._roleData._name);
                        }
                    }
                    keyColor = "<color=#238BFF>";
                }
                else if (para[0] == "team")
                {
                    uint id = 0;
                    if (uint.TryParse(para[1], out id))
                    {
                        CfgCareerTeam team = GameManager.Instance._careerGame._teamManager.GetTeam(id);
                        if (team != null && para[2] == "name")
                        {
                            replaceWord = Language.Instance.GetText(team._name);
                        }
                    }
                    keyColor = "<color=#238BFF>";
                }
                else if (para[0] == "base")
                {
                    replaceWord = Language.Instance.GetText("STRINGS.UI.CAREERUI.COMMON.BASE");
                }
                else if (para[0] == "salary")
                {
                    string id = para[1];
                    int extroSalary = EMCareerRole.SNS_LEVEL_SALARY[GameManager.Instance._careerGame._player.SNSLevel - 1];
                    int salary = GameManager.Instance._careerGame._player.Salary;
                    if (id == "base")
                    {
                        replaceWord = salary.ToString() + "G";
                    }
                    else if (id == "sns")
                    {
                        replaceWord = extroSalary.ToString() + "G"; 
                    }
                    else if (id == "all")
                    {
                        replaceWord = (salary + extroSalary).ToString() + "G";
                    }
                    keyColor = "<color=#FFCF39>";
                }
                else if(para[0] == "ability")
                {
                    uint id = 0;
                    if (uint.TryParse(para[1], out id))
                    {
                        if(id==0)
                        {
                            replaceWord = Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY_DIG.QUALITY");
                        }
                        else if (id == 1)
                        {
                            replaceWord = Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY_DIG.INTELLIGENCE");
                        }
                        else if (id == 2)
                        {
                            replaceWord = Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY_DIG.STAMINA");
                        }
                        else if (id == 3)
                        {
                            replaceWord = Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY_DIG.AESTHETIC");
                        }
                        else if (id == 4)
                        {
                            replaceWord = Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY_DIG.LABOUR");
                        }
                    }
                    keyColor = "<color=#FFCF39>";
                }
                else if(para[0] == "nextmatch")
                {
                    bool matchExits = false;
                    CfgCareerTeam cfgTeam = null;
                    DateTime time = GameManager.Instance._careerGame.CurrentDate;
                    int days = 0;
                    while (true)
                    {
                        days++;
                        time = time.AddDays(1);
                        if (time > GameManager.Instance._careerGame._scheduleManager.EndDay)
                            break;

                        CfgCareerScheduleDay cfg = GameManager.Instance._careerGame._scheduleManager.GetScheduleOfTheDay(time);
                        if (null != cfg)
                        {
                            foreach (var item in cfg._schedules)
                            {
                                if (item._type == EMCareerScheduleType.Event)
                                {
                                    foreach (var e in item._events)
                                    {
                                        if (e._type == CareerActionType.PlayMatch)
                                        {
                                            matchExits = true;
                                            cfgTeam = GameManager.Instance._careerGame._teamManager.GetTeam(e._team.ID);
                                            break;
                                        }
                                    }
                                }
                            }

                            if (matchExits)
                                break;
                        }
                    }

                    if (para[1] == "dayleft")
                    {
                        replaceWord = days.ToString();
                    }
                    else if(para[1] == "team")
                    {
                        if (null != cfgTeam)
                            replaceWord = Language.Instance.GetText(cfgTeam._name);
                    }
                    else if(para[1] == "top")
                    {
                        if (null != cfgTeam && cfgTeam._members.Length > 0)
                            replaceWord = Language.Instance.GetText(cfgTeam._members[0]._nickName);
                    }
                    else if (para[1] == "jug")
                    {
                        if (null != cfgTeam && cfgTeam._members.Length > 1)
                            replaceWord = Language.Instance.GetText(cfgTeam._members[1]._nickName);
                    }
                    else if (para[1] == "mid")
                    {
                        if (null != cfgTeam && cfgTeam._members.Length > 2)
                            replaceWord = Language.Instance.GetText(cfgTeam._members[2]._nickName);
                    }
                    else if (para[1] == "adc")
                    {
                        if (null != cfgTeam && cfgTeam._members.Length > 3)
                            replaceWord = Language.Instance.GetText(cfgTeam._members[3]._nickName);
                    }
                    else if (para[1] == "sup")
                    {
                        if (null != cfgTeam && cfgTeam._members.Length > 4)
                            replaceWord = Language.Instance.GetText(cfgTeam._members[4]._nickName);
                    }
                }
                else if (para[0] == "herotype")
                {
                    switch(para[1])
                    {
                        case "Fighter":
                            replaceWord = Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_FIGHTERS");
                            break;
                        default:
                            replaceWord = Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + para[1]);
                            break;
                    }
                }
                else if(para[0] == "herotalentskilllevel")
                {
                    replaceWord = Language.Instance.GetText("STRINGS.UI.MOBA_BP.HEROLEVEL" + para[1]);
                }
            }

            if(!string.IsNullOrEmpty(replaceWord) && !string.IsNullOrEmpty(keyColor))
            {
                replaceWord = keyColor + replaceWord + "</color>";
            }

            text = text.Replace(matche.Value, replaceWord);
        }

        return text;
    }

    IEnumerator Internal_OnSubtitlesRequestInfo(SubtitlesRequestInfo info)
    {
        //先显示了效果，再执行的行为，所以这里锁住一下
        while (!CanNext())
        {
            yield return null;
        }

        var text = Language.Instance.GetText(info.statement.text);
        text = GetPatternText(text);

        //记录要处理的颜色信息
        string[] colorContent = null;
        string[] colors = null;
        List<Position2Int> colorIndex = Utility.GetColorIndexGroup(text, ref colorContent, ref colors);

        var audio = info.statement.audio;
        var actor = info.actor;

        subtitlesGroup.gameObject.SetActive(true);
        actorSpeech.text = "";
        subtitlesGroup.GetComponent<CanvasGroup>().DOFade(1, 0.2F);

        string name = "";
        Sprite sprite = null;
        if(info.statement.isPlayer)
        {
            name = Language.Instance.GetText(GameManager.Instance._careerGame._player._nickName);
            sprite = GameManager.Instance._careerGame._player.GetRoleHalfImage();
        }
        else
        {
            CfgCareerNPC npc = GameManager.Instance._careerGame._npcManager.GetNpc(info.statement.npc);
            if(null != npc)
            {
                name = Language.Instance.GetText(npc._roleData._nickName);
                sprite = npc._roleData._imageHalf;
            }
            else if(!string.IsNullOrEmpty(info.statement.replacedName))
            {
                name = Language.Instance.GetText(info.statement.replacedName);
            }
        }

        bool noName = string.IsNullOrEmpty(name);
        Utility.SetActive(_nameBg, !noName);
        //Utility.SetActive(_noNameBg, noName);

        actorName.text = name;
        actorSpeech.color = actor.dialogueColor;

        actorPortrait.gameObject.SetActive(sprite != null);
        actorPortrait.sprite = sprite;

        yield return null; //等一帧输入

        if (audio != null)
        {
            var actorSource = actor.transform != null ? actor.transform.GetComponent<AudioSource>() : null;
            var playSource = actorSource != null ? actorSource : localSource;
            playSource.clip = audio;
            playSource.Play();
            actorSpeech.text = text;
            var timer = 0f;
            while (timer < audio.length)
            {
                if (skipOnInput && Input.anyKeyDown)
                {
                    playSource.Stop();
                    break;
                }
                timer += Time.deltaTime;
                yield return null;
            }
        }

        if (audio == null)
        {
            var tempText = "";
            var inputDown = false;
            if (skipOnInput)
            {
                StartCoroutine(CheckInput(() => { inputDown = true; }));
            }

            PlayTypeSound();

            //无颜色信息
            if (colorIndex.Count == 0)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    if (skipOnInput && inputDown)
                    {
                        actorSpeech.text = text;
                        yield return null;
                        break;
                    }

                    if (subtitlesGroup.gameObject.activeSelf == false)
                    {
                        yield break;
                    }

                    char c = text[i];
                    tempText += c;
                    if (c == '\\')
                        continue;
                    yield return StartCoroutine(DelayPrint(subtitleDelays.characterDelay));
                    //PlayTypeSound();
                    if (c == '.' || c == '!' || c == '?')
                    {
                        yield return StartCoroutine(DelayPrint(subtitleDelays.sentenceDelay));
                        //PlayTypeSound();
                    }
                    if (c == ',')
                    {
                        yield return StartCoroutine(DelayPrint(subtitleDelays.commaDelay));
                        //PlayTypeSound();
                    }

                    actorSpeech.text = tempText;
                }
            }
            //有颜色
            else
            {
                for (int i = 0; i < text.Length; i++)
                {
                    if (skipOnInput && inputDown)
                    {
                        actorSpeech.text = text;
                        yield return null;
                        break;
                    }

                    int index = -1;
                    for (int n = 0; n < colorIndex.Count; n++)
                    {
                        if(i >= colorIndex[n].x && i <= colorIndex[n].y)
                        {
                            index = n;
                            break;
                        }
                    }

                    //非变色文字
                    if (index < 0)
                    {
                        yield return StartCoroutine(DelayPrint(subtitleDelays.characterDelay));
                        tempText = text.Substring(0, i);
                    }
                    //变色文字
                    else
                    {
                        if (i - colorIndex[index].x < colors[index].Length || i + 8 > colorIndex[index].y)
                            continue;

                        yield return StartCoroutine(DelayPrint(subtitleDelays.characterDelay));
                        if(i - colorIndex[index].x - colors[index].Length + 1 < colorContent[index].Length)
                            tempText = (colorIndex[index].x > 0 ? text.Substring(0, colorIndex[index].x) : "") + colors[index] + colorContent[index].Substring(0, i - colorIndex[index].x - colors[index].Length + 1) + "</color>";
                    }
                    actorSpeech.text = tempText;
                }
                actorSpeech.text = text;
            }

            if (!waitForInput)
            {
                yield return StartCoroutine(DelayPrint(subtitleDelays.finalDelay));
            }
        }

        if (waitForInput)
        {
            waitInputIndicator.gameObject.SetActive(true);
            while (!Input.anyKeyDown)
            {
                yield return null;
            }
            while (!CanNext())
            {
                yield return null;
            }
            waitInputIndicator.gameObject.SetActive(false);
        }

        yield return null;
        subtitlesGroup.gameObject.SetActive(false);
        info.Continue();
    }

    void PlayTypeSound()
    {
        if (typingSounds.Count > 0)
        {
            var sound = typingSounds[UnityEngine.Random.Range(0, typingSounds.Count)];
            if (sound != null)
            {
                localSource.PlayOneShot(sound, UnityEngine.Random.Range(0.6f, 1f));
            }
        }
    }

    void StopTypeSound()
    {
        localSource.Stop();
    }

    IEnumerator CheckInput(System.Action Do)
    {
        while (!Input.anyKeyDown)
        {
            yield return null;
        }

        while (!CanNext())
        {
            yield return null;
        }

        Do();
    }

    bool CanNext()
    {
        if (UIManager.Instance._careerResult != null && UIManager.Instance._careerResult.gameObject.activeSelf)
            return false;

        UICareerSNSPhone phone = UIManager.Instance.GetUI(UIModelName.CareerSNSPhone, UIManager.CanvasType.bottom) as UICareerSNSPhone;

        if (phone != null && phone.gameObject.activeSelf && !phone.DialogCanNext())
            return false;

        return true;
    }

    IEnumerator DelayPrint(float time)
    {
        var timer = 0f;
        while (timer < time)
        {
            timer += Time.deltaTime;
            yield return null;
        }
    }

    void OnMultipleChoiceRequest(MultipleChoiceRequestInfo info)
    {
        this.GetComponent<RectTransform>().SetAsLastSibling();
        actorPortrait.gameObject.SetActive(false);
        optionsGroup.gameObject.SetActive(true);
        optionsGroup.GetComponent<CanvasGroup>().alpha = 0F;
        optionsGroup.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

        cachedButtons = new Dictionary<Button, int>();
        int i = 0;
        foreach (KeyValuePair<IStatement, int> pair in info.options)
        {
            var btn = (Button)Instantiate(optionButton);
            btn.gameObject.SetActive(true);
            btn.transform.SetParent(optionButton.transform.parent, false);
            btn.GetComponentInChildren<Text>().text = (GetPatternText(Language.Instance.GetText(pair.Key.text)));
            cachedButtons.Add(btn, pair.Value);
            btn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, () => { Finalize(info, cachedButtons[btn]); });
            i++;
        }

        if (info.showLastStatement)
        {
            subtitlesGroup.gameObject.SetActive(true);
        }

        if (info.availableTime > 0)
        {
            StartCoroutine(CountDown(info));
        }
    }

    IEnumerator CountDown(MultipleChoiceRequestInfo info)
    {
        isWaitingChoice = true;
        var timer = 0f;
        while (timer < info.availableTime)
        {
            if (isWaitingChoice == false)
            {
                yield break;
            }
            timer += Time.deltaTime;
            SetMassAlpha(optionsGroup, Mathf.Lerp(1, 0, timer / info.availableTime));
            yield return null;
        }

        if (isWaitingChoice)
        {
            Finalize(info, info.options.Values.Last());
        }
    }

    void Finalize(MultipleChoiceRequestInfo info, int index)
    {
        isWaitingChoice = false;
        SetMassAlpha(optionsGroup, 1f);
        optionsGroup.gameObject.SetActive(false);
        if (info.showLastStatement)
        {
            subtitlesGroup.gameObject.SetActive(false);
            subtitlesGroup.transform.position = originalSubsPosition;
        }
        foreach (var tempBtn in cachedButtons.Keys)
        {
            Destroy(tempBtn.gameObject);
        }
        info.SelectOption(index);
    }

    void SetMassAlpha(RectTransform root, float alpha)
    {
        foreach (var graphic in root.GetComponentsInChildren<CanvasRenderer>())
        {
            graphic.SetAlpha(alpha);
        }
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }
}
