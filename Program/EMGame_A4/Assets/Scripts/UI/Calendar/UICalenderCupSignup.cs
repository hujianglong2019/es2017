using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Linq;

public class UICalenderCupSignup : MonoBehaviour {

    public UIScrollView2 _cupItems;

    //可报名的杯赛赛事
    private List<EMCompetition> _cups;
    private DateTime _currentDate;

    private UICenterSide _centerSide;

    void Awake()
    {
        _cups = new List<EMCompetition>();
        _cupItems.Init(new UIScrollView2.ItemUpdateDeleget(OnCupItemUpdate));

        _centerSide = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenterSide") as GameObject).GetComponent<UICenterSide>();
        _centerSide.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _centerSide.GetComponent<RectTransform>().SetAsFirstSibling();
        _centerSide.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _centerSide._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _centerSide._title.text = "Calendar";
    }

    bool OnCupItemUpdate(bool init, int index, GameObject item)
    {
        if (index >= _cups.Count)
            return false;

        item.GetComponent<UICalenderCupItem>().ShowCupItem(_cupItems,_cups[index], _currentDate.Year,0);
        return true;
    }

    public void Show(DateTime date)
    {
        _currentDate = date;

        if (!GameManager.Exists)
            return;

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();

        EMCompetitionType cpType = EMCompetitionType.FPSCUP;

        if (team._data.game == EMGameType.MOBA)
        {
            cpType = EMCompetitionType.MOBACUP;
        }

        var Cups = GameManager.Instance._game._competition.Where(n=>n.Value.Const.type == cpType) ;

        //得到这个月的杯赛，规则？
       /* var thisMonthCups = Cups.Where(n => n.Value.StartInMonth(date));

        _cups = new List<EMCompetition>();
        foreach (var cup in thisMonthCups)
        {
            _cups.Add(cup.Value);
        }

        _cupItems.Reload(_cups.Count);*/
    }

    public void BtnClose()
    {
        foreach (var item in _cupItems._items)
        {
            item.GetComponent<UICalenderCupItem>().OnDisSelected();
        }
        this.gameObject.SetActive(false);
    }
}
