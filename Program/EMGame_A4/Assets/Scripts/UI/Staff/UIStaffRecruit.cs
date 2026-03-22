using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIStaffRecruit : UIBase
{
    public Text _target, _targetTitle;

    public UITransferObserverSeekObserver _recruit;

	public void OnClose()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.StaffRecruit, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length > 0)
        {
            EMStaffType staffType = (EMStaffType)argument[0];
            _recruit.Show(staffType);

            _target.ShowText("STRINGS.UI.STAFF." + staffType.ToString().ToUpper());
            _targetTitle.ShowText("STRINGS.UI.STAFF." + staffType.ToString().ToUpper());
        }
    }
}
