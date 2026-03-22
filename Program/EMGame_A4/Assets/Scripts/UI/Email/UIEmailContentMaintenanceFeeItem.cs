using UnityEngine;
using UnityEngine.UI;
using System;

public class UIEmailContentMaintenanceFeeItem : MonoBehaviour {

    public TextScript _name;
    public Text _level, _fee;

    public void Show(int id, int level)
    {
        LuaManager.CfgRoomData data = LuaManager.Instance.GetFacilityRoomData(id, level);

        _name.ShowText(data.name);
        _level.text = level.ToString();
        _fee.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(-data.cost3), GameConst.CurrencyType());
    }
}
