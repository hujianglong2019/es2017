using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif
using NodeCanvas.DialogueTrees;

[Serializable]
public class CfgCareerDialog
{
//#if UNITY_EDITOR
//    [ReadOnly]
//#endif
//    public UInt32 ID;

    public string _summery;

    public DialogueTree _dialog;

    public CfgCareerDialog Clone()
    {
        return (CfgCareerDialog)this.MemberwiseClone();
    }
}
