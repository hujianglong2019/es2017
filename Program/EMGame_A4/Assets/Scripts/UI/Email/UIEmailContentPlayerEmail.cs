using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentPlayerEmail : UIEmailContentItemText
{
    private EMTeamMember Member;
 
    public override void ShowContentCustom()
    {
        Member = _data.data as EMTeamMember;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, Member._data.id);

        _describe.text = string.Format(Language.Instance.GetText(_data.content), Member._data.fullname);
    }
}


