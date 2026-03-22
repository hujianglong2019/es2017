using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif


[CreateAssetMenu(fileName = "LadderGoal.asset", menuName = "Config/Create LadderGoal")]
[Serializable]
public class CfgCareerLadderGoal : ScriptableObject
{
    public int _scoreRequire = 2000;

    public List<CfgCareerItem> _rewards;
}