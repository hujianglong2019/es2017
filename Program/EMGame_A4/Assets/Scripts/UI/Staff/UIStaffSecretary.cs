using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIStaffSecretary : MonoBehaviour
{

    public UIStaffHead icon;

    public void ShowStaffEditPanel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.UIStaffMemberEdit, UIManager.CanvasType.normal, EMStaffType.Secretary);
    }

}
