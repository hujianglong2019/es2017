using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIClubPlayerFee : MonoBehaviour
{
    public Text _name;

    public Text _fee;

    public void Show(string name, long fee)
    {
        _name.ShowText(name);
        _fee.text = Utility.GetMoneyWithSymbol(fee, GameConst.CurrencyType());
        this.gameObject.SetActive(true);

        if (fee >= 0)
        {
            _fee.color = new Vector4(167/255f, 236/255f, 104/255f, 1);
        }
        else
        {
            _fee.color = new Vector4(229 / 255f, 86 / 255f, 87 / 255f, 1);
        }
    }

}
