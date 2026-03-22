using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerSkillManage : UICareerBase
{
    public enum ManageType
    {
        Forget,
        Select,
    }

    public Text _count;
    public GameObject _forgetTitle, _selectTitle;
    public UIScrollViewLayoutGroup _skills;
    public GameObject _btnForget;

    protected GameObject _targetBtn;
    protected List<EMTeamMember.MemberSkill> _skillsData;
    protected List<int> _skillDisabled;

    private ManageType _type;
    private EMCareerRole _role;
    private Action _callback;

    protected override void Update()
    {
        base.Update();

        if(_type == ManageType.Forget)
            Utility.SetActive(_targetBtn, _skills.SelectedIndex >= 0);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _type = ManageType.Forget;

        if (argument.Length > 0)
            _type = (ManageType)argument[0];

        _forgetTitle.SetActive(_type == ManageType.Forget);
        _selectTitle.SetActive(_type == ManageType.Select);

        if (argument.Length > 1)
            _callback = argument[1] as Action;

        _role = GameManager.Instance._careerGame._player;
        if(argument.Length > 2)
            _role = argument[2] as EMCareerRole;

        _skillsData = _role._skills;
        _skillDisabled = new List<int>();
        if (_type == ManageType.Select && argument.Length > 3)
        {
            int targetHero = int.Parse(argument[3].ToString());
            if (targetHero > 0)
            {
                CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion((uint)targetHero);
                List<EMCharacter> characters = new List<EMCharacter>();
                foreach (var role in cfg._role)
                {
                    characters.Add(role._role);
                }
                for (int i =0; i < _role._skills.Count; i ++)
                {
                    if (_role._skills[i].hero > 0)
                    {
                        if(_role._skills[i].hero != targetHero)
                            _skillDisabled.Add(i);
                    }
                    else
                    {
                        if (!characters.Contains(_role._skills[i].character))
                        {
                            _skillDisabled.Add(i);
                        }
                    }
                }
            }
        }

        switch (_type)
        {
            case ManageType.Forget:
                _targetBtn = _btnForget;
                break;
            case ManageType.Select:
                Utility.SetActive(_btnForget, false);
                break;
        }

        _count.text = _skillsData.Count + "/" + GameManager.Instance._careerGame._player._skillLimit;
        _skills.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSkillItemUpdate), _skillsData.Count);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    bool OnSkillItemUpdate(int index, GameObject item)
    {
        if (index >= _skillsData.Count)
            return false;

        item.name = index.ToString();
        item.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(22, 0);
        item.transform.GetChild(0).Find("Disabled").gameObject.SetActive(_skillDisabled.Contains(index));
        item.GetComponentInChildren<UIHeroSkillItem>().Show(_skillsData[index]);

        return true;
    }

    public EMTeamMember.MemberSkill GetSelectedSkill()
    {
        if (_skills.SelectedIndex < _skillsData.Count && _skills.SelectedIndex >= 0)
            return _skillsData[_skills.SelectedIndex];

        return null;
    }

    public void OnSkillClick(GameObject item)
    {
        int index = int.Parse(item.name);

        if (_skillDisabled.Contains(index))
            return;

        _skills.SelectedIndex = index;
    }

    public void OnSkillEnter(RectTransform rect)
    {
        rect.anchoredPosition = Vector2.zero;
    }

    public void OnSkillExit(RectTransform rect)
    {
        rect.anchoredPosition = new Vector2(22, 0);
    }

    public void OnSkillForget()
    {
        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();

        UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
        dataItem._content = "STRINGS.UI.CAREERUI.SKILLMANAGE.TOFORGET";
        dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
        dataItem._choices = new List<string>();
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CONFIRM"));
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CANCEL"));

        dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();
        UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
        action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action1._method = new UICareerDialogueCustom.OnDialogComplete(OnConfirm_Forget);
        dataItem._choiceEffect.Add(action1);

        UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
        action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action2._method = null;
        dataItem._choiceEffect.Add(action2);

        data.Add(dataItem);
        UICareerDialogueCustom.ShowTop(data, null);
    }

    void OnConfirm_Forget(bool value)
    {
        if (null != _role && _role is EMCareerPlayer)
        {
            int index = _skills.SelectedIndex;
            if (index >= 0 && index <= GameManager.Instance._careerGame._player._skills.Count)
            {
                GameManager.Instance._careerGame._player.RemoveSkill(index);

                if (null == _callback)
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillManage, UIManager.CanvasType.top, _type);
                else
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillManage, UIManager.CanvasType.top, _type, _callback);
            }

            UIManager.Instance.RefreshActiveUI();
            ShowBottomBar();
        }
    }

    public void OnSkillSelect()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerSkillManage, UIManager.CanvasType.top);
    }

    void OnClickEsc()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.D) && _type == ManageType.Forget)
        {
            OnSkillForget();
        }
        else if(Input.GetKeyDown(KeyCode.Escape))
        {
            OnClickEsc();
        }

        return true;
    }
}
