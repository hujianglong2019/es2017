using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;


[CustomEditor(typeof(ModTeamManager))]
public class ModTeamManagerEditor : OdinEditor
{
    ModTeamManager _teamManager;

    protected override void OnEnable()
    {
        base.OnEnable();

        _teamManager = target as ModTeamManager;
    }

    public override void OnInspectorGUI()
    {
        Check();

        base.OnInspectorGUI();
    }

    protected void Check()
    {
        for (int i = 0; i < _teamManager.Teams.Count; i++)
        {
            if (_teamManager.Teams[i].ID == 0)
            {
                UInt32 id = _teamManager.GetID();
                _teamManager.Teams[i].ID = id;
            }
        }
        //serializedObject.ApplyModifiedProperties();
    }
}