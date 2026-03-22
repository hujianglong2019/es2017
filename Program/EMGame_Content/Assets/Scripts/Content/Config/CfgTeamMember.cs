using System.Collections.Generic;
using UnityEngine;
using System;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using UnityEditor;
#endif


[Serializable]
public class CfgTeamMember
{
#if UNITY_EDITOR
    [Title("1.Team Info")]
    [ReadOnly]
#endif
    public UInt32 ID;

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _name;

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _description;

    public string _figure;

    public string _found;

#if UNITY_EDITOR
    [Title("2.Team Component")]
#endif
    public List<int> members;

}

