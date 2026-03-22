using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.IO;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;

using NodeCanvas.DialogueTrees;
using ParadoxNotion.Design;

[CustomEditor(typeof(ModTeamManager))]
public class ModTeamManagerEditor : OdinEditor
{
    ModTeamManager _manager;

    protected override void OnEnable()
    {
        base.OnEnable();

        _manager = target as ModTeamManager;
        _manager.Save();

    }

    public override void OnInspectorGUI()
    {
        serializedObject.ApplyModifiedProperties();
        base.OnInspectorGUI();
    }

}