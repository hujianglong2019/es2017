using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UITransferObserverRecruitItem : MonoBehaviour
{
    public Image _icon;
    public Text _name;
    public Text _desc;
    public Text _cost, _time;

    public void Show(LuaManager.CfgStaffRecruit recruit)
    {
        _icon.sprite = ResourceManager.FindSprite("UI/common2", recruit.icon);
        _name.ShowText(recruit.name);
        _desc.ShowText(recruit.description);
        _cost.text = Utility.GetMoneyWithSymbol(recruit.cost, GameConst.CurrencyType(), false);
        _time.text = recruit.time + " " + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");

        gameObject.SetActive(true);
    }
}
