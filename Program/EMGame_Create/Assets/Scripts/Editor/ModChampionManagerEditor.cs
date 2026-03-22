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

[CustomEditor(typeof(ModChampionManager))]
public class ModChampionManagerEditor : OdinEditor
{
    ModChampionManager _manager;

    protected override void OnEnable()
    {
        base.OnEnable();

        _manager = target as ModChampionManager;
        _manager.Save();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.ApplyModifiedProperties();
        base.OnInspectorGUI();
    }
}