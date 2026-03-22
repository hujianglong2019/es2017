using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIHeroSkillForget : UIBase
{
    public List<UITeamMemberHead> _members;
    public float _memberGap = 30;

    public UIScalePanel _heroScaleBtn;
    public Toggle _toggleHero;
    public GameObject _heroPanel, _heroNo, _heroWarning;
    public List<UITeamTacticsDevelopHereIcon> _heroUnderstand;
    public int _heroItemLineCount;
    public float _heroGapHorizontal, _heroGapVertical;

    public UIScalePanel _skillScaleBtn;
    public Toggle _toggleSkill;
    public GameObject _skillPanel, _skillNo, _skillWarning;
    public List<UITeamTacticsDevelopHereIcon> _skillUnderstand;
    public int _skillItemLineCount;
    public float _skillGapHorizontal, _skillGapVertical;

    public UIScalePanel _itemScaleBtn;
    public Toggle _toggleItem;
    public GameObject _itemPanel, _itemNo, _itemWarning;
    public List<UIHeroSkillItem> _items;
    public int _itemLineCount;
    public float _itemGapHorizontal, _itemGapVertical;

    public Button _confirmBtn;

    public RectTransform _scrollContent;

    private int _selectMemberIndex;
    private List<int> _selectHeroIndex, _selectSkillIndex, _selectItemIndex;

    private List<EMTeamMember.MemberSkillItem> _heroData, _skillData;
    private List<EMTeamMember.MemberSkill> _itemData;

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
        }
        for (int i = team._data.members.Count; i < _members.Count; i++)
        {
            Utility.SetActive(_members[i].gameObject, false);
        }
    }

    private void ShowHero()
    {
        Utility.SetActive(_heroNo, false);
        Utility.SetActive(_heroPanel, _selectMemberIndex >= 0);
        Utility.SetActive(_heroWarning, _selectMemberIndex < 0);
        if (_selectMemberIndex < 0)
        {
            _heroScaleBtn._heightShow = 112;
            _heroScaleBtn.ReSetPanel();
            return;
        }

        for (int i = 0; i < _heroData.Count; i++)
        {
            if (i >= _heroUnderstand.Count)
            {
                UITeamTacticsDevelopHereIcon hero = Instantiate(_heroUnderstand[0]);
                RectTransform template = _heroUnderstand[0].GetComponent<RectTransform>();
                hero.transform.SetParent(template.parent);
                hero.transform.localPosition = Vector3.zero;
                hero.transform.localScale = Vector3.one;
                Vector2 pos = new Vector2(template.anchoredPosition.x + (_heroGapHorizontal + template.sizeDelta.x) * (i % _heroItemLineCount), template.anchoredPosition.y - (template.sizeDelta.y + _heroGapVertical) * (i / _heroItemLineCount));
                hero.GetComponent<RectTransform>().anchoredPosition = pos;
                _heroUnderstand.Add(hero);
            }
            Utility.SetActive(_heroUnderstand[i].gameObject, true);
            _heroUnderstand[i].name = i.ToString();
            _heroUnderstand[i].Show(_heroData[i]);
            _heroUnderstand[i].Select(_selectHeroIndex.Contains(i));
        }

        for (int i = _heroData.Count; i < _heroUnderstand.Count; i++)
        {
            Utility.SetActive(_heroUnderstand[i].gameObject, false);
        }

        if (_heroData.Count > 0)
        {
            Utility.SetActive(_heroNo, false);
            int line = _heroData.Count % _heroItemLineCount == 0 ? _heroData.Count / _heroItemLineCount : _heroData.Count / _heroItemLineCount + 1;
            _heroScaleBtn._heightShow = 30 + (int)(line * (_heroUnderstand[0].GetComponent<RectTransform>().sizeDelta.y + _heroGapHorizontal) + _skillGapHorizontal);
        }
        else
        {
            Utility.SetActive(_heroNo, true);
            _heroScaleBtn._heightShow = 112;
        }
        _heroScaleBtn.ReSetPanel();
    }

    private void ShowSkill()
    {
        Utility.SetActive(_skillPanel, _selectMemberIndex >= 0);
        Utility.SetActive(_skillWarning, _selectMemberIndex < 0);
        Utility.SetActive(_skillNo, false);
        if (_selectMemberIndex < 0)
        {
            _skillScaleBtn._heightShow = 112;
            _skillScaleBtn.ReSetPanel();
            return;
        }

        for (int i = 0; i < _skillData.Count; i++)
        {
            if (i >= _skillUnderstand.Count)
            {
                UITeamTacticsDevelopHereIcon skill = Instantiate(_skillUnderstand[0]);
                RectTransform template = _skillUnderstand[0].GetComponent<RectTransform>();
                skill.transform.SetParent(template.parent);
                skill.transform.localPosition = Vector3.zero;
                skill.transform.localScale = Vector3.one;
                Vector2 pos = new Vector2(template.anchoredPosition.x + (_skillGapHorizontal + template.sizeDelta.x) * (i % _skillItemLineCount), template.anchoredPosition.y - (template.sizeDelta.y + _skillGapVertical) * (i / _skillItemLineCount));
                skill.GetComponent<RectTransform>().anchoredPosition = pos;
                _skillUnderstand.Add(skill);
            }
            Utility.SetActive(_skillUnderstand[i].gameObject, true);
            _skillUnderstand[i].name = i.ToString();
            List<EMTeamMember.MemberSkillItem> selectedItems = new List<EMTeamMember.MemberSkillItem>();
            foreach (var item in _selectSkillIndex)
            {
                selectedItems.Add(_skillData[item]);
            }
            _skillUnderstand[i].Show(_skillData[i]);
            _skillUnderstand[i].Select(_selectSkillIndex.Contains(i));
        }

        for (int i = _skillData.Count; i < _skillUnderstand.Count; i++)
        {
            Utility.SetActive(_skillUnderstand[i].gameObject, false);
        }

        if (_skillData.Count > 0)
        {
            int line = _skillData.Count % _skillItemLineCount == 0 ? _skillData.Count / _skillItemLineCount : _skillData.Count / _skillItemLineCount + 1;
            _skillScaleBtn._heightShow = 30 + (int)(line * (_skillUnderstand[0].GetComponent<RectTransform>().sizeDelta.y + _skillGapHorizontal) + _skillGapHorizontal);
            Utility.SetActive(_skillNo, false);
        }
        else
        {
            _skillScaleBtn._heightShow = 112;
            Utility.SetActive(_skillNo, true);
        }
        _skillScaleBtn.ReSetPanel();
    }

    private void ShowItem()
    {
        Utility.SetActive(_itemPanel, _selectMemberIndex >= 0);
        Utility.SetActive(_itemWarning, _selectMemberIndex < 0);
        Utility.SetActive(_itemNo, false);
        if (_selectMemberIndex < 0)
        {
            _itemScaleBtn._heightShow = 112;
            _itemScaleBtn.ReSetPanel();
            return;
        }

        for (int i = 0; i < _itemData.Count; i++)
        {
            if (i >= _items.Count)
            {
                UIHeroSkillItem skill = Instantiate(_items[0]);
                RectTransform template = _items[0].GetComponent<RectTransform>();
                skill.transform.SetParent(template.parent);
                skill.transform.localPosition = Vector3.zero;
                skill.transform.localScale = Vector3.one;
                Vector2 pos = new Vector2(template.anchoredPosition.x + (_itemGapHorizontal + template.sizeDelta.x) * (i % _itemLineCount), template.anchoredPosition.y - (template.sizeDelta.y + _itemGapVertical) * (i / _itemLineCount));
                skill.GetComponent<RectTransform>().anchoredPosition = pos;
                _items.Add(skill);
            }
            Utility.SetActive(_items[i].gameObject, true);
            _items[i].name = i.ToString();
            _items[i].Show(_itemData[i]);
            _items[i].Select(_selectItemIndex.Contains(i));
        }

        for (int i = _itemData.Count; i < _items.Count; i++)
        {
            Utility.SetActive(_items[i].gameObject, false);
        }

        if (_itemData.Count > 0)
        {
            int line = _itemData.Count % _itemLineCount == 0 ? _itemData.Count / _itemLineCount : _itemData.Count / _itemLineCount + 1;
            _itemScaleBtn._heightShow = 30 + (int)(line * (_items[0].GetComponent<RectTransform>().sizeDelta.y + _itemGapHorizontal) + _itemGapHorizontal);
            Utility.SetActive(_itemNo, false);
        }
        else
        {
            _itemScaleBtn._heightShow = 112;
            Utility.SetActive(_itemNo, true);
        }
        _itemScaleBtn.ReSetPanel();
    }

    private void OnSelectionChange()
    {
        if (_selectMemberIndex < 0 || (_selectHeroIndex.Count == 0 && _selectSkillIndex.Count == 0 && _selectItemIndex.Count == 0))
        {
            _confirmBtn.interactable = false;
            return;
        }

        _confirmBtn.interactable = true;
    }

    public void Confirm()
    {
        if (_selectMemberIndex < 0)
            return;

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game.GetPlayerTeam()._data.members[_selectMemberIndex]);

        _selectHeroIndex.Sort((y, x) => (x.CompareTo(y)));
        foreach (var index in _selectHeroIndex)
        {
            member.skillItems.Remove(_heroData[index]);
        }
        _selectSkillIndex.Sort((y, x) => (x.CompareTo(y)));
        foreach (var index in _selectSkillIndex)
        {
            member.skillItems.Remove(_skillData[index]);
        }
        _selectItemIndex.Sort((y, x) => (x.CompareTo(y)));
        foreach (var index in _selectItemIndex)
        {
            member.skills.Remove(_itemData[index]);
        }

        UIManager.Instance.RefreshActiveUI();

        Close();
    }

    public void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.HeroSkillForget, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _toggleHero.isOn = _toggleItem.isOn = _toggleSkill.isOn = false;

        _selectMemberIndex = 0;
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();

        if (argument.Length > 0)
        {
            int memberID = int.Parse(argument[0].ToString());
            for(int i = 0; i < team._data.members.Count; i ++)
            {
                if(memberID == team._data.members[i])
                {
                    _selectMemberIndex = i;
                    break;
                }
            }
        }

        _scrollContent.anchoredPosition = Vector2.zero;

        _selectSkillIndex = new List<int>();
        _selectHeroIndex = new List<int>();
        _selectItemIndex = new List<int>();

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[_selectMemberIndex]);
        _heroData = new List<EMTeamMember.MemberSkillItem>();
        _skillData = new List<EMTeamMember.MemberSkillItem>();
        foreach (var item in member.skillItems)
        {
            if ((int)item.type >= 100)
                _heroData.Add(item);
            else
                _skillData.Add(item);
        }
        _itemData = member.skills;

        ShowMember();
        ShowHero();
        ShowSkill();
        ShowItem();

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
        if (select == _selectMemberIndex)
            return;

        _toggleHero.isOn = _toggleItem.isOn = _toggleSkill.isOn = false;

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game.GetPlayerTeam()._data.members[select]);
        _heroData = new List<EMTeamMember.MemberSkillItem>();
        _skillData = new List<EMTeamMember.MemberSkillItem>();
        _itemData = member.skills;
        foreach (var item in member.skillItems)
        {
            if ((int)item.type >= 100)
                _heroData.Add(item);
            else
                _skillData.Add(item);
        }

        _selectMemberIndex = select;
        _selectHeroIndex = new List<int>();
        _selectSkillIndex = new List<int>();
        _selectItemIndex = new List<int>();
        ShowMember();
        ShowHero();
        ShowSkill();
        ShowItem();
        OnSelectionChange();
    }

    public void OnClickHero(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectHeroIndex.Contains(select))
        {
            _selectHeroIndex.Remove(select);
            if (_toggleHero.isOn)
            {
                _toggleHero.isOn = false;
            }
        }
        else
        {
            _selectHeroIndex.Add(select);
            if (_selectHeroIndex.Count == _heroData.Count)
            {
                _toggleHero.isOn = true;
            }
        }

        ShowHero();
        OnSelectionChange();
    }

    public void OnClickSkill(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectSkillIndex.Contains(select))
        {
            _selectSkillIndex.Remove(select);
            if (_toggleSkill.isOn)
            {
                _toggleSkill.isOn = false;
            }
        }
        else
        {
            _selectSkillIndex.Add(select);
            if (_selectSkillIndex.Count == _skillData.Count)
            {
                _toggleSkill.isOn = true;
            }
        }

        ShowSkill();
        OnSelectionChange();
    }

    public void OnClickItem(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectItemIndex.Contains(select))
        {
            _selectItemIndex.Remove(select);
            if (_toggleItem.isOn)
            {
                _toggleItem.isOn = false;
            }
        }
        else
        {
            _selectItemIndex.Add(select);
            if (_selectItemIndex.Count == _itemData.Count)
            {
                _toggleItem.isOn = true;
            }
        }

        ShowItem();
        OnSelectionChange();
    }

    public void OnToggleHeroClick()
    {
        if(_toggleHero.isOn)
        {
            _selectHeroIndex.Clear();
            _toggleHero.isOn = false;
        }
        else
        {
            _selectHeroIndex.Clear();
            for (int i = 0; i < _heroData.Count; i++)
            {
                _selectHeroIndex.Add(i);
            }
            _toggleHero.isOn = true;
        }

        ShowHero();
        OnSelectionChange();
    }

    public void OnToggleSkillClick()
    {
        if (_toggleSkill.isOn)
        {
            _selectSkillIndex.Clear();
            _toggleSkill.isOn = false;
        }
        else
        {
            _selectSkillIndex.Clear();
            for (int i = 0; i < _skillData.Count; i++)
            {
                _selectSkillIndex.Add(i);
            }
            _toggleSkill.isOn = true;
        }

        ShowSkill();
        OnSelectionChange();
    }

    public void OnToggleItemClick()
    {
        if (_toggleItem.isOn)
        {
            _selectItemIndex.Clear();
            _toggleItem.isOn = false;
        }
        else
        {
            _selectItemIndex.Clear();
            for (int i = 0; i < _itemData.Count; i++)
            {
                _selectItemIndex.Add(i);
            }
            _toggleItem.isOn = true;
        }

        ShowItem();
        OnSelectionChange();
    }
}
