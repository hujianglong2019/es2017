using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UICompetitionStat : MonoBehaviour {

    private EMSeason _season;
    private List<int> _statsData;

    public EMSeason.TeamMemberStatsType _type;

    public int top = 5;

    public UIScrollView2 _statView;

    public UICompetitionStatItem _fristItem;

    public string _title;

    public void Show(EMSeason season)
    {
        _statView.Init(new UIScrollView2.ItemUpdateDeleget(this.OnStatsItemUpdate));

        _season = season;
        _statsData = _season.GetTeamMemberStatsRank(_type);
        _statView.Reload(top);

        if(_fristItem!=null && _statsData.Count>0)
        {
            _fristItem.Show(1, _type, _season._teamMemberStatsData[_statsData[0]]);
        }
    }

    bool OnStatsItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (_statsData == null || index >= top)
            return false;

        EMSeason.TeamMemberStatsData stat = _season._teamMemberStatsData[_statsData[index]];
        UICompetitionStatItem statItem = item.GetComponent<UICompetitionStatItem>();
        statItem.Show(index,_type, stat);

        return true;
    }


}
