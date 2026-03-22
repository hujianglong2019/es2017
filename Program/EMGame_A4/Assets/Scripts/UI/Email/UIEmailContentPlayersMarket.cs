using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using XL.Game.Language;

public class UIEmailContentPlayersMarket : UIEmailContentItem
{
    public List<int> _transferPool = new List<int>();
    public Dictionary<int, EMTeamMember> _retiredMember = new Dictionary<int, EMTeamMember>();
    
    public UIScrollViewLayoutGroup _contractItem;
    public RectTransform _titleButton;
    protected List<Button> _titleButtonList;
    protected Button _currentBtnTitle;
    protected bool _bAscending;
    public Text _descripetion;
    public Color[] _bgColor;

    public Button _marketBtn;
    private List<EMTeamMember> _resultMembers;

    void Awake()
    {
        _marketBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowMarket);
    }

    bool OnContractItem(int index, GameObject item)
    {
        if (index >= _resultMembers.Count)
            return false;

        EMTeamMember m = _resultMembers[index];
        item.GetComponent<UITeamMemberItem>().Show(m);
        item.GetComponent<UITransferMarketResultItem>().Show(m);
        item.GetComponent<Image>().color = _bgColor[index % 2];

        if (_contractItem.SelectedIndex == index)
        {
            item.GetComponent<Image>().color = _bgColor[2];
        }

        item.name = index.ToString();
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickMemberItem(item); });

        return true;
    }

    void OnClickMemberItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _contractItem.SelectedIndex = index;
        _contractItem.Refresh();
        EMTeamMember m = _resultMembers[index];
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, m._data.id);
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        _titleButtonList = new List<Button>();
        for (int i = 0; i < _titleButton.transform.childCount; i++)
        {
            Button t = _titleButton.transform.GetChild(i).GetComponent<Button>();
            t.transform.GetChild(0).gameObject.SetActive(false);
            _titleButtonList.Add(t);
            t.onClick.RemoveAllListeners();
            t.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickResultTitle(t.gameObject); });
        }

        _transferPool = _data.data as List<int>;
        _retiredMember.Clear();
        for (int i = 0; i < _transferPool.Count; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(_transferPool[i]);
            if(null != member && !_retiredMember.ContainsKey(_transferPool[i]))
                _retiredMember.Add(_transferPool[i],member);
        }

        _resultMembers = new List<EMTeamMember>();

        foreach (var a in _retiredMember)
        {
            _resultMembers.Add(a.Value);
        }

        _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _resultMembers.Count);
        _descripetion.text = string.Format(Language.Instance.GetText(_data.content), _resultMembers.Count.ToString());
        _bAscending = true;
        _currentBtnTitle = _titleButtonList[0];
        OnClickResultTitle(_currentBtnTitle.gameObject);
 
    }

    void ShowMarket()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Transfer, UIManager.CanvasType.normal);
    }

    void OnClickResultTitle(GameObject obj)
    {
        string type = obj.name;
        _currentBtnTitle = obj.GetComponent<Button>();

        if (SortResult(type))
        {
            foreach (var b in _titleButtonList)
            {
                b.transform.GetChild(0).gameObject.SetActive(false);
                if (b.gameObject == obj)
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

    bool SortResult(string type)
    {
        if (type == "value")
        {
            if (_bAscending)
                _resultMembers.Sort(new PlayerValueCompareAscending());
                //_resultMembers.Sort((x, y) => x.PlayerValue.CompareTo(y.PlayerValue));
            else
                _resultMembers.Sort(new PlayerValueCompareUnAscending());
                //_resultMembers.Sort((x, y) => y.PlayerValue.CompareTo(x.PlayerValue));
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
            //_resultMembers.Sort((x, y) => x._data.potential.CompareTo(y._data.potential));
            else
                _resultMembers.Sort(new PotentialCompareUnAscending());
            //_resultMembers.Sort((x, y) => y._data.potential.CompareTo(x._data.potential));
        }
        else if (type == "follow")
        {
            if (_bAscending)
                _resultMembers.Sort((x, y) => x.follow.CompareTo(y.follow));
            else
                _resultMembers.Sort((x, y) => y.follow.CompareTo(x.follow));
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
        else if(type == "style")
        {
            _resultMembers = SortStyle(_resultMembers,_bAscending);
        }
        else
        {
            return false;
        }

        _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _resultMembers.Count);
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
}
