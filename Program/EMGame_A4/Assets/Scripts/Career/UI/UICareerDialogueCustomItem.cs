using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using NodeCanvas.DialogueTrees;
using XL.Game.Language;
using DG.Tweening;

public class UICareerDialogueCustomItem : MonoBehaviour
{
    [System.Serializable]
    public class SubtitleDelays
    {
        public float characterDelay = 0.05f;
        public float sentenceDelay = 0.5f;
        public float commaDelay = 0.1f;
        public float finalDelay = 1.2f;
    }

    protected List<UICareerDialogueCustom.DialogData> _data;

    public UICareerNPCAppointment _appointment;

    //Options...
    [Header("Input Options")]
    public bool skipOnInput;
    public bool waitForInput;

    //Group...
    [Header("Subtitles")]
    public RectTransform subtitlesGroup;
    public Text actorSpeech;
    public Text actorName;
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

    public bool inited
    {
        private set;
        get;
    }

    public UIManager.CanvasType canvasType
    {
        private set;
        get;
    }

    //结束后不触发其他dialog的激活
    public bool _single;

    protected int _index;
    protected List<string> _stringParams;

    protected UICareerDialogueCustom.OnDialogComplete _onComplete;
    protected bool _callbackBool;

    protected Action<UICareerDialogueCustomItem> _onEnd;

    public void Init(List<UICareerDialogueCustom.DialogData> data, UICareerDialogueCustom.OnDialogComplete callback, UIManager.CanvasType canvasType)
    {
        inited = true;
        _single = false;

        _data = data;
        _onComplete = callback;
        this.canvasType = canvasType;

        optionsGroup.gameObject.SetActive(false);
        optionButton.gameObject.SetActive(false);
        originalSubsPosition = subtitlesGroup.transform.position;
        cachedButtons = new Dictionary<Button, int>();
        for (int i = optionButton.transform.parent.childCount - 1; i > 0; i--)
        {
            Destroy(optionButton.transform.parent.GetChild(i).gameObject);
        }

        _index = 0;
        _stringParams = new List<string>();
        Utility.SetActive(_appointment.gameObject, false);
    }

    public void RegisterEndCallback(Action<UICareerDialogueCustomItem> callback)
    {
        _onEnd = callback;
    }

    public void Pause()
    {
        if(gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }

    public void Stop()
    {
        inited = false;
        _single = true;

        gameObject.SetActive(false);

        if (_appointment.gameObject.activeSelf)
        {
            _appointment.Hide();
            GameManager.Instance._careerGame.ProceedAppointment();
        }

        if (null != _onEnd)
            _onEnd(this);
    }

    public void Show(bool resume)
    {
        gameObject.SetActive(true);
        if(!resume)
            ShowNextDialog();
    }

    void ShowNextDialog()
    {
        Debug.Log(gameObject.name + " NextDialog " + _index);

        if (_index >= _data.Count)
        {
            EndDialog();
            return;
        }

        if (!gameObject.activeInHierarchy)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerDialogueCustom, canvasType);
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
        }

        UICareerDialogueCustom.DialogData data = _data[_index];
        switch (data._type)
        {
            case UICareerDialogueCustom.DialogDataType.Subtitles:
                StartCoroutine(Internal_OnSubtitlesRequestInfo(data));
                break;
            case UICareerDialogueCustom.DialogDataType.MultipleChoice:
                OnMultipleChoiceRequest(data);
                break;
            case UICareerDialogueCustom.DialogDataType.StartDialog:
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerDialogueCustom, this.canvasType);
                ModDialogManager.StartDialogue(data._dialog, new Action(NextDialog));
                break;
            case UICareerDialogueCustom.DialogDataType.OpenUITrainSelect:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTrainPlanSelect, UIManager.CanvasType.top, new UICareerHeroSelect.HeroSelectDeleget((hero) =>
                {
                    uint heroID;
                    if (uint.TryParse(hero, out heroID))
                    {
                        CfgChampionNew cfgTrainHero = GameManager.Instance._careerGame._championManager.GetChampion(heroID);
                        ModifyStringParam(0, Language.Instance.GetText(cfgTrainHero._name));
                    }
                    else
                    {
                        ModifyStringParam(0, Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + hero));
                    }
                    NextDialog();
                }));
                break;
            case UICareerDialogueCustom.DialogDataType.OpenUITrainResult:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTrainResult, UIManager.CanvasType.top, new Action(NextDialog));
                break;
            case UICareerDialogueCustom.DialogDataType.OpenUIPractice:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerPractice, UIManager.CanvasType.top,new Action(NextDialog));
                break;
            case UICareerDialogueCustom.DialogDataType.OpenPhone:
                _appointment.Show(new Action(NextDialog));
                break;
            case UICareerDialogueCustom.DialogDataType.OpenAllocatePoints:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerAllocatePoints, UIManager.CanvasType.top,new Action(NextDialog));
                break;
            case UICareerDialogueCustom.DialogDataType.TakeAction:
                
                if (null != data._action)
                    data._action();

                NextDialog();
                break;
        }
    }

    void NextDialog()
    {
        _index++;
        ShowNextDialog();
    }

    void EndDialog()
    {
        inited = false;

        gameObject.SetActive(false);

        if (_appointment.gameObject.activeSelf)
        {
            _appointment.Hide();
            GameManager.Instance._careerGame.ProceedAppointment();
        }

        if (null != _onEnd)
            _onEnd(this);

        if (null != _onComplete)
            _onComplete(_callbackBool);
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

    IEnumerator Internal_OnSubtitlesRequestInfo(UICareerDialogueCustom.DialogData info)
    {
        //先显示了效果，再执行的行为，所以这里锁住一下
        while (!CanNext())
        {
            yield return null;
        }
        string text = Language.Instance.GetText(info._content);
        if(_stringParams.Count>0)
        {
            text = string.Format(text, _stringParams.ToArray());
        }
        else
        {
            text = UICareerDialogue.GetPatternText(text);
        }
        
        //记录要处理的颜色信息
        string[] colorContent = null;
        string[] colors = null;
        List<Position2Int> colorIndex = Utility.GetColorIndexGroup(text, ref colorContent, ref colors);

        AudioClip audio = null;// info.statement.audio;
        //var actor = info.actor;

        subtitlesGroup.gameObject.SetActive(true);
        actorSpeech.text = "";
        subtitlesGroup.GetComponent<CanvasGroup>().DOFade(1, 0.2F);

        string name = "";
        Sprite sprite = null;

        CfgCareerNPC npc = GameManager.Instance._careerGame._npcManager.GetNpc(info._npc);
        if (null != npc)
        {
            sprite = npc._roleData._imageHalf;
        }

        //if(info.statement.isPlayer)
        //{
        //    name = LanguageManager.Instance.GetText(GameManager.Instance._careerGame._player._nickName);
        //    sprite = GameManager.Instance._careerGame._player.GetRoleHalfImage();
        //}
        //else
        //{
        //    CfgCareerNPC npc = GameManager.Instance._careerGame._npcManager.GetNpc(info._npc);
        //    if(null != npc)
        //    {
        //        name = Language.Instance.GetText(npc._nickName);
        //        sprite = npc._imageHalf;
        //    }
        //}

        actorName.text = name;
        //actorSpeech.color = actor.dialogueColor;

        actorPortrait.gameObject.SetActive(sprite != null);
        actorPortrait.sprite = sprite;

        yield return null; //等一帧输入

        if (audio != null)
        {
            //var actorSource = actor.transform != null ? actor.transform.GetComponent<AudioSource>() : null;
            //var playSource = actorSource != null ? actorSource : localSource;
            //playSource.clip = audio;
            //playSource.Play();
            //actorSpeech.text = text;
            //var timer = 0f;
            //while (timer < audio.length)
            //{
            //    if (skipOnInput && Input.anyKeyDown)
            //    {
            //        playSource.Stop();
            //        break;
            //    }
            //    timer += Time.deltaTime;
            //    yield return null;
            //}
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
                        if (i >= colorIndex[n].x && i <= colorIndex[n].y)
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
                        if (i - colorIndex[index].x - colors[index].Length + 1 < colorContent[index].Length)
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

        _index++;
        ShowNextDialog();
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

    IEnumerator DelayPrint(float time)
    {
        var timer = 0f;
        while (timer < time)
        {
            timer += Time.deltaTime;
            yield return null;
        }
    }

    void OnMultipleChoiceRequest(UICareerDialogueCustom.DialogData info)
    {
        if (!string.IsNullOrEmpty(info._content))
        {
            actorSpeech.text = Language.Instance.GetText(info._content);
            subtitlesGroup.GetComponent<CanvasGroup>().DOFade(1, 0.2F);
        }

        Utility.SetActive(actorPortrait.gameObject, false);
        subtitlesGroup.gameObject.SetActive(true);
        optionsGroup.gameObject.SetActive(true);
        optionsGroup.GetComponent<CanvasGroup>().alpha = 0F;
        optionsGroup.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

        cachedButtons = new Dictionary<Button, int>();
        int i = 0;
        for (int j = 0; j < info._choices.Count; j++)
        {
            var btn = (Button)Instantiate(optionButton);
            btn.gameObject.SetActive(true);
            btn.transform.SetParent(optionButton.transform.parent, false);
            btn.GetComponentInChildren<Text>().text = (UICareerDialogue.GetPatternText(LanguageManager.Instance.GetText(info._choices[j])));
            cachedButtons.Add(btn, 0);
            UICareerDialogueCustom.DialogAction da = info._choiceEffect[j];
            if (da._type == UICareerDialogueCustom.DialogActionType.TakeAction)
            {
                List<CfgCareerAction> actions = da._actions;
                btn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, () =>
                {
                    UICareerDialogueCustom.DialogData newData = new UICareerDialogueCustom.DialogData();
                    if (null != actions)
                    {
                        for (int k = 0; k < actions.Count; k++)
                        {
                            _callbackBool = EMCareerActionManager.TakeAction(actions[k]);// ,(null != da._actionCallback && k < da._actionCallback.Count) ? da._actionCallback[k] : null);
                            if (!_callbackBool)
                            {
                                newData._content = EMCareerActionManager.GetActionFailDesc(actions[k]);
                                break;
                            }

                            string desc = EMCareerActionManager.GetActionDesc(actions[k]);
                            if (!string.IsNullOrEmpty(desc))
                                newData._content += EMCareerActionManager.GetActionDesc(actions[k]);
                        }
                    }

                    if (!string.IsNullOrEmpty(newData._content))
                        _data.Insert(_index, newData);

                    foreach (var tempBtn in cachedButtons.Keys)
                    {
                        Destroy(tempBtn.gameObject);
                    }

                    ShowNextDialog();
                });
            }
            else if (da._type == UICareerDialogueCustom.DialogActionType.DoMethod)
            {
                btn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, () =>
                {
                    ShowNextDialog();

                    if (null != da._method)
                    {
                        da._method(_callbackBool);
                    }

                    foreach (var tempBtn in cachedButtons.Keys)
                    {
                        Destroy(tempBtn.gameObject);
                    }

                });
            }
            else if (da._type == UICareerDialogueCustom.DialogActionType.ChangeCallbackBool)
            {
                btn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, () =>
                {
                    _callbackBool = false;

                    foreach (var tempBtn in cachedButtons.Keys)
                    {
                        Destroy(tempBtn.gameObject);
                    }

                    ShowNextDialog();
                });
            }
            i++;
        }

        //if (info.showLastStatement)
        //{
        //    subtitlesGroup.gameObject.SetActive(true);
        //}

        //if (info.availableTime > 0)
        //{
        //    StartCoroutine(CountDown(info));
        //}

        _index++;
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
        //optionsGroup.gameObject.SetActive(false);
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

    void ModifyStringParam(int index, string str)
    {
        if (index >= _stringParams.Count)
        {
            for (int i = _stringParams.Count; i < index + 1; i++)
            {
                _stringParams.Add("");
            }
        }

        _stringParams[index] = str;
    }
}
