using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentStaffEmail : UIEmailContentItemText
{
    private EMStaff _staff;
 
    public override void ShowContentCustom()
    {
        _staff = _data.data as EMStaff;
        _describe.text = string.Format(Language.Instance.GetText(_data.content), _staff._data.name);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _staff._data.id,true);
    }
}
