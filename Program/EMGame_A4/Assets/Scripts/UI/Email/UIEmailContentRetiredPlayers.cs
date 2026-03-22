using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using XL.Game.Language;

public class UIEmailContentRetiredPlayers : UIEmailContentItem
{
    public Dictionary<int, EMTeamMember> _retiredMember = new Dictionary<int, EMTeamMember>();

    public Text _describe;
    public UIScrollViewLayoutGroup _contractItem;

    public Color[] _bgColor;

    public RectTransform _titleButton;
    protected List<Button> _titleButtonList;
    protected Button _currentBtnTitle;
    protected bool _bAscending;

    private List<EMTeamMember> useMemberList;

    bool OnContractItem(int index, GameObject item)
    {
        if (index >= useMemberList.Count)
            return false;

        EMTeamMember m = useMemberList[index];
        item.GetComponent<UITeamMemberItem>().Show(m);
        item.GetComponent<Image>().color = _bgColor[index % 2];

        //if (_contractItem.SelectedIndex == index)
        //{
        //    item.GetComponent<Image>().color = _bgColor[2];
        //}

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
        EMTeamMember m = useMemberList[index];
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, m._data.id);
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        _describe.ShowText(Language.Instance.GetText(_data.content));

        _titleButtonList = new List<Button>();
        for (int i = 0; i < _titleButton.transform.childCount; i++)
        {
            Button t = _titleButton.transform.GetChild(i).GetComponent<Button>();
            t.transform.GetChild(0).gameObject.SetActive(false);
            _titleButtonList.Add(t);
            t.onClick.RemoveAllListeners();
            t.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickResultTitle(t.gameObject); });
        }

        _retiredMember = _data.data as Dictionary<int, EMTeamMember>;
        useMemberList = new List<EMTeamMember>();
        foreach (var a in _retiredMember)
        {
            useMemberList.Add(a.Value);
        }
        _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), useMemberList.Count);

        _bAscending = true;
        _currentBtnTitle = _titleButtonList[0];
        OnClickResultTitle(_currentBtnTitle.gameObject);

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
                useMemberList.Sort((x, y) => x._playerValueTemp.CompareTo(y._playerValueTemp));
            else
                useMemberList.Sort((x, y) => y._playerValueTemp.CompareTo(x._playerValueTemp));
        }
        else if (type == "age")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => x.Age.CompareTo(y.Age));
            else useMemberList.Sort((x, y) => y.Age.CompareTo(x.Age));
        }
        else if (type == "id")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => x._data.nickName.CompareTo(y._data.nickName));
            else useMemberList.Sort((x, y) => y._data.nickName.CompareTo(x._data.nickName));
        }
        else if (type == "potential")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => x._data.potential.CompareTo(y._data.potential));
            else useMemberList.Sort((x, y) => y._data.potential.CompareTo(x._data.potential));
        }
        else if (type == "follow")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => x.follow.CompareTo(y.follow));
            else useMemberList.Sort((x, y) => y.follow.CompareTo(x.follow));
        }
        else if (type == "club")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => GameManager.Instance._game.GetTeamMember(x._data.id).GetClubName().CompareTo(GameManager.Instance._game.GetTeamMember(y._data.id).GetClubName()));
            else
                useMemberList.Sort((x, y) => GameManager.Instance._game.GetTeamMember(y._data.id).GetClubName().CompareTo(GameManager.Instance._game.GetTeamMember(x._data.id).GetClubName()));
        }
        else if (type == "nation")
        {
            //useMemberList.Sort((x, y) => (x._data.nation.CompareTo(y._data.nation) + x._data.region.CompareTo(y._data.region)) * 2);
            if (_bAscending)
                useMemberList.Sort((x, y) => (x._data.nation.CompareTo(y._data.nation)));
            else useMemberList.Sort((x, y) => (y._data.nation.CompareTo(x._data.nation)));
        }
        else
        {
            return false;
        }

        _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), useMemberList.Count);
        return true;
    }

}
