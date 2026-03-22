using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIHeroSkillResearch : UIBase
{
    public List<UITeamMemberHead> _members;
    public float _memberGap = 30;

    public GameObject _heroPanel, _heroWarning, _heroSelectPanel;
    public UIHeroPoolItem _heroIcon;

    public GameObject _levelPanel, _levelWarning;
    public List<UITeamTacticsDevelopResearchLevelItem> _levelItems;

    public GameObject _skillPanel, _skillWarning;
    public List<UIHeroSkillItem> _skillItems;

    public GameObject _coachPanel, _coachNo;
    public List<UIStaffHead> _coaches;
    public float _coachGap = 30;

    //public Button[] _styleBtn;
    public Text _summary;
    //public Text _confirmText;

    public GameObject _cost;
    public Text _costText;

    public UIHintCustom _confirmHint;
    public Button _confirmBtn;

    public RectTransform _scrollContent;

    public string _uiHeroSkillResearchPlayerElement
    {
        get;
        private set;
    }

    public string _uiHeroSkillResearchHeroElement
    {
        get;
        private set;
    }

    public string _uiHeroSkillResearchSkillElement
    {
        get;
        private set;
    }

    public string _uiHeroSkillResearchCoachElement
    {
        get;
        private set;
    }

    private int _selectMemberIndex;
    private string _selectHero;
    private int _selectLevel;
    private int _selectSkill;
    private int _selectCoachIndex;
    //private int _selectStyleIndex;

    private List<EMTeamMember.MemberSkillItem> _heroData, _skillData;

    EMTeamMember member
    {
        get
        {
            if(_selectMemberIndex >= 0)
            {
                return GameManager.Instance._game.GetTeamMember(GameManager.Instance._game.GetPlayerTeam()._data.members[_selectMemberIndex]);
            }
            return null;
        }
    }

    void InitLevelItem()
    {
        //Init level item
        for (int i = 0; i < 5; i++)
        {
            if (i >= _levelItems.Count)
            {
                UITeamTacticsDevelopResearchLevelItem item = Instantiate(_levelItems[0]);
                RectTransform template = _levelItems[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + (template.sizeDelta.y - 10) * i, template.anchoredPosition.y);
                _levelItems.Add(item);
            }

            _levelItems[i].gameObject.name = (i + 1).ToString();
        }
    }

    private void ShowMember()
    {
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        for(int i = 0; i < team._data.members.Count; i ++)
        {
            if(i >= _members.Count)
            {
                UITeamMemberHead member = Instantiate(_members[0]);
                RectTransform template = _members[0].GetComponent<RectTransform>();
                member.transform.SetParent(template.parent);
                member.transform.localPosition = Vector3.zero;
                member.transform.localScale = Vector3.one;
                member.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + (_memberGap + template.sizeDelta.x) * i, template.anchoredPosition.y);
                _members.Add(member);
            }

            Utility.SetActive(_members[i].gameObject, true);
            _members[i].name = i.ToString();
            _members[i].Show(GameManager.Instance._game.GetTeamMember(team._data.members[i]));
            _members[i].Selected(i == _selectMemberIndex);
            bool avaliable = !GameManager.Instance._game._researchManager.IsMemberResearching(team._data.members[i]);
            Utility.SetActive(_members[i].transform.Find("busy").gameObject, !avaliable);
            _members[i].GetComponent<Button>().enabled = avaliable;
        }
        for(int i = team._data.members.Count; i < _members.Count; i ++)
        {
            Utility.SetActive(_members[i].gameObject, false);
        }
    }

    private void ShowHero()
    {
        Utility.SetActive(_heroPanel, _selectMemberIndex >= 0);
        Utility.SetActive(_heroWarning, _selectMemberIndex < 0);

        if(string.IsNullOrEmpty(_selectHero))
        {
            Utility.SetActive(_heroSelectPanel, true);
            Utility.SetActive(_heroIcon.gameObject, false);
        }
        else
        {
            Utility.SetActive(_heroSelectPanel, false);
            Utility.SetActive(_heroIcon.gameObject, true);
            int heroId = 0;
            if (int.TryParse(_selectHero, out heroId))
                _heroIcon.Show(new EMTeamMember.MemberSkillData(heroId, 1), false, member, null, true);
            else
                _heroIcon.Show(null, false, member, _selectHero, true);
        }
    }

    private void ShowLevel()
    {
        bool enable = !string.IsNullOrEmpty(_selectHero);

        Utility.SetActive(_levelPanel, enable);
        Utility.SetActive(_levelWarning, !enable);

        if(enable)
        {
            if (_levelItems.Count < 5)
                InitLevelItem();

            for (int i = 1; i <= 5; i++)
            {
                _levelItems[i - 1].Show(i, _selectHero, member, _selectLevel == i);
            }
        }
    }

    private void ShowSkill()
    {
        bool enable = !string.IsNullOrEmpty(_selectHero);

        Utility.SetActive(_skillPanel, enable);
        Utility.SetActive(_skillWarning, !enable);

        if (enable)
        {
            //可用技巧类型
            List<EMMobaSkillType> avaliableSkillTypes = new List<EMMobaSkillType>();
            
            int heroID = 0;
            if(int.TryParse(_selectHero, out heroID))
            {
                foreach (var role in LuaManager.Instance._cfgGetHeroData(heroID).role)
                {
                    foreach(var type in LuaManager.Instance.GetMobaSkillTypeByHeroCharacter(role))
                    {
                        if (!avaliableSkillTypes.Contains(type))
                            avaliableSkillTypes.Add(type);
                    }
                }
            }
            else
            {
                avaliableSkillTypes.AddRange(LuaManager.Instance.GetMobaSkillTypeByHeroCharacter(_selectHero));
            }

            for (int i = 0; i < avaliableSkillTypes.Count; i++)
            {
                if(i >= _skillItems.Count)
                {
                    UIHeroSkillItem item = Instantiate(_skillItems[0]);
                    RectTransform template = _skillItems[0].GetComponent<RectTransform>();
                    item.transform.SetParent(template.parent);
                    item.transform.localScale = Vector3.one;
                    item.transform.localPosition = Vector3.zero;
                    item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + (template.sizeDelta.y + 2) * i, template.anchoredPosition.y);
                    _skillItems.Add(item);
                }

                _skillItems[i].gameObject.name = ((int)avaliableSkillTypes[i]).ToString();
                Utility.SetActive(_skillItems[i].gameObject, true);
                _skillItems[i].Show(new EMTeamMember.MemberSkill(avaliableSkillTypes[i], 1, 0, 0, EMCharacter.Assassin));
                _skillItems[i].Select(_selectSkill == (int)avaliableSkillTypes[i]);
            }
            for (int i = avaliableSkillTypes.Count; i < _skillItems.Count; i++)
            {
                Utility.SetActive(_skillItems[i].gameObject, false);
            }
        }
    }

    private void ShowCoach()
    {
        if(GameManager.Instance._game._staffManager.coaches.Count <= 0)
        {
            Utility.SetActive(_coachPanel, false);
            Utility.SetActive(_coachNo, true);
            return;
        }
        else
        {
            Utility.SetActive(_coachPanel, true);
            Utility.SetActive(_coachNo, false);

            for (int i = 0; i < GameManager.Instance._game._staffManager.coaches.Count; i++)
            {
                if(i >= _coaches.Count)
                {
                    UIStaffHead coach = Instantiate(_coaches[0]);
                    RectTransform template = _coaches[0].GetComponent<RectTransform>();
                    coach.transform.SetParent(template.parent);
                    coach.transform.localPosition = Vector3.zero;
                    coach.transform.localScale = Vector3.one;
                    coach.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + (_coachGap + template.sizeDelta.x) * i, template.anchoredPosition.y);
                    _coaches.Add(coach);
                }
                Utility.SetActive(_coaches[i].gameObject, true);
                _coaches[i].name = i.ToString();
                _coaches[i].Show(GameManager.Instance._game._staffManager.coaches[i]);
                _coaches[i].Selected(_selectCoachIndex == i);
                Utility.SetActive(_coaches[i].transform.Find("busy").gameObject, false);// GameManager.Instance._game._researchManager.IsCoachResearching(GameManager.Instance._game._staffManager.coaches[i]));
            }

            for(int i = GameManager.Instance._game._staffManager.coaches.Count; i < _coaches.Count; i ++)
            {
                Utility.SetActive(_coaches[i].gameObject, false);
            }
        }
    }

    private void OnSelectionChange()
    {
        Utility.SetActive(_cost, false);

        if (_selectMemberIndex < 0)
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "STRINGS.UI.TRAINING.SKILL.SELECTPLAYERFIRST";
            _summary.ShowText("STRINGS.UI.TRAINING.SKILL.SELECTPLAYERFIRST");
            return;
        }

        if (string.IsNullOrEmpty(_selectHero))
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "STRINGS.UI.TRAINING.SKILL.SELECTHEROFIRST";
            _summary.ShowText("STRINGS.UI.TRAINING.SKILL.SELECTHEROFIRST");
            return;
        }

        Utility.SetActive(_cost, true);
        _costText.text = LuaManager.Instance.GetHeroUnderstandConsume(_selectLevel).ToString();

        if (_selectSkill < 0)
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "STRINGS.UI.TRAINING.SKILL.SELECTHEROFIRST";
            _summary.ShowText("STRINGS.UI.TRAINING.SKILL.SELECTHEROFIRST");
            return;
        }

        if (_selectCoachIndex < 0)
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "STRINGS.UI.TRAINING.SKILL.SELECTCOACHFIRST";
            _summary.ShowText("STRINGS.UI.TRAINING.SKILL.SELECTCOACHFIRST");
            return;
        }

        if(member.GetTargetHeroUnderstandExp(_selectHero) < LuaManager.Instance.GetHeroUnderstandConsume(_selectLevel))
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "STRINGS.UI.TRAINING.SKILL.EXPNOTENOUGH";
            _summary.ShowText("STRINGS.UI.TRAINING.SKILL.EXPNOTENOUGH");
            return;
        }

        //if (_selectStyleIndex < 0)
        //{
        //    _confirmBtn.interactable = false;
        //    _confirmHint._cursorState = CursorManager.CursorState.Normal;
        //    _confirmHint._content = "word.mustselectastyle";
        //    return;
        //}

        if (!_confirmBtn.interactable)
        {
            _confirmBtn.interactable = true;
            _confirmHint._cursorState = CursorManager.CursorState.Clickable;
            _confirmHint._content = "";
        }

        _summary.ShowText(string.Format(Language.Instance.GetText("STRINGS.UI.TRAINING.SKILL.COSTTIME"), LuaManager.Instance.GetHeroUnderstandTime(_selectLevel)));
    }

    public void Confirm()
    {
        if (_selectMemberIndex < 0)
            return;

        if (string.IsNullOrEmpty(_selectHero))
            return;

        if (_selectCoachIndex < 0)
            return;
        int coach = GameManager.Instance._game._staffManager.coaches[_selectCoachIndex];

        GameManager.Instance._game._researchManager.StartMobaSkillResearch(member, _selectHero, (EMMobaSkillType)_selectSkill, _selectLevel, coach);

        Close();
    }

    public void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.HeroSkillResearch, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _scrollContent.anchoredPosition = Vector2.zero;

        _selectMemberIndex = _selectCoachIndex = _selectSkill = - 1;
        _selectLevel = 1;
        _selectHero = "";

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        if (argument.Length > 0)
        {
            int id = (int)argument[0];
            for (int i = 0; i < team._data.members.Count; i++)
            {
                if (id == team._data.members[i])
                {
                    SelectMember(i);
                    break;
                }
            }
        }

        ShowMember();

        if (argument.Length > 1)
        {
            string cmd = argument[1].ToString();

            if (cmd == "AutoSelectResearchSkill")
            {
                if(member!=null)
                {
                    int heroID = member.GetCanResearchSkillHero();
                    if(heroID!=-1)
                        _selectHero = heroID.ToString();
                }
            }
        }

        ShowHero();
        ShowLevel();
        ShowSkill();
        ShowCoach();

        OnSelectionChange();

        //_uiHeroSkillResearchPlayerElement = "";
        //_uiHeroSkillResearchHeroElement = "";
        //_uiHeroSkillResearchSkillElement = "";
        //_uiHeroSkillResearchCoachElement = "";
        //for (int i = 0; i < team._data.members.Count; i++)
        //{
        //    if (GameManager.Instance._game._researchManager.IsMemberResearching(team._data.members[i]))
        //        continue;
        //    EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
        //    List<EMTeamMember.MemberSkillItem> heroData = new List<EMTeamMember.MemberSkillItem>();
        //    List<EMTeamMember.MemberSkillItem> skillData = new List<EMTeamMember.MemberSkillItem>();
        //    foreach (var item in member.skillItems)
        //    {
        //        if ((int)item.type >= 100)
        //            heroData.Add(item);
        //        else
        //            skillData.Add(item);
        //    }
        //    for (int j = 0; j < heroData.Count; j++)
        //    {
        //        int index = -1;
        //        if(heroData[j].type == EMMobaUnderstandType.HeroSpecified)
        //        {
        //            index = member.GetSkillUnderstandForHeroIndex(int.Parse(heroData[j].param));
        //        }
        //        else
        //        {
        //            index = member.GetSkillUnderstandForCommonIndex(heroData[j].param);
        //        }

        //        if(index >= 0)
        //        {
        //            _uiHeroSkillResearchPlayerElement = "Canvas/HeroSkillResearch/Scroll View/Viewport/Content/Player/Row1/" + i;
        //            _uiHeroSkillResearchHeroElement = "Canvas/HeroSkillResearch/Scroll View/Viewport/Content/Hero/Row1/" + j;
        //            _uiHeroSkillResearchSkillElement = "Canvas/HeroSkillResearch/Scroll View/Viewport/Content/Skill/Row1/" + index;
        //            _uiHeroSkillResearchCoachElement = "Canvas/HeroSkillResearch/Scroll View/Viewport/Content/Coach/Row1/" + 0;
        //            break;
        //        }
        //    }
        //    if (!string.IsNullOrEmpty(_uiHeroSkillResearchPlayerElement))
        //        break;
        //}
    }

    public override void Reopen()
    {
        base.Reopen();

        Open();
    }

    public void OnClickMember(GameObject go)
    {
        int select = int.Parse(go.name);
        SelectMember(select);
    }

    public void SelectMember(int select)
    {
        if (select == _selectMemberIndex)
            return;

        _selectMemberIndex = select;

        _heroData = new List<EMTeamMember.MemberSkillItem>();
        _skillData = new List<EMTeamMember.MemberSkillItem>();
        foreach (var item in member.skillItems)
        {
            if ((int)item.type >= 100)
                _heroData.Add(item);
            else
                _skillData.Add(item);
        }

        _selectHero = "";
        _selectSkill = -1;
        ShowMember();
        ShowHero();
        ShowLevel();
        ShowSkill();
        OnSelectionChange();
    }

    public void OnClickHero(GameObject go)
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CommunicationTrainHeroSelect, UIManager.CanvasType.top, member._data.id, this);
    }

    public void OnHeroSelected(string hero)
    {
        if (hero == _selectHero)
            return;

        _selectHero = hero;
        _selectSkill = -1;
        _selectLevel = 1;
        ShowHero();
        ShowLevel();
        ShowSkill();
        OnSelectionChange();
    }

    public void OnClickLevel(GameObject go)
    {
        int level = int.Parse(go.name);
        if(_selectLevel == level)
        {
            return;
        }

        _selectLevel = level;
        ShowLevel();
        OnSelectionChange();
    }

    public void OnClickSkill(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectSkill == select)
            return;

        _selectSkill = select;
        ShowSkill();
        OnSelectionChange();
    }

    public void OnClickCoach(GameObject go)
    {
        int select = int.Parse(go.name);
        if (select == _selectCoachIndex)
            return;

        _selectCoachIndex = select;

        ShowCoach();
        OnSelectionChange();
    }

    //public void OnClickStyleBtn(GameObject btn)
    //{
    //    _selectStyleIndex = int.Parse(btn.name);

    //    for (int i = 0; i < _styleBtn.Length; i++)
    //    {
    //        _styleBtn[i].interactable = (i != _selectStyleIndex);
    //    }
    //}
}
