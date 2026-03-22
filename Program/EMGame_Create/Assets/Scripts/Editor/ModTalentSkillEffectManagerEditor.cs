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

[CustomEditor(typeof(ModTalentSkillEffectManager))]
public class ModTalentSkillEffectManagerEditor : OdinEditor
{
    //ModTalentSkillEffectManager _manager;

    //protected override void OnEnable()
    //{
    //    base.OnEnable();

    //    _manager = target as ModTalentSkillEffectManager;
    //    _manager.Save();
    //}

    //public override void OnInspectorGUI()
    //{
    //    //Check();
    //    serializedObject.ApplyModifiedProperties();
    //    base.OnInspectorGUI();
    //}

    //protected void Check()
    //{
    //    for (int i = 0; i < _manager.Values.Count; i++)
    //    {
    //        if (_manager.Values[i].ID == 0)
    //        {
    //            UInt32 id = _manager.GetID();
    //            _manager.Values[i].ID = id;
    //        }
    //    }
    //    serializedObject.ApplyModifiedProperties();
    //}
}