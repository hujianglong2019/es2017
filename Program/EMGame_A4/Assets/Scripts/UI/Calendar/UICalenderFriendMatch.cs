using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Linq;

public class UICalenderFriendMatch : MonoBehaviour {

    public UIScrollViewFixed _teamsScrollView;

    private List<EMTeam> _teams;
    private DateTime _dateTime;

    private UICenterSide _centerSide;

    void Awake()
    {
        _teams = new List<EMTeam>();
        _teamsScrollView.Init(new UIScrollViewFixed.ItemUpdateDeleget(OnTeamItemUpdate));
        _centerSide = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenterSide") as GameObject).GetComponent<UICenterSide>();
        _centerSide.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _centerSide.GetComponent<RectTransform>().SetAsFirstSibling();
        _centerSide.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _centerSide._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _centerSide._title.ShowText("word.friendlymatch");
    }

    bool OnTeamItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _teams.Count)
            return false;

        item.GetComponent<UICalenderFriendItem>().ShowTeamItem(_teamsScrollView, _teams[index], _dateTime);
        return true;
    }

    public void Show(DateTime date)
    {
        _dateTime = date;

        if (!GameManager.Exists)
            return;

        EMTeam myTeam = GameManager.Instance._game.GetPlayerTeam();

        //得到友谊赛对手，规则？
        List<int> teams = myTeam.GetCurrentLeague().GetCurrentSeason()._teams;
        //var friendTeams = GameManager.Instance._game._team.Where(n=>n.Value._data.game == myTeam._data.game) ;

        _teams = new List<EMTeam>();
        foreach (var teamId in teams)
        {
            if(teamId != myTeam._data.id)
                _teams.Add(GameManager.Instance._game.GetTeam(teamId));
        }
        _teamsScrollView.Reload(_teams.Count);

    }

    public void BtnClose()
    {
        foreach (var item in _teamsScrollView._items)
        {
            item.GetComponent<UICalenderFriendItem>().OnDisSelected();
        }
        this.gameObject.SetActive(false);
    }
}
