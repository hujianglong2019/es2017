using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UICommunicationSkillItemSelect : UIBase
{
    public UITeamMemberHead _memberSource;
    public UITeamMemberHead _memberTarget;
    public List<UICommunicationTradeSkill> _selectSkillItems;
    public GameObject _selectSkillItemsMore;

    public Toggle[] _toggles;
    public UIScrollView3 _scroll;
    public UICommunicationTradeItemSkill _tradeSkills;
    public GameObject _noTargetWarinng;
    public GameObject _noSkillWaring;

    public Button _btnConfirm;
    public Button _btnCancel;

    private List<EMTeamMember.MemberSkillItem> _allSkillItems, _currentSkillitems, _selectedItems;
    private int _playerSourceIndex;
    private int _playerTargetIndex;

    private List<UITeamMemberHead> _memberSourceList;
    private List<UITeamMemberHead> _memberTargetList;
    private EMTeam _team1;
    private EMTeam _team2;
    private List<UICommunicationTrade.TradeData> _tradeList;
    private List<EMTeamMember> _team2TargetMember;

    protected override void Awake()
    {
        base.Awake();

        _scroll.Init(new UIScrollView3.ItemUpdateDeleget(OnScrollItemUpdate));

        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);

        _memberSourceList = new List<UITeamMemberHead>();
        _memberSourceList.Add(_memberSource);
        _memberTargetList = new List<UITeamMemberHead>();
        _memberTargetList.Add(_memberTarget);

        for(int i=0;i< _selectSkillItems.Count;i++)
        {
            GameObject item = _selectSkillItems[i].gameObject;
            item.name = i.ToString();
            _selectSkillItems[i]._delete.GetComponent<Button>().onClick.RemoveAllListeners();
            _selectSkillItems[i]._delete.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { RemoveSkillItem(item); });
        }

        for(int i=0;i< _toggles.Length;i++)
        {
            _toggles[i].onValueChanged.AddListener(OnToggleValueChanged);
        }
    }

    void OnToggleValueChanged(bool value)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        ResetCurrentSkill();
    }

    bool OnScrollItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _currentSkillitems.Count)
        {
            return false;
        }

        item.name = index.ToString();
        item.GetComponent<UITeamTacticsDevelopHereIcon>().Show(_currentSkillitems[index]);

        return true;
    }

    void ResetCurrentSkill()
    {
        int onIndex = 0;
        for (int i = 0; i < _toggles.Length; i++)
        {
            if (_toggles[i].isOn)
            {
                onIndex = i;
                break;
            }
        }

        _currentSkillitems = new List<EMTeamMember.MemberSkillItem>();
        _currentSkillitems = _allSkillItems;

        if (onIndex==1)
        {
            _currentSkillitems = _allSkillItems.FindAll(x => x.IsHeroUnderstand);
        }
        else if(onIndex == 2)
        {
            _currentSkillitems = _allSkillItems.FindAll(x => !x.IsHeroUnderstand);
        }

        _scroll.Reload(_currentSkillitems.Count);

        if(_currentSkillitems.Count<=0)
        {
            Utility.SetActive(_noSkillWaring.gameObject, true);
        }
        else
        {
            Utility.SetActive(_noSkillWaring.gameObject, false);
        }
    }

    void ShowSelect()
    {
        for (int i = 0; i < _selectSkillItems.Count; i++)
        {
            if (i < _selectedItems.Count)
            {
                _selectSkillItems[i].Show(_selectedItems[i], false, false);
            }
            else
            {
                _selectSkillItems[i].Show(null, false, true);
            }
        }

        Utility.SetActive(_selectSkillItemsMore, _selectedItems.Count > 4);

        if (_selectedItems.Count == 0)
        {
            _btnConfirm.interactable = false;
        }
        else
        {
            _btnConfirm.interactable = true;
        }
    }

    void Confirm()
    {

        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(memberId);
        UICommunicationTrade.TradeData data = new UICommunicationTrade.TradeData(member1);
        data.type = CommunicationResourceType.Skill;
        data.skills = Utility.Clone<List<EMTeamMember.MemberSkillItem>>(_selectedItems);
        data.team1Id = _team1._data.id;
        data.teamMember1Id = _team1._data.members[_playerSourceIndex];
        EMTeamMember member2 = _team2TargetMember[_playerTargetIndex];
        data.teamMember2Id = member2._data.id;
        (UIManager.Instance.GetUI(UIModelName.CommunicationTrade) as UICommunicationTrade).AddToTradeList(data);
        Close();
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationSkillItemSelect, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        int teamId1 = int.Parse(argument[0].ToString());
        int teamId2 = int.Parse(argument[1].ToString());
        _tradeList = argument[2] as List<UICommunicationTrade.TradeData>;

        _team1 = GameManager.Instance._game.GetTeam(teamId1);

        while (_memberSourceList.Count < _team1._data.members.Count)
        {
            UITeamMemberHead head = GameObject.Instantiate(_memberSource);
            head.transform.SetParent(_memberSource.transform.parent);
            head.transform.localPosition = _memberSource.transform.localPosition;
            head.transform.localScale = _memberSource.transform.localScale;
            head.transform.localRotation = _memberSource.transform.localRotation;
            _memberSourceList.Add(head);
        }

        for (int i = 0; i < _memberSourceList.Count; i++)
        {
            _memberSourceList[i].name = i.ToString();
            Utility.SetActive(_memberSourceList[i].gameObject, false);
            _memberSourceList[i].GetComponent<Button>().onClick.RemoveAllListeners();
            GameObject item = _memberSourceList[i].gameObject;
            _memberSourceList[i].GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { SelectTeam1Member(item); });
        }

        for (int i = 0; i < _team1._data.members.Count; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(_team1._data.members[i]);
            Utility.SetActive(_memberSourceList[i].gameObject, true);
            _memberSourceList[i].Show(member);
            _memberSourceList[i].Selected(false);
            _memberSourceList[i].name = i.ToString();
        }

        _team2 = GameManager.Instance._game.GetTeam(teamId2);

        while (_memberTargetList.Count < _team2._data.members.Count)
        {
            UITeamMemberHead head = GameObject.Instantiate(_memberTarget);
            _memberTargetList.Add(head);
            head.transform.SetParent(_memberTarget.transform.parent);
            head.transform.localPosition = _memberTarget.transform.localPosition;
            head.transform.localScale = _memberTarget.transform.localScale;
            head.transform.localRotation = _memberTarget.transform.localRotation;
        }

        for (int i = 0; i < _memberTargetList.Count; i++)
        {
            _memberTargetList[i].name = i.ToString();
            Utility.SetActive(_memberTargetList[i].gameObject, false);
            _memberTargetList[i].GetComponent<Button>().onClick.RemoveAllListeners();
            GameObject item = _memberTargetList[i].gameObject;
            _memberTargetList[i].GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { SelectTeam2Member(item); });
        }

        for (int i = 0; i < _toggles.Length; i++)
        {
            _toggles[i].onValueChanged.RemoveAllListeners();
        }

        _selectedItems = new List<EMTeamMember.MemberSkillItem>();
        _playerSourceIndex = -1;
        _playerTargetIndex = 0;
        SelectTeam1Member(_memberSourceList[0].gameObject);

        for (int i = 0; i < _toggles.Length; i++)
        {
            _toggles[i].onValueChanged.AddListener(OnToggleValueChanged);
        }
    }

    void SelectTeam1Member(GameObject btnItem)
    {
        int selectIndex = int.Parse(btnItem.name);
        if (_playerSourceIndex == selectIndex)
            return;

        _playerSourceIndex = selectIndex;
        foreach (var m in _memberSourceList)
        {
            m.Selected(false);
        }
        _memberSourceList[_playerSourceIndex].Selected(true);

        GetPlayer1Skill();

        _selectedItems = new List<EMTeamMember.MemberSkillItem>();

        ShowSelect();
        _toggles[0].isOn = true;
        ResetCurrentSkill();
        ShowTeam2();
    }

    void GetPlayer1Skill()
    {
        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberId);

        List<UICommunicationTrade.TradeData> offered = _tradeList.FindAll(n => n.teamMember1Id == member._data.id);

        _allSkillItems = Utility.Clone(member.skillItems);
        foreach (var item in offered)
        {
            foreach(var skill in item.skills)
            {
                EMTeamMember.MemberSkillItem skil = _allSkillItems.Find(n => n.type == skill.type && n.param == skill.param && n.level == skill.level);

                _allSkillItems.Remove(skil);
            }
        }
    }

    void ShowTeam2()
    {
        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(memberId);

        _team2TargetMember = new List<EMTeamMember>();

        for (int i = 0; i < _team2._data.members.Count; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(_team2._data.members[i]);
            if (member._data.position[0] == member1._data.position[0])
            {
                _team2TargetMember.Add(member);
            }
            Utility.SetActive(_memberTargetList[i].gameObject, true);
            _memberTargetList[i].Show(member);
            _memberTargetList[i].Selected(false);
        }

        for (int i = 0; i < _memberTargetList.Count; i++)
        {
            Utility.SetActive(_memberTargetList[i].gameObject, false);
        }

        if (_team2TargetMember.Count <= 0)
        {
            Utility.SetActive(_noTargetWarinng.gameObject, true);
            SelectTeam2Member(null);
        }
        else
        {
            Utility.SetActive(_noTargetWarinng.gameObject, false);

            for (int i = 0; i < _team2TargetMember.Count; i++)
            {
                EMTeamMember member = _team2TargetMember[i];
                Utility.SetActive(_memberTargetList[i].gameObject, true);
                _memberTargetList[i].Show(member);
                _memberTargetList[i].Selected(false);
            }

            SelectTeam2Member(_memberTargetList[0].gameObject);
        }
    }

    void SelectTeam2Member(GameObject btnItem)
    {
        if (btnItem == null)
        {
            Utility.SetActive(_tradeSkills.gameObject, false);
            _btnConfirm.interactable = false;
            return;
        }

        _playerTargetIndex = int.Parse(btnItem.name);
        foreach (var m in _memberTargetList)
        {
            m.Selected(false);
        }
        _memberTargetList[_playerTargetIndex].Selected(true);

        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(memberId);
        UICommunicationTrade.TradeData data = new UICommunicationTrade.TradeData();
        data.type = CommunicationResourceType.Skill;
        //data.skills = Utility.Clone();
        data.teamMember1Id = _team1._data.members[_playerSourceIndex];
        EMTeamMember member2 = _team2TargetMember[_playerTargetIndex];
        data.teamMember2Id = member2._data.id;
        _tradeSkills.Show(data);

        if (_selectedItems.Count == 0)
        {
            _btnConfirm.interactable = false;
        }
        else
        {
            _btnConfirm.interactable = true;
        }
    }

    public void SelectSkillItem(GameObject obj)
    {
        //if (_selectedItems.Count >= _selectSkillItems.Count)
        //    return;

        int index = int.Parse(obj.name);

        EMTeamMember.MemberSkillItem item = _currentSkillitems[index];
        _allSkillItems.Remove(item);
        _selectedItems.Add(item);

        ShowSelect();
        ResetCurrentSkill();
    }

    public void RemoveSkillItem(GameObject obj)
    {
        int index = int.Parse(obj.name);

        EMTeamMember.MemberSkillItem item = _selectedItems[index];
        _selectedItems.RemoveAt(index);

        GetPlayer1Skill();

        for (int i = 0; i < _selectedItems.Count; i++)
        {
            for (int j = 0; j < _allSkillItems.Count; j++)
            {
                if (_allSkillItems[j].type == _selectedItems[i].type && _allSkillItems[j].level == _selectedItems[i].level && _allSkillItems[j].param == _selectedItems[i].param)
                {
                    _allSkillItems.RemoveAt(j);
                    break;
                }
            }
        }

        ShowSelect();
        ResetCurrentSkill();
    }
}
