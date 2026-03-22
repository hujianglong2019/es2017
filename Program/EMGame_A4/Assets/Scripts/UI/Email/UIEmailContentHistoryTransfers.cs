using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using XL.Game.Language;

public class UIEmailContentHistoryTransfers : UIEmailContentItem
{
    public UIScrollViewLayoutGroup _transferItemGroup;
    public Text _descripetion;
    public Color[] _bgColor;
    public RectTransform _titleButton;

    protected List<TransferHistoryData> _Historytransfer = new List<TransferHistoryData>();
    protected List<TransferHistoryData> useMemberList;
    protected List<Button> _titleButtonList;
    protected Button _currentBtnTitle;
    protected bool _bAscending;

    bool OnContractItem(int index, GameObject item)
    {
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickMemberItem(item); });
 
        if (index >= useMemberList.Count)
            return false;

        TransferHistoryData m = useMemberList[index];
        item.GetComponent<Image>().color = _bgColor[index % 2];

        if (_transferItemGroup.SelectedIndex == index)
        {
            item.GetComponent<Image>().color = _bgColor[2];
        }

        item.name = index.ToString();
        item.GetComponent<UIEmailContentHistoryTransfersItem>().Show(m);
        return true;
    }

    void OnClickMemberItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _transferItemGroup.SelectedIndex = index;
        _transferItemGroup.Refresh();
        EMTeamMember m = GameManager.Instance._game.GetTeamMember(useMemberList[index].memberId);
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

        _Historytransfer = _data.data as List<TransferHistoryData>;
 
        useMemberList = new List<TransferHistoryData>();
        for(int i=0;i<_Historytransfer.Count;i++)
        {
            useMemberList.Add(_Historytransfer[i]);
        }
        _transferItemGroup.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), useMemberList.Count);


        _descripetion.text = string.Format(Language.Instance.GetText(_data.content), GameManager.Instance._game.GetCompetition(_Historytransfer[0]._competitionDataId), useMemberList.Count.ToString());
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
        if (type == "date")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => x.date.CompareTo(y.date));
            else
                useMemberList.Sort((x, y) => y.date.CompareTo(x.date));
        }
        else if (type == "name")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => GameManager.Instance._game.GetTeamMember(x.memberId)._data.nickName.CompareTo(GameManager.Instance._game.GetTeamMember(y.memberId)._data.nickName));
            else useMemberList.Sort((x, y) => GameManager.Instance._game.GetTeamMember(y.memberId)._data.nickName.CompareTo(GameManager.Instance._game.GetTeamMember(x.memberId)._data.nickName));
        }
        else if (type == "clubin")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => GameManager.Instance._game.GetTeam(x.inTeamId).GetName().CompareTo(GameManager.Instance._game.GetTeam(y.inTeamId).GetName()));
            else useMemberList.Sort((x, y) => GameManager.Instance._game.GetTeam(y.inTeamId).GetName().CompareTo(GameManager.Instance._game.GetTeam(x.inTeamId).GetName()));
        }
        else if (type == "clubout")
        {
            if (_bAscending)
                MySort(true);
            else MySort(false);
        }
        else if (type == "fee")
        {
            if (_bAscending)
                useMemberList.Sort((x, y) => x.price.CompareTo(y.price));
            else useMemberList.Sort((x, y) => y.price.CompareTo(x.price));
        }
        else
        {
            return false;
        }

        _transferItemGroup.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), useMemberList.Count);
        return true;
    }

    List<TransferHistoryData> MySort(bool value)
    {
        List<TransferHistoryData> myList = new List<TransferHistoryData>();
        List<TransferHistoryData> zeroList = new List<TransferHistoryData>();
        List<TransferHistoryData> noZeroList = new List<TransferHistoryData>();
        for (int i = 0; i < useMemberList.Count; i++)
        {
            if (useMemberList[i].outTeamId == 0)
                zeroList.Add(useMemberList[i]);
            else
                noZeroList.Add(useMemberList[i]);
        }
        if (value)//正序
        {
            noZeroList.Sort((x, y) => GameManager.Instance._game.GetTeam(x.outTeamId).GetName().CompareTo(GameManager.Instance._game.GetTeam(y.outTeamId).GetName()));
            for (int i = 0; i < noZeroList.Count; i++)
            {
                myList.Add(noZeroList[i]);
            }
            for (int i = 0; i < zeroList.Count; i++)
            {
                myList.Add(zeroList[i]);
            }
            useMemberList = myList;
            return useMemberList;
        }
        else
        {
            noZeroList.Sort((x, y) => GameManager.Instance._game.GetTeam(y.outTeamId).GetName().CompareTo(GameManager.Instance._game.GetTeam(x.outTeamId).GetName()));
            for (int i = 0; i < zeroList.Count; i++)
            {
                myList.Add(zeroList[i]);
            }
            for (int i = 0; i < noZeroList.Count; i++)
            {
                myList.Add(noZeroList[i]);
            }
            useMemberList = myList;
            return useMemberList;
        }
    }
}
