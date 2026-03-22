using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIStaffContract : MonoBehaviour
{
    public UIClubIcon _clubIcon;
    public Text _value;
    public Text _contract;
    public GameObject _signUpBtn, _renewalBtn, _terminateBtn;
    public GameObject _shineBg;

    protected EMStaff _staff;

    public void Show(EMStaff staff)
    {
        _staff = staff;

        _shineBg.SetActive(false);
        _value.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.PLAYERVALUE") + " " + Utility.GetMoneyWithSymbol(staff._data.value, GameConst.CurrencyType(), false);
        if(!GameManager.Instance._game._staffManager.StaffIsRecruited(staff._data.id)) //自由
        {
            _clubIcon.gameObject.SetActive(false);
            _contract.text = "";
            _signUpBtn.SetActive(false);
            _renewalBtn.SetActive(false);
            _terminateBtn.SetActive(false);
        }
        else //已签约
        {
            if(null == staff.CurrentContract)
            {
                staff.Terminate();
                Show(staff);
                return;
            }

            _clubIcon.gameObject.SetActive(true);
            _signUpBtn.SetActive(false);
            _renewalBtn.SetActive(true);
            _terminateBtn.SetActive(true);
            _clubIcon.ShowIcon(GameManager.Instance._game.GetClub(staff._data.clubID));
            string salaryAndLimit = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.SALARYUNTIL");
            salaryAndLimit = string.Format(salaryAndLimit, Utility.GetMoneyWithSymbol(staff.CurrentContract.salary, GameConst.CurrencyType(), false), GameConst.CurrentTimeFormat(staff.CurrentContract.EndDate));
            if (staff.LastContract != staff.CurrentContract) //已续约过
            {
                salaryAndLimit += " (" + Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.CONTRACTEXTENDED") + " " + GameConst.CurrentTimeFormat(staff.LastContract.EndDate) + ")";
            }
            else //未续约过
            {
                if ((staff.CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days <= 90)
                {
                    _shineBg.SetActive(true);
                }
            }
            _contract.text = salaryAndLimit;
        }
    }
}
