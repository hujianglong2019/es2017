using UnityEngine;
using System.Collections.Generic;

public class UICupKnockOutDETLoserContent : MonoBehaviour {

    public RectTransform _rect;
    public List<UICupKnockOutPair> _matchPairs;
    public UICupKnockOutWinner _winner;

    public Vector2 Size { get { return _rect.sizeDelta; } }

    public void Show(List<EMMatch> matches)
    {
        for (int i = 0; i < _matchPairs.Count; i++)
        {
            if (i < matches.Count)
                _matchPairs[i].Show(matches[i]);
            else
                _matchPairs[i].ShowEmpty();
        }

        if(matches.Count > 0 && matches[matches.Count - 1].IsEnd)
        {
            if (matches[matches.Count - 1].Result.scroe[0] > matches[matches.Count - 1].Result.scroe[1])
                _winner.Show(matches[matches.Count - 1].RealTeam1Id);
            else
                _winner.Show(matches[matches.Count - 1].RealTeam2Id);
        }
        else
        {
            _winner.Show(0);
        }
    }
}
