using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UITeamTacticFPSNewTacticItem : UIScrollView2Item
{
    public Text _name;
    public Text _actived;
    public Text _inactived;
    public Button _btnDelete;
    public Button _btnEdit;

    private FpsTacticsData _tacticData;

    public UnityAction<FpsTacticsData> OnSelect;

    public void Show(int index, FpsTacticsData data)
    {
        _tacticData = data;

        CSTeamTactic tactic = _tacticData.GetTactic();
        if (tactic == null)
            return;

        if (_name != null)
            _name.ShowText(tactic._name);

        if(_actived!=null && _inactived!=null)
        {
            Utility.SetActive(_actived.gameObject, false);
            Utility.SetActive(_inactived.gameObject, false);

            if (_tacticData.GetSetting(FpsTacticSeting.Active))
            {
                Utility.SetActive(_actived.gameObject,true);
            }
            else
            {
                Utility.SetActive(_inactived.gameObject, true);
            }
        }
 
    }

    public override void Selected(bool value)
    {
        base.Selected(value);
        if(value)
        {
            if (OnSelect != null)
                OnSelect(_tacticData);
        }
    }
}
