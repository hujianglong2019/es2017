using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UICommunicationExpItemSelect : UIBase
{
    public UITeamMemberHead _memberSource;
    public UITeamMemberHead _memberTarget;

    public UIExpBar _expBar;
    public Text _offerExpValue;
    public Button _btnAddOfferExp;
    public Button _btnReduceOfferExp;
    public Text _warning;
    public Text _noTargetWarinng;
    public UICommunicationTradeItemExp _tradeExp;
    public Button _btnConfirm;
    public Button _btnCancel;

    private float _offerExp;

    private int _playerSourceIndex;
    private int _playerTargetIndex;

    private List<UITeamMemberHead> _memberSourceList;
    private List<UITeamMemberHead> _memberTargetList;
    private EMTeam _team1;
    private EMTeam _team2;
    private List<UICommunicationTrade.TradeData> _tradeList;
    private List<EMTeamMember> _team2TargetMember;

    void AddOfferExp()
    {
        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member =GameManager.Instance._game.GetTeamMember(memberId) ;

        if (MaxCanOfferExp() > _offerExp)
        {
            _offerExp++;
            ShowOfferExp();
        }
    }

    void ReduceOfferExp()
    {
        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberId);

        if (0 < _offerExp)
        {
            _offerExp--;
            ShowOfferExp();
        }
    }

    void InitOfferExp()
    {
        _offerExp = 0;// MaxCanOfferExp();
        ShowOfferExp();
    }

    int MaxCanOfferExp()
    {
        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberId);

        List<UICommunicationTrade.TradeData> offered = _tradeList.FindAll(n => n.teamMember1Id == member._data.id);
        int allOfferedExp = 0;
        foreach(var item in offered)
        {
            allOfferedExp += item.exp;
        }
        return Mathf.FloorToInt(member.experienceCurrent) - allOfferedExp;
    }

    void ShowOfferExp()
    {
        _btnAddOfferExp.interactable = true;
        _btnReduceOfferExp.interactable = true;

        if (MaxCanOfferExp() <= _offerExp)
        {
            _offerExp = MaxCanOfferExp();
            _btnAddOfferExp.interactable = false;
        }

        if (0 >= _offerExp)
        {
            _offerExp = 0;
            _btnReduceOfferExp.interactable = false;
        }

        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberId);
        _expBar.ShowCostBar(_offerExp, MaxCanOfferExp(), _offerExp);
        _offerExpValue.text = _offerExp.ToString();

        if(_offerExp==0)
        {
            _btnConfirm.interactable = false;

            if(MaxCanOfferExp()==0)
                Utility.SetActive(_warning.gameObject, true);
            else Utility.SetActive(_warning.gameObject, false);
        }
        else
        {
            _btnConfirm.interactable = true;
            Utility.SetActive(_warning.gameObject, false);
        }

        ShowTeam2();
    }

    protected override void Awake()
    {
        base.Awake();

        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);

        _memberSourceList = new List<UITeamMemberHead>();
        _memberSourceList.Add(_memberSource);
        _memberTargetList = new List<UITeamMemberHead>();
        _memberTargetList.Add(_memberTarget);

        _btnAddOfferExp.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, AddOfferExp);
        _btnReduceOfferExp.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ReduceOfferExp);
    }
 
    void Confirm()
    {
        int memberId = _team1._data.members[_playerSourceIndex];
        EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(memberId);
        UICommunicationTrade.TradeData data = new UICommunicationTrade.TradeData(member1);

        data.type = CommunicationResourceType.Exp;
        data.exp = (int)_offerExp;
        data.team1Id = _team1._data.id;
        data.teamMember1Id = _team1._data.members[_playerSourceIndex];
        EMTeamMember member2 = _team2TargetMember[_playerTargetIndex];
        data.teamMember2Id = member2._data.id;
        _tradeExp.Show(data);


        (UIManager.Instance.GetUI(UIModelName.CommunicationTrade) as UICommunicationTrade).AddToTradeList(data);

        Close();
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationExpItemSelect, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        int teamId1 = int.Parse(argument[0].ToString());
        int teamId2 = int.Parse(argument[1].ToString());
        _tradeList = argument[2] as List<UICommunicationTrade.TradeData>;

       _team1 = GameManager.Instance._game.GetTeam(teamId1);
        
        while(_memberSourceList.Count < _team1._data.members.Count)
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

        for(int i=0;i< _team1._data.members.Count;i++)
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

        for (int i = 0; i < _memberTargetList.Count;i++)
        {
            _memberTargetList[i].name = i.ToString();
            Utility.SetActive(_memberTargetList[i].gameObject, false);
            _memberTargetList[i].GetComponent<Button>().onClick.RemoveAllListeners();
            GameObject item = _memberTargetList[i].gameObject;
            _memberTargetList[i].GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { SelectTeam2Member(item); });
        }


        _playerTargetIndex = 0;
        SelectTeam1Member(_memberSourceList[0].gameObject);
    }

    void SelectTeam1Member(GameObject btnItem)
    {
        _playerSourceIndex = int.Parse(btnItem.name);
        foreach(var m in _memberSourceList)
        {
            m.Selected(false);
        }
        _memberSourceList[_playerSourceIndex].Selected(true);

        InitOfferExp();
        ShowOfferExp();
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
        if(btnItem==null)
        {
            _btnConfirm.interactable = false;
            Utility.SetActive(_tradeExp.gameObject, false);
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
        UICommunicationTrade.TradeData data = new UICommunicationTrade.TradeData(member1);

        data.type = CommunicationResourceType.Exp;
        data.exp = (int)_offerExp;
        data.teamMember1Id = _team1._data.members[_playerSourceIndex];
        EMTeamMember member2 = _team2TargetMember[_playerTargetIndex];
        data.teamMember2Id = member2._data.id;
        _tradeExp.Show(data);
    }

}
