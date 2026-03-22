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

[CustomEditor(typeof(ModDialogManager))]
public class ModDialogManagerEditor : OdinEditor
{
    //ModDialogManager _dialogManager;

    //protected override void OnEnable()
    //{
    //    base.OnEnable();

    //    _dialogManager = target as ModDialogManager;
    //}

    //public override void OnInspectorGUI()
    //{
    //    Check();

    //    base.OnInspectorGUI();
    //}

    //protected void Check()
    //{
    //    for (int i = 0; i < _dialogManager.Dialogs.Count; i++)
    //    {
    //        if (_dialogManager.Dialogs[i].ID == 0)
    //        {
    //            UInt32 id = _dialogManager.GetID();
    //            _dialogManager.Dialogs[i].ID = id;
    //            _dialogManager.Dialogs[i]._summery = "Dialog" + id;
    //            _dialogManager.Dialogs[i]._dialog = EditorUtils.CreateAsset<DialogueTree>("Assets/Assets/Config/Dialog/DialogueTree" + id + ".asset");
    //        }
    //    }

    //    //serializedObject.ApplyModifiedProperties();
    //}
}