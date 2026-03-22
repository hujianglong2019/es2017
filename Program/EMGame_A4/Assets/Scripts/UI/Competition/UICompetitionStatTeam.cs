using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UICompetitionStatTeam : MonoBehaviour {

    private EMSeason _season;
    private List<int> _statsData;

    public EMSeason.TeamStatsType _type;

    public int top = 5;

    public UIScrollView2 _statView;

    public UICompetitionStatTeamItem _fristItem;

    public string _title;

    public void Show(EMSeason season)
    {
        _statView.Init(new UIScrollView2.ItemUpdateDeleget(this.OnStatsItemUpdate));

        _season = season;
        _statsData = _season.GetTeamStatsRank(_type);
        _statView.Reload(top);

        if(_fristItem!=null && _statsData.Count>0)
        {
            _fristItem.Show(1, _type, _season._teamStatsData[_statsData[0]]);
        }
    }

    bool OnStatsItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (_statsData == null || index >= _statsData.Count)
            return false;

        EMSeason.TeamStatsData stat = _season._teamStatsData[_statsData[index]];
        UICompetitionStatTeamItem statItem = item.GetComponent<UICompetitionStatTeamItem>();
        statItem.Show(index,_type, stat);

        return true;
    }


}
