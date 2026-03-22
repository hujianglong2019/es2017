using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICareerWarChessOverview : UIBase
{
    public CanvasGroup _canvasGroup;

    protected UICareerNavTeam _team;
    protected int _teamIndex;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(null == _team)
        {
            _team = Instantiate(Resources.Load<UICareerNavTeam>("UIPrefabs/Career/Navigation/UICareerTeamPanel"));
            Utility.SetParent(_team.transform, transform);
        }

        List<int> members = (List<int>)argument[0];

        _teamIndex = 0;
        if(members.Count > 0 && members[0] < 0)
        {
            _teamIndex = 1;
        }

        _team.Show(members);
    }

    public override void Reopen()
    {
        _canvasGroup.alpha = 1;
    }

    public override void Hide()
    {
        _canvasGroup.alpha = 0;
    }

    public void OnBackClick()
    {
        EMMobaWarChessManager.Instance.UIPause = false;
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.WarChessOverview, this._canvasType);
    }

    public void OnTeamChangeClick()
    {
        _teamIndex = 1 - _teamIndex;
        List<int> members = new List<int>();

        if (EMMobaWarChessManager.Instance.MobaEvent._team == _teamIndex)
        {
            foreach (var pos in EMMobaWarChessManager.Instance.MobaEvent._membersAttack)
            {
                if(_teamIndex == 0)
                    members.Add(GameManager.Instance.GetCurrentMatch().Team1._data.members[(int)pos]);
                else
                    members.Add(GameManager.Instance.GetCurrentMatch().Team2._data.members[(int)pos]);
            }
        }
        else
        {
            foreach (var pos in EMMobaWarChessManager.Instance.MobaEvent._membersDefence)
            {
                if (_teamIndex == 0)
                    members.Add(GameManager.Instance.GetCurrentMatch().Team1._data.members[(int)pos]);
                else
                    members.Add(GameManager.Instance.GetCurrentMatch().Team2._data.members[(int)pos]);
            }
        }

        _team.Show(members);
    }
}
