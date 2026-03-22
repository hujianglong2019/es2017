using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

//[CreateAssetMenu(fileName = "TeamOpponent.asset", menuName = "Config/Create TeamOpponent")]
[Serializable]
public class CfgCareerTeamOpponent : ScriptableObject
{
#if UNITY_EDITOR
    [LabelText("人物数据")]
    [SelectRole]
#endif
    public uint _roleDataID;

    public CfgCareerTeamOpponent Clone()
    {
        return (CfgCareerTeamOpponent)this.MemberwiseClone();
    }
}
