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

[CustomEditor(typeof(ModSceneManager))]
public class ModSceneManagerEditor : OdinEditor
{
    ModSceneManager _SceneManager;

    protected override void OnEnable()
    {
        base.OnEnable();

        _SceneManager = target as ModSceneManager;
    }

    public override void OnInspectorGUI()
    {
        Check();

        base.OnInspectorGUI();
    }

    protected void Check()
    {
        for (int i = 0; i < _SceneManager._scenes.Count; i++)
        {
            if (_SceneManager._scenes[i].ID == 0)
            {
                UInt32 id = _SceneManager.GetID();
                _SceneManager._scenes[i].ID = id;
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}