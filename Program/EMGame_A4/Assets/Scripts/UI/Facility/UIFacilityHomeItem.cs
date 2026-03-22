using UnityEngine;
using UnityEngine.UI;
using System;

public class UIFacilityHomeItem : MonoBehaviour {

    public TextScript _name, _state;
    public Text _level, _fee;

    public GameObject _upgrading;
    public RectTransform _progress;

    public void Show(int id, int level)
    {
        LuaManager.CfgRoomData data = LuaManager.Instance.GetFacilityRoomData(id, level == 0 ? 1 : level);

        _name.ShowText(data.name);
        _level.text = level.ToString();
        _fee.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(level == 0 ? 0 : data.cost3), GameConst.CurrencyType(), false);

        if (GameManager.Instance._game._roomBuilding == id) //正在建造中
        {
            if(level == 0)
                _state.ShowText("STRINGS.UI.FACILITY.BUILDING");
            else
                _state.ShowText("STRINGS.UI.FACILITY.UPGRADING");

            Vector2 size = _progress.sizeDelta;
            size.x = (1 - GameManager.Instance._game._roomBuildingDays / (float)LuaManager.Instance.GetFacilityRoomData(id, level >= UIFacility.MaxLevel ? UIFacility.MaxHomeLevel : level + 1).cost1) * 160;
            _progress.sizeDelta = size;
            _upgrading.SetActive(true);
        }
        else if(level > 0) //运营中
        {
            _state.ShowText("STRINGS.UI.FACILITY.RUNNING");
            _upgrading.SetActive(false);
        }
        else //未建造
        {
            _state.ShowText("STRINGS.UI.FACILITY.NOBUILD");
            _upgrading.SetActive(false);
        }
    }
}
