using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;
using System.Linq;

public class UITransferFreeMarket : MonoBehaviour
{
    protected List<EMTeamMember> _members;
    protected List<EMTeamMember> _resultMembers;

    public UITransferObserver _observer;

    #region Research Result
    public Text _totalPlayer;
    public UIScrollView2 _membersScrollView;
    public RectTransform _titleButton;
    protected List<Button> _titleButtonList;
    protected Button _currentBtnTitle;
    protected bool _bAscending;
    public Color[] _bgColor;
    public Text _noMembersText;
    #endregion

    private DateTime _refreshPlayerValueData = new DateTime(1970,1,1);

    void Awake()
    {
        _membersScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnMemberItemUpdate));

        _titleButtonList = new List<Button>();
        for (int i=0;i<_titleButton.transform.childCount;i++)
        {
            Button t = _titleButton.transform.GetChild(i).GetComponent<Button>();
            t.transform.GetChild(0).gameObject.SetActive(false);
            _titleButtonList.Add(t);
            t.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickResultTitle(t.gameObject);});
        }
    }
 
    void OnClickResultTitle(GameObject obj)
    {
        string type = obj.name;
        _currentBtnTitle = obj.GetComponent<Button>();

        if (SortResult(type))
        {
            foreach(var b in _titleButtonList)
            {
                b.transform.GetChild(0).gameObject.SetActive(false);
                if(b.gameObject==obj)
                {
                    b.transform.GetChild(0).gameObject.SetActive(true);

                    if (_bAscending)
                        b.transform.GetChild(0).localEulerAngles = new Vector3(0, 0, 90);
                    else b.transform.GetChild(0).localEulerAngles = new Vector3(0, 0, -90);
                }
            }
            _bAscending = !_bAscending;
        }
    }

    public void ShowSearchResualt()
    {
        if (null == _members)
            return;

        IEnumerable<EMTeamMember> result = _members.Where(n => n._data.game == GameManager.Instance._game.GetPlayerTeam()._data.game);

        if (_refreshPlayerValueData != GameManager.Instance._game.CurrentDate)
        {
            foreach (var m in result)
            {
                m._playerValueTemp = m.Knowledge == 1? m.PlayerValue : 0;
            }
            _refreshPlayerValueData = GameManager.Instance._game.CurrentDate;
        }

        {
            int gameType = (int)GameManager.Instance._game.GetPlayerTeam()._data.game;
            int playerlevel = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
            int poolIndex = gameType * 1000 + playerlevel;
            //result = result.Where(n => (n.IsFreeAgent() ||  n.IsListing()) && n.GetLeagueLevel() == playerlevel);
            result = result.Where(n => n._bySeeked && GameManager.Instance._game._transferManager._transferPool[poolIndex].Contains(n._data.id) && n.IsFreeAgent());
        }


        if (result != null)
        {
            _resultMembers = result.ToList<EMTeamMember>();
        }

 
        _noMembersText.ShowText(_resultMembers.Count == 0 ? "STRINGS.UI.TRANSFER.TRANSFER_MARKET.NOMEMBERS" : "");
        _membersScrollView.Reload(_resultMembers.Count);

        string txt = Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.SEARCHRESULT_PLAYERCOUNT");
        txt = string.Format(txt, _resultMembers.Count.ToString());
        _totalPlayer.ShowText(txt);

        OnClickResultTitle(_currentBtnTitle.gameObject);
    }

    #region Result Member
    bool OnMemberItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            item.GetComponent<Button>().onClick.RemoveAllListeners();
            item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickMemberItem(item); });
            return false;
        }

        if (index >= _resultMembers.Count)
        {
            item.SetActive(false);
            return false;
        }

        EMTeamMember m = _resultMembers[index];
        item.GetComponent<UITeamMemberItem>().Show(m);
        item.GetComponent<UITransferMarketResultItem>().Show(m);
        item.GetComponent<Image>().color = _bgColor[index%2];

        if (_membersScrollView.SelectedIndex == index)
        {
            item.GetComponent<Image>().color = _bgColor[2];
        }

        item.name = index.ToString();
        item.SetActive(true);
        return true;
    }

    void OnClickMemberItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _membersScrollView.SelectedIndex = index;
        _membersScrollView.Refresh();
        EMTeamMember m = _resultMembers[index];
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, m._data.id);
    }

    bool SortResult(string type)
    {
        if (type == "value")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x._playerValueTemp.CompareTo(y._playerValueTemp));
            else
                _resultMembers.Sort((x, y) => y._playerValueTemp.CompareTo(x._playerValueTemp));
        }
        else if (type == "age")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x.Age.CompareTo(y.Age));
            else _resultMembers.Sort((x, y) => y.Age.CompareTo(x.Age));
        }
        else if (type == "id")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x._data.nickName.CompareTo(y._data.nickName));
            else _resultMembers.Sort((x, y) => y._data.nickName.CompareTo(x._data.nickName));
        }
        else if (type == "potential")
        {
            if (_bAscending)
                _resultMembers.Sort(new PotentialCompareAscending());
                //_resultMembers.Sort((x, y) => x._data.Overall.CompareTo(y._data.Overall));
            else
                _resultMembers.Sort(new PotentialCompareUnAscending());
                //_resultMembers.Sort((x, y) => y._data.Overall.CompareTo(x._data.Overall));
            //if (_bAscending)
            //    _resultMembers.Sort((x, y) => x._data.Overall.CompareTo(y._data.Overall));
            //else
            //    _resultMembers.Sort((x, y) => y._data.Overall.CompareTo(x._data.Overall));
        }
        else if (type == "follow")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x.follow.CompareTo(y.follow));
            else _resultMembers.Sort((x, y) => y.follow.CompareTo(x.follow));
        }
        else if (type == "club")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => GameManager.Instance._game.GetTeamMember(x._data.id).GetClubName().CompareTo(GameManager.Instance._game.GetTeamMember(y._data.id).GetClubName()));
            else
                _resultMembers.Sort((x, y) => GameManager.Instance._game.GetTeamMember(y._data.id).GetClubName().CompareTo(GameManager.Instance._game.GetTeamMember(x._data.id).GetClubName()));
        }
        else if (type == "nation")
        {
            //_resultMembers.Sort((x, y) => (x._data.nation.CompareTo(y._data.nation) + x._data.region.CompareTo(y._data.region)) * 2);
            if (_bAscending)
                _resultMembers.Sort((x, y) => (x._data.nation.CompareTo(y._data.nation)));
            else _resultMembers.Sort((x, y) => (y._data.nation.CompareTo(x._data.nation)));
        }
        else if (type == "position")
        {
            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
            {
                if (_bAscending)
                    _resultMembers.Sort((y, x) => (((int)x.MobaPosition).CompareTo((int)y.MobaPosition)));
                else
                    _resultMembers.Sort((y, x) => (((int)y.MobaPosition).CompareTo((int)x.MobaPosition)));
            }
            else
            {
                if (_bAscending)
                    _resultMembers.Sort((y, x) => (x._data.position[0].CompareTo(y._data.position[0])));
                else
                    _resultMembers.Sort((y, x) => (y._data.position[0].CompareTo(x._data.position[0])));
            }
        }
        else if (type == "style")
        {
            _resultMembers= SortStyle(_resultMembers, _bAscending);
        }
        else
        {
            return false;
        }

        _membersScrollView.Reload(_resultMembers.Count);
        return true;
    }

    private List<EMTeamMember> SortStyle(List<EMTeamMember> members, bool _bAscending)
    {
        List<EMTeamMember> haveStyle = new List<EMTeamMember>();
        List<EMTeamMember> noStyle = new List<EMTeamMember>();
        for (int i = 0; i < members.Count; i++)
        {
            if (members[i]._data.style.Length > 0)
                haveStyle.Add(members[i]);
            else
                noStyle.Add(members[i]);
        }

        if (_bAscending)
        {
            haveStyle.Sort((x, y) => x._data.style.Length.CompareTo(y._data.style.Length));
            for (int i = 0; i < haveStyle.Count; i++)
            {
                noStyle.Add(haveStyle[i]);
            }
            return noStyle;
        }
        else
        {
            haveStyle.Sort((x, y) => y._data.style.Length.CompareTo(x._data.style.Length));
            for (int i = 0; i < noStyle.Count; i++)
            {
                haveStyle.Add(noStyle[i]);
            }
            return haveStyle;
        }
    }

    #endregion

    void OnDisable()
    {
        //排序非常 费时，减少刷新的次数
        _refreshPlayerValueData = new DateTime(1970, 1, 1);
    }

    public void Show()
    {
        _members = new List<EMTeamMember>();
        foreach(var t in GameManager.Instance._game._teamMember)
        {
            if(t.Value.ContractStatus != ContractStatus.Retired) //退役选手不显示在市场中
                _members.Add(t.Value);
        }

        //observer
        _observer.Show();

        _bAscending = true;
        _currentBtnTitle = _titleButtonList[0];
        ShowSearchResualt();
    }
}
 
