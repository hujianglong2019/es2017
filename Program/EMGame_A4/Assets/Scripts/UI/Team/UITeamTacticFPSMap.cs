using UnityEngine;
using System.Collections.Generic;

public class UITeamTacticFPSMap : MonoBehaviour {

    public List<UITeamTacticFPSMapItem> _tacticItems = new List<UITeamTacticFPSMapItem>();

    private UITeamTacticFPSMapItem _currTacticItem;

    public void Show(int tacticId)
    {
        UITeamTacticFPSMapItem _newTacticItem = null;
        for (int i = 0; i < _tacticItems.Count; i ++)
        {
            if(tacticId == _tacticItems[i]._tacticId)
            {
                _newTacticItem = _tacticItems[i];
                break;
            }
        }

        if(null == _newTacticItem)
        {
            DebugManager.DebugError("not find " + tacticId + " tactic map !!!");
            return;
        }

        if (null != _currTacticItem) _currTacticItem._tacticGO.SetActive(false);
        _currTacticItem = _newTacticItem;
        _currTacticItem._tacticGO.SetActive(true);
    }
}


[System.Serializable]
public class UITeamTacticFPSMapItem
{
    public int _tacticId;
    public GameObject _tacticGO;
}