using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;

using NodeCanvas.DialogueTrees;
using ParadoxNotion.Design;

[CustomEditor(typeof(ModNPCManager))]
public class ModNPCManagerEditor : OdinEditor
{
    ModNPCManager _manager;

    protected override void OnEnable()
    {
        base.OnEnable();

        _manager = target as ModNPCManager;
        _manager.Save();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.ApplyModifiedProperties();
        base.OnInspectorGUI();
    }
}