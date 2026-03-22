using UnityEngine;
using System.Collections;

public class UIStaffDetail : UIBase
{
    public UIStaffDetailCoach _coach;
    public UIStaffDetailObserver _observer;

    protected EMStaff _staff;
    protected UICenterSide _centerSide;

    protected override void Awake()
    {
        base.Awake();

        _centerSide = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenterSide") as GameObject).GetComponent<UICenterSide>();
        _centerSide.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _centerSide.GetComponent<RectTransform>().SetAsFirstSibling();
        _centerSide.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _centerSide._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _centerSide._title.ShowText("STRINGS.UI.STAFF_DETAIL.PLAYER");
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.StaffDetail, UIManager.CanvasType.normal);
    }

    void HideAll()
    {
        _coach.gameObject.SetActive(false);
        _observer.gameObject.SetActive(false);
    }

    public void HideCenterSide(bool hide = true)
    {
        Utility.SetActive(_centerSide.gameObject, !hide);
    }

    public void SignUpStaff()
    {
        if(_coach.gameObject.activeSelf)
        {
            _coach.OnSighBtnClick();
        }
        else if(_observer.gameObject.activeSelf)
        {
            _observer.OnSighBtnClick();
        }
    }

    public void Show(int id)
    {
        _staff = GameManager.Instance._game.GetStaff(id);
        if (_staff == null)
        {
            return;
        }

        HideAll();
        if (_staff._data.type == EMStaffType.Coach)
        {
            _coach.gameObject.SetActive(true);
            _coach.Show(_staff);
            _centerSide._title.ShowText("STRINGS.UI.STAFF.COACH");
        }
        else if (_staff._data.type == EMStaffType.Observer)
        {
            _observer.gameObject.SetActive(true);
            _observer.Show(_staff);
            _centerSide._title.ShowText("STRINGS.UI.STAFF.OBSERVER");
        }
    }

    public override void Open(params object[] argument)
    {
        if (argument.Length < 1)
            return;

        int id = (int)argument[0];
        _staff = GameManager.Instance._game.GetStaff(id);
        if (_staff == null)
        {
            return;
        }

        base.Open(argument);

        HideAll();
        if (_staff._data.type == EMStaffType.Coach)
        {
            _coach.gameObject.SetActive(true);
            _coach.Show(_staff);
            _centerSide._title.ShowText("STRINGS.UI.STAFF.COACH");
        }
        else if(_staff._data.type == EMStaffType.Observer)
        {
            _observer.gameObject.SetActive(true);
            _observer.Show(_staff);
            _centerSide._title.ShowText("STRINGS.UI.STAFF.OBSERVER");

            if(argument.Length>=2)
            {
                int open = (int)argument[1];

                if(open==0)
                {
                    _observer.SelectAbilityPanel(false);
                }
                else
                {
                    _observer.SelectTaskPanel(false);
                }
            }
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        if(_coach.gameObject.activeSelf)
        {
            _coach.Show(_staff);
        }
        else if(_observer.gameObject.activeSelf)
        {
            _observer.Show(_staff);
        }
    }
}
