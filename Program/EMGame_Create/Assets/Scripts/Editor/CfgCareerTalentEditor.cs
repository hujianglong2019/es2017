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

[CustomEditor(typeof(CfgCareerTalent))]
public class CfgCareerTalentEditor : OdinEditor
{
    public override void OnInspectorGUI()
    {
        serializedObject.ApplyModifiedProperties();
        base.OnInspectorGUI();
    }
}