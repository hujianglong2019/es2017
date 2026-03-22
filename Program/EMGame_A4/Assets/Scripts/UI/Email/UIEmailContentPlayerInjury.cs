using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentPlayerInjury : UIEmailContentItemText
{
    private EMTeamMember Member;
 
    public override void ShowContentCustom()
    {
        Member = _data.data as EMTeamMember;

        _baseContent._sender.Show(_data.GetTitle(), _data.sender);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, Member._data.id);

        _describe.text = string.Format(Language.Instance.GetText(_data.content), Member._data.nickName);

        _confirm.transform.GetChild(0).GetComponent<Text>().text = Language.Instance.GetText("word.changetraining");
 
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Training, UIManager.CanvasType.normal);
    }
}


