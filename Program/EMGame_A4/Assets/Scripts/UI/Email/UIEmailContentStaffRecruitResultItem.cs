using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIEmailContentStaffRecruitResultItem : MonoBehaviour
{
    public UIStaffHead _icon;
    public Button _btn;
    public Text _btnText;
    public GameObject _cover;

    private int _staffId;

	public void Show(int staffID, bool over)
    {
        _icon.Show(staffID);
        _staffId = staffID;
        if (GameManager.Instance._game._staffManager.StaffIsRecruited(staffID))
        {
            _btn.interactable = false;
            _btnText.ShowText("STRINGS.UI.STAFF.RECRUITED");
        }
        else
        {
            _btn.interactable = true;
            _btnText.ShowText("STRINGS.UI.STAFF.RECRUIT");
        }

        _cover.SetActive(over);
    }

    public void SignUpStaff()
    {
        (UIManager.Instance.GetUI(UIModelName.StaffDetail, UIManager.CanvasType.normal) as UIStaffDetail).SignUpStaff();     
    }
}
