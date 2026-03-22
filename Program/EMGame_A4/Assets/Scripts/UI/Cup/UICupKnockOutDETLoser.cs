using UnityEngine;
using System.Collections.Generic;

public class UICupKnockOutDETLoser : MonoBehaviour {

    public RectTransform _content;

    public UICupKnockOutDETLoserContent _DET4, _DET8, _DET16;

    private UICupKnockOutDETLoserContent _curDET;

    public void Show(EMCup cup, int phaseIndex, int groupIndex)
    {
        LuaManager.CfgCup cfgCup = cup.Const;
        LuaManager.CfgCupPhase cfgCupPhase = cup.PhaseConst(cfgCup.phase[phaseIndex][groupIndex]);

        _DET4.gameObject.SetActive(false);
        _DET8.gameObject.SetActive(false);
        _DET16.gameObject.SetActive(false);

        if (cfgCupPhase.type == EMCupCompetitionType.TIDET)
        {
            _curDET = _DET16;
        }
        else
        {
            switch(cfgCupPhase.teamCount)
            {
                case 4:
                    _curDET = _DET4;
                    break;
                case 8:
                    _curDET = _DET8;
                    break;
                case 16:
                    _curDET = _DET16;
                    break;
            }
        }

        List<EMMatch> matches = new List<EMMatch>();
        if (phaseIndex < cup.phases.Count && groupIndex < cup.phases[phaseIndex]._group.Count)
        {
            for (int i = 0; i < cup.phases[phaseIndex]._group[groupIndex]._loserMatch.Count; i++)
            {
                for (int j = 0; j < cup.phases[phaseIndex]._group[groupIndex]._loserMatch[i].Count; j++)
                {
                    matches.Add(cup.phases[phaseIndex]._group[groupIndex]._loserMatch[i][j]);
                }
            }
        }

        if(matches.Count == 0)
        {
            for (int i = cup.phases[phaseIndex]._group[groupIndex]._team.Count / 2; i < cup.phases[phaseIndex]._group[groupIndex]._team.Count; i+=2)
            {
                EMMatch m = new EMMatch();
                m._team1IdIndex = cup.phases[phaseIndex]._group[groupIndex]._team[i]._teamId;
                m._team2IdIndex = cup.phases[phaseIndex]._group[groupIndex]._team[i+1]._teamId;
                matches.Add(m);
            }
        }

        _curDET.Show(matches);
        _curDET.gameObject.SetActive(true);

        _content.sizeDelta = _curDET.Size;
    }
}
