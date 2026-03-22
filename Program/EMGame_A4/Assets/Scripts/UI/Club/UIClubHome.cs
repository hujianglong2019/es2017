//using UnityEngine;
//using UnityEngine.UI;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;

//public class UIClubHome : MonoBehaviour
//{
//    protected EMClub _club;

//    public UIClubIcon _icon;
//    public Text _name;
//    public Text _founded;
//    public Image _nation;
//    public Text _nationName;
//    public Text _region;
//    public Text _fans;
//    public Text _reputation;
//    public Text _level;
//    public RectTransform _levelProcess;
//    public UIScrollView2 _rank;

//    protected List<EMClub> _rankClubs;

//    //facility
//    public Text _facilityLevel;
//    public Image _facilityRoom;
//    //public UIScrollView2 _facilityRoom;

//    //finance
//    public Button _btnAdjustBudget;
//    public Text[] _budget;
//    public UIScrollView2 _income;
//    public Color _red;
//    public Color _green;

//    //transfer
//    public UIScrollView2 _transfer;

//    //team
//    public Button[] _teamBtns;
//    public RectTransform _teamCreateBtn;
//    public UIScrollView2 _teams;

//    public GameObject _emptyFinance, _emptyTransfer;

//    private int _curTeamIndex = 0;

//    private List<TransferHistoryData> _historyData;
    
//    void Awake()
//    {
//        _btnAdjustBudget.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAdjustBudget);
//        _income.Init(new UIScrollView2.ItemUpdateDeleget(this.OnIncomeItemUpdate));
//        //_facilityRoom.Init(new UIScrollView2.ItemUpdateDeleget(this.OnFacilityItemUpdate));
//        //_rank.Init(new UIScrollView2.ItemUpdateDeleget(this.OnRankItem));
//        _teams.Init(new UIScrollView2.ItemUpdateDeleget(this.OnTeamItem));
//        _transfer.Init(new UIScrollView2.ItemUpdateDeleget(this.OnTransferHistory));
//    }

//    bool OnTransferHistory(bool init,int index,GameObject item)
//    {
//        if (init)
//            return false;

//        if (index >= _historyData.Count)
//        {
//            item.SetActive(false);
//            return false;
//        }

//        item.GetComponent<UIClubHomeTransferItem>().Show(_historyData[index]);
//        item.SetActive(true);
//        return true;
//    }

//    bool OnTeamItem(bool init,int index,GameObject item)
//    {
//        if (init)
//        {
//            item.GetComponent<UIClubHomeTeamMemberItem>().Init(_teams);
//            return false;
//        }

//        EMTeam team = GameManager.Instance._game.GetTeam(_club._data.teams[_curTeamIndex]);
//        List<EMTeamMember> _members = team.GetAllTeamMember();

//        if (index >= _members.Count)
//        {
//            item.SetActive(false);
//            return false;
//        }

//        item.GetComponent<UIClubHomeTeamMemberItem>().Show(_members[index], index);
//        item.SetActive(true);

//        return true;
//    }

//    bool OnRankItem(bool init,int index,GameObject item)
//    {
//        if (init)
//            return false;

//        if (index >= _rankClubs.Count)
//            return false;

//        EMClub club = _rankClubs[index];

//        if(club._data.id == GameManager.Instance._game._playerClubId)
//            item.GetComponent<UIClubHomeRankItem>().Show(index, club, true);
//        else item.GetComponent<UIClubHomeRankItem>().Show(index, club, false);

//        return true;
//    }

//    bool OnFacilityItemUpdate(bool init, int index, GameObject item)
//    {
//        if (init)
//            return false;

//        LuaManager.CfgFacilityData data = LuaManager.Instance._cfgFacilityData[GameManager.Instance._game._facilityLevel - 1];
 
//        if (index >= data.room.Length)
//            return false;

//        LuaManager.CfgRoomData roomData = LuaManager.Instance.GetFacilityRoomData(data.room[index], data.roomLevel[index]);

//        item.GetComponent<UIClubHomeFacilityItem>().Show(roomData);
//        return true;
//    }

//    bool OnIncomeItemUpdate(bool init, int index, GameObject item)
//    {
//        if (init)
//            return false;

//        if (index >= GameManager.Instance._game._finance._allTransaction.Count)
//        {
//            item.SetActive(false);
//            return false;
//        }

//        item.GetComponent<UIClubFinanceIncomeItem>().Show(GameManager.Instance._game._finance._allTransaction[index]);
//        item.SetActive(true);
//        return true;
//    }

//    void OnClickAdjustBudget()
//    {
//        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceBudget, UIManager.CanvasType.normal);
//        GameManager.Instance._game._finance.OnBudgetChanged = (Action)Delegate.RemoveAll(GameManager.Instance._game._finance.OnBudgetChanged, new Action(this.ShowFinance));
//        GameManager.Instance._game._finance.OnBudgetChanged += new Action(this.ShowFinance);
//    }

//    void ShowFinance()
//    {
//        if (GameManager.Instance._game._finance.AvailableBudgetSalary > 0)
//        {
//            _budget[0].color = _green;
//            _budget[0].text = "";
//        }
//        else
//        {
//            _budget[0].color = _red;
//            _budget[0].text = "-";
//        }

//        _budget[0].text += Mathf.Abs(GameManager.Instance._game._finance.AvailableBudgetSalary).ToString("C0");

//        _budget[1].text = GameManager.Instance._game._finance.AvailableBudgetTransfer.ToString("C0");
//        _budget[2].text = GameManager.Instance._game._finance.CirculatingFund.ToString("C0");
//    }

//    public void Show(EMClub club)
//    {
//        _club = club;

//        _icon.ShowIcon(_club._data.figure);
//        _name.text = club._data.name;
//        _founded.text = club._data.founded.ToString();
//        _nationName.text = club._data.region.ToString() +" " + LuaManager.Instance.GetNationData(club._data.nation).name;
//        _nation.sprite = ResourceManager.FindSprite("UI/nation", club._data.nation.ToString());
//        _region.text = club._data.region.ToString();

//        _fans.text = club._data.Follower.ToString();
//        _reputation.text = club._data.reputation.ToString();

//        float lev = club._data.LevelValue / LuaManager.Instance._clubLevel[club._data.level].value;
//        _levelProcess.localScale = new Vector3(lev, 1, 1);
//        _level.text = "LV" + (club._data.level + 1).ToString();

//        _facilityLevel.text = "LV" + GameManager.Instance._game._facilityLevel.ToString();

//        ShowFinance();

//        _income.Reload(GameManager.Instance._game._finance._allTransaction.Count);
//        LuaManager.CfgFacilityData data  = LuaManager.Instance._cfgFacilityData[GameManager.Instance._game._facilityLevel - 1];
//        //_facilityRoom.Reload(data.room.Length);
//        _facilityRoom.sprite = ResourceManager.FindSprite("Build/Icon", "icon_facility" + GameManager.Instance._game._facilityLevel);

//        /*_rankClubs = new List<EMClub>();
//        foreach(var it in GameManager.Instance._game._club)
//        {
//            _rankClubs.Add(it.Value);
//        }

//        _rankClubs.Sort((x, y) => x._data.reputation.CompareTo(y._data.reputation));
//        _rank.Reload(_rankClubs.Count);

//        for (int i=0;i<_rankClubs.Count;i++)
//        {
//            if(GameManager.Instance._game._playerClubId == _rankClubs[i]._data.id)
//            {
//                _rank.SetPosition(i);
//                break;
//            }
//        }
//        */

//        _teamCreateBtn.anchoredPosition = new Vector2(97, 0);
//        int teamIndex = 0;
//        for (int i = 0; i < _club._data.teams.Count; i++)
//        {
//            _teamBtns[i].GetComponentInChildren<Text>().text = GameManager.Instance._game.GetTeam(_club._data.teams[i])._data.game.ToString();
//            _teamBtns[i].gameObject.SetActive(true);
//            _teamCreateBtn.anchoredPosition += new Vector2(111, 0);
//            teamIndex++;
//        }

//        for (int i = teamIndex; i < 2; i ++)
//        {
//            _teamBtns[i].gameObject.SetActive(false);
//        }

//        _teamCreateBtn.gameObject.SetActive(_club._data.teams.Count < 2);

//        _teams.Reload(2);

//        _historyData = new List<TransferHistoryData>();
//        foreach (var item in GameManager.Instance._game._transferManager.GetPlayerAllInTransfer())
//        {
//            _historyData.AddRange(item.Value);
//        }
//        foreach (var item in GameManager.Instance._game._transferManager.GetPlayerAllOutTransfer())
//        {
//            _historyData.AddRange(item.Value);
//        }
//        _historyData.Sort((left, right) =>
//        {
//            if (left.date > right.date)
//                return 1;
//            else if (left.date < right.date)
//                return -1;
//            return 0;
//        });
//        _transfer.Reload(_historyData.Count);

//        _emptyTransfer.SetActive(_historyData.Count <= 0);
//        _emptyFinance.SetActive(GameManager.Instance._game._finance._allTransaction.Count <= 0);
//    }

//    #region team
//    public void ChangeTeamIndex(int i)
//    {
//        if (_curTeamIndex == i) return;

//        for (int j = 0; j < _teamBtns.Length; j++)
//        {
//            if(j != i)
//                _teamBtns[j].interactable = true;
//            else
//                _teamBtns[j].interactable = false;
//        }

//        _curTeamIndex = i;
//        _teams.Reload(2);
//        _teams.SelectedIndex = -1;
//    }

//    public void CreateTeam()
//    {
//        EmailData email = GameManager.Instance._game._emailManager.GetEmailByType(EmailType.CreateTeam);
//        if(email!=null)
//        {
//            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Email, UIManager.CanvasType.normal);
//            (UIManager.Instance.GetUI(UIModelName.Email, UIManager.CanvasType.normal) as UIEmail).OpenEmail(email);
//        }
       
//    }
//    #endregion
//}
