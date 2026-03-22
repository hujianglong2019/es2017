using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;
using NodeCanvas.DialogueTrees;

public class UICareerNPCAppointmentSingle : UICareerBase
{
    public UICareerNPCAppointment _appointment;

    private uint npcID;
    private Action _callback;

    public override void Open(params object[] argument)
    {
        if (argument.Length < 2)
            Debug.LogError("UICareerNPCAppointmentSingle argument error! ");

        npcID = uint.Parse(argument[0].ToString());

        NodeCanvas.DialogueTrees.DialogueTree phoneWords = argument[1] as NodeCanvas.DialogueTrees.DialogueTree;

        List<string> words = new List<string>();
        for (int i = 0; i < phoneWords.allNodes.Count; i++)
        {
            if (phoneWords.allNodes[i] is StatementNode)
            {
                words.Add(LanguageManager.Instance.GetText((phoneWords.allNodes[i] as StatementNode).statement.text));
            }
        }

        if (argument[2] != null)
            _callback = argument[2] as Action;

        _appointment.npc = npcID;
        _appointment._talksWord = words;
        _appointment.Show(_callback);

        base.Open(argument);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (argument.Length>0 && argument[0] != null)
        {
            Action callback = argument[0] as Action;
            if (callback != null)
                callback();
        }
        else
        {
            if (_callback != null)
                _callback();
        }
    }

    protected override void ShowBottomBar()
    {
         
    }

    protected override void HideBottomBar()
    {
        
    }
}
