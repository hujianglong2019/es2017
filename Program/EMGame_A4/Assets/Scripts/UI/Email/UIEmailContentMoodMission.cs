using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentMoodMission : UIEmailContentItem
{
    public Text _dialog;
    public Text _changeText;
    public Image _changeColor;
    public Image _face;
    public Text _moodDesc;
    public Text _days;
    public Text _activityName;
    public Image _activityIcon;
    public UITeamMemberHead _builder;
    public UITeamMemberHead _joiner;
    protected List<UITeamMemberHead> _joinersList;

    private LuaManager.CfgTeamBuilding plan = new LuaManager.CfgTeamBuilding();
    private Color red = new Color(253 / 255f, 110 / 255f, 110 / 255f, 128 / 255f);
    private Color gray = new Color(143 / 255f, 143 / 255f, 143 / 255f, 128 / 255f);

    void Awake()
    {
        _joinersList = new List<UITeamMemberHead>();
        _joinersList.Add(_joiner);
    }

    void NullReference(string source)
    {
        Utility.LogError(source + " is null");
        _data.Responed = true;
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        if (_data.Responed)
        {
            _confirm.interactable = false;
            _confirmShineBG.gameObject.SetActive(false);
        }
        else
        {
            _confirm.interactable = true;
            _confirmShineBG.gameObject.SetActive(true);
        }

        EmailData.ComprehensiveMood moodData = _data.data as EmailData.ComprehensiveMood;

        if (null == moodData)
        {
            NullReference("moodData");
            return;
        }

        if (null == moodData.plan || null == moodData.plan.members || 0 == moodData.plan.members.Count)
        {
            NullReference("moodData Plan");
            return;
        }

        plan = LuaManager.Instance.GetCfgTeamBuilding(moodData.plan.id);

        if (null == plan)
        {
            NullReference("plan");
            return;
        }

        try
        {
            string winText = "";
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(moodData.plan.members[0]);//调解者
            if (moodData._isSucced)
            {
                if (moodData._isBig)
                {
                    winText = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MOODMISSIONBIGSUCCEED");
                    _changeText.ShowText("STRINGS.UI.EMAIL.TEAMBUILDING.ELIMINATE");
                    _changeColor.GetComponent<Image>().color = Color.green;
                    _days.transform.parent.gameObject.SetActive(false);
                }
                else
                {
                    winText = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MOODMISSIONSMALLSUCCEED");
                    _changeText.ShowText("STRINGS.CONFIG.EMOTION.WAITANDSEE");
                    _changeColor.GetComponent<Image>().color = gray;
                    _days.transform.parent.gameObject.SetActive(true);
                    if (moodData.emotion.type == EventEmotionType.Salary)
                        _days.ShowText(Utility.GetMoneyWithSymbol(Convert.ToInt64(moodData.param), GameConst.CurrencyType(), false));
                    else
                        _days.ShowText(moodData.param.ToString() + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS"));
                }
            }
            else
            {
                _changeText.ShowText("STRINGS.CONFIG.EMOTION.ANGRY");
                _changeColor.GetComponent<Image>().color = red;
                winText = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MOODMISSIONFAILED");
                _days.transform.parent.gameObject.SetActive(false);
            }


            winText = string.Format(winText, Language.Instance.GetText("STRINGS.CONFIG.EMOTION." + moodData.emotion.type.ToString().ToUpper ()), member._data.nickName);
            _dialog.text = winText;

            string emotionDesc = "";
            if (moodData.emotion.state == EventEmotionState.Angry)//愤怒
            {
                _face.sprite = ResourceManager.FindSprite("UI/common", "face_10");
                emotionDesc = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MOODANGRY");
            }
            else
            {
                if (moodData.emotion.waitAndSee)//观望
                {
                    _face.sprite = ResourceManager.FindSprite("UI/common", "face_7");
                    emotionDesc = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MOODWAITANDSEE");
                }
                else//不满
                {
                    _face.sprite = ResourceManager.FindSprite("UI/common", "face_9");
                    emotionDesc = Language.Instance.GetText("STRINGS.UI.EMAIL.TEAMBUILDING.MOODDISCONTENT");
                }
            }
            emotionDesc = string.Format(emotionDesc, Language.Instance.GetText("STRINGS.CONFIG.EMOTION." + moodData.emotion.type.ToString().ToUpper()));
            _moodDesc.ShowText(emotionDesc);
            _activityIcon.sprite = ResourceManager.FindSprite("UI", plan.icon);
            _activityName.ShowText(plan.name);

            EMTeamMember joiner = GameManager.Instance._game.GetTeamMember(moodData.plan.members[1]);
            _joiner.Show(joiner);
            _builder.Show(member);
        }
        catch(Exception e)
        {
            NullReference(e.Message);
        }
    }

}