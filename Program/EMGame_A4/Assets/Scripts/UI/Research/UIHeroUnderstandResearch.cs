using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIHeroUnderstandResearch : UIBase
{
    public List<UITeamMemberHead> _members;
    public float _memberGap = 30;

    public UIScalePanel _targetScaleBtn;
    public GameObject _targetPanel, _targetWarning;
    public RectTransform _targetAdd;
    public List<UITeamTacticsDevelopHereIcon> _targetUnderstand;
    public int _targetItemLineCount;
    public float _targetGapHorizontal, _targetGapVertical;

    public GameObject _avaliablePanel, _avaliableWarning;
    public List<UITeamTacticsDevelopHereIcon> _avaliableUnderstand;

    public GameObject _consumePanel, _consumeWarning;
    public UITeamTacticsDevelopHereIcon _consumeUnderstand;
    public Text _consumeText;

    //public Button[] _styleBtn;
    public Text _summary;

    public UIHintCustom _confirmHint;
    public Button _confirmBtn;

    public RectTransform _scrollContent;

    private int _selectMemberIndex;
    private int _selectTargetIndex;
    private int _selectAvaliableIndex;
    //private int _selectStyleIndex;
    private bool _consumeCheck;

    private List<int> _avaliableHeroData, _extraHeroData;
    private List<int> _heroData
    {
        get
        {
            List<int> data = new List<int>();
            data.AddRange(_avaliableHeroData);
            data.AddRange(_extraHeroData);
            return data;
        }
    }

    private void ShowMember()
    {
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        for (int i = 0; i < team._data.members.Count; i++)
        {
            if (i >= _members.Count)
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
        for (int i = team._data.members.Count; i < _members.Count; i++)
        {
            Utility.SetActive(_members[i].gameObject, false);
        }
    }

    private void ShowTarget()
    {
        Utility.SetActive(_targetPanel, _selectMemberIndex >= 0);
        Utility.SetActive(_targetWarning, _selectMemberIndex < 0);
        if (_selectMemberIndex < 0)
        {
            _targetScaleBtn._heightShow = 112;
            _targetScaleBtn.ReSetPanel();
            return;
        }

        for (int i = 0; i < _heroData.Count; i++)
        {
            if (i >= _targetUnderstand.Count)
            {
                UITeamTacticsDevelopHereIcon hero = Instantiate(_targetUnderstand[0]);
                RectTransform template = _targetUnderstand[0].GetComponent<RectTransform>();
                hero.transform.SetParent(template.parent);
                hero.transform.localPosition = Vector3.zero;
                hero.transform.localScale = Vector3.one;
                Vector2 pos = new Vector2(template.anchoredPosition.x + (_targetGapHorizontal + template.sizeDelta.x) * (i % _targetItemLineCount), template.anchoredPosition.y - (template.sizeDelta.y + _targetGapVertical) * (i / _targetItemLineCount));
                hero.GetComponent<RectTransform>().anchoredPosition = pos;
                _targetUnderstand.Add(hero);
            }
            Utility.SetActive(_targetUnderstand[i].gameObject, true);
            _targetUnderstand[i].name = i.ToString();
            _targetUnderstand[i].Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, 1, _heroData[i].ToString()));
            _targetUnderstand[i].Select(_selectTargetIndex == i);
        }

        RectTransform t = _targetUnderstand[0].GetComponent<RectTransform>();
        _targetAdd.anchoredPosition = new Vector2(t.anchoredPosition.x + (_targetGapHorizontal + t.sizeDelta.x) * (_heroData.Count % _targetItemLineCount), t.anchoredPosition.y - (t.sizeDelta.y + _targetGapVertical) * (_heroData.Count / _targetItemLineCount));

        for (int i = _heroData.Count; i < _targetUnderstand.Count; i++)
        {
            Utility.SetActive(_targetUnderstand[i].gameObject, false);
        }

        int count = _heroData.Count + 1;
        int line = count % _targetItemLineCount == 0 ? count / _targetItemLineCount : count / _targetItemLineCount + 1;
        _targetScaleBtn._heightShow = 30 + (int)(line * (_targetUnderstand[0].GetComponent<RectTransform>().sizeDelta.y + _targetGapHorizontal) + _targetGapHorizontal);

        _targetScaleBtn.ReSetPanel();
    }

    private void ShowAvaliable()
    {
        bool enable = _selectMemberIndex >= 0 && _selectTargetIndex >= 0;

        Utility.SetActive(_avaliablePanel, enable);
        Utility.SetActive(_avaliableWarning, !enable);

        if(enable)
        {
            string hero = _heroData[_selectTargetIndex].ToString();
            for (int i = 0; i < 4; i++)
            {
                _avaliableUnderstand[i].Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, i + 2, hero));
                _avaliableUnderstand[i].Select(_selectAvaliableIndex == i);
            }
        }
    }

    private bool ShowConsume()
    {
        bool enable = _selectMemberIndex >= 0 && _selectTargetIndex >= 0 && _selectAvaliableIndex >= 0;

        Utility.SetActive(_consumePanel, enable);
        Utility.SetActive(_consumeWarning, !enable);

        if(enable)
        {
            string hero = _heroData[_selectTargetIndex].ToString();
            int level = _selectAvaliableIndex + 2;

            _consumeUnderstand.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, level - 1, hero));

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game.GetPlayerTeam()._data.members[_selectMemberIndex]);
            int amount = member.GetTargetHeroUnderstandCountByLevel(int.Parse(hero), level - 1);
            int consume = LuaManager.Instance.GetHeroUnderstandConsume(level);
            if (amount >= consume)
            {
                _consumeText.text = "x <color=green>" + amount + "</color> / " + consume;
                return true;
            }
            else
            {
                _consumeText.text = "x <color=red>" + amount + "</color> / " + consume;
            }
        }

        return false;
    }

    private void OnSelectionChange()
    {
        if (_selectMemberIndex < 0)
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "word.mustselectaplayer";
            _summary.ShowText("word.mustselectaplayer");
            return;
        }

        if (_selectTargetIndex < 0)
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "word.mustselecttargethero";
            _summary.ShowText("word.mustselecttargethero");
            return;
        }

        if (_selectAvaliableIndex < 0)
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "word.mustselectaherounderstand";
            _summary.ShowText("word.mustselectaherounderstand");
            return;
        }

        if(!_consumeCheck)
        {
            _confirmBtn.interactable = false;
            _confirmHint._cursorState = CursorManager.CursorState.Normal;
            _confirmHint._content = "word.shortageofherounderstand";
            _summary.ShowText("word.shortageofherounderstand");
            return;
        }

        if (!_confirmBtn.interactable)
        {
            _confirmBtn.interactable = true;
            _confirmHint._cursorState = CursorManager.CursorState.Clickable;
            _confirmHint._content = "";
        }

        _summary.ShowText(string.Format(Language.Instance.GetText("research.costtime{0:D}"), LuaManager.Instance.GetHeroUnderstandTime(_selectAvaliableIndex + 2)));
    }

    public void Confirm()
    {
        if (_selectMemberIndex < 0)
            return;

        if (_selectTargetIndex < 0)
            return;

        if (_selectAvaliableIndex < 0)
            return;

        int member = GameManager.Instance._game.GetPlayerTeam()._data.members[_selectMemberIndex];
        GameManager.Instance._game._researchManager.StartUnderstandResearch(member, new EMResearchManager.ResearchMaterial((int)EMMobaUnderstandType.HeroSpecified, _selectAvaliableIndex + 1, _heroData[_selectTargetIndex].ToString()));

        Close();
    }

    public void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.HeroUnderstandResearch, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _scrollContent.anchoredPosition = Vector2.zero;

        _selectMemberIndex = _selectAvaliableIndex = _selectTargetIndex = -1;

        _avaliableHeroData = new List<int>();
        _extraHeroData = new List<int>();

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
        ShowTarget();
        ShowAvaliable();
        _consumeCheck = ShowConsume();

        OnSelectionChange();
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

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game.GetPlayerTeam()._data.members[select]);
        _extraHeroData = new List<int>();
        _avaliableHeroData = new List<int>();
        foreach (var item in member.skillItems)
        {
            if (item.type == EMMobaUnderstandType.HeroSpecified)
            {
                int id = int.Parse(item.param);
                if (!_avaliableHeroData.Contains(id))
                    _avaliableHeroData.Add(id);
            }
        }

        _selectMemberIndex = select;
        _selectTargetIndex = _selectAvaliableIndex = -1;
        ShowMember();
        ShowTarget();
        ShowAvaliable();
        _consumeCheck = ShowConsume();
        OnSelectionChange();
    }

    public void OnClickHero(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectTargetIndex == select)
            return;

        _selectTargetIndex = select;
        _selectAvaliableIndex = -1;
        ShowTarget();
        ShowAvaliable();
        _consumeCheck = ShowConsume();
        OnSelectionChange();
    }

    public void OnClickAvaliable(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectAvaliableIndex == select)
            return;

        _selectAvaliableIndex = select;
        ShowAvaliable();
        _consumeCheck = ShowConsume();
        OnSelectionChange();
    }

    public void OnClickPool()
    {
        int member = GameManager.Instance._game.GetPlayerTeam()._data.members[_selectMemberIndex];
        UIManager.Instance.Command(UIOperation.Show, UIModelName.MemberHeroPool, UIManager.CanvasType.top, member);
        UIMemberHeroPool uiPool = UIManager.Instance.GetUI(UIModelName.MemberHeroPool, UIManager.CanvasType.top) as UIMemberHeroPool;
        uiPool._onCloseEvent = OnHeroPoolClose;
    }

    void OnHeroPoolClose(int hero)
    {
        if (_avaliableHeroData.Contains(hero))
            return;

        if (_extraHeroData.Contains(hero))
            return;

        _extraHeroData.Add(hero);

        _selectTargetIndex = _heroData.Count - 1;
        _selectAvaliableIndex = -1;
        ShowTarget();
        ShowAvaliable();
        _consumeCheck = ShowConsume();
        OnSelectionChange();
    }
}
