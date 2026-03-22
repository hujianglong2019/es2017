using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class CfgDialogAttribute : Attribute
//{
//    public CfgDialogAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class CfgDialogAttributeDrawer : OdinAttributeDrawer<CfgDialogAttribute, CfgCareerDialog>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerDialog> entry, CfgDialogAttribute attribute, GUIContent label)
//    {

//        SirenixEditorGUI.BeginIndentedHorizontal();
//        {
//            var hideLabel = label == null;
//            if (hideLabel == false)
//            {
//                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
//            }
//            else
//            {
//                GUILayout.Space(5);
//            }
//            SirenixEditorGUI.BeginIndentedHorizontal();

//            if (entry.SmartValue._dialog == null)
//            {
//                entry.SmartValue._dialog = AssetDatabase.LoadAssetAtPath<NodeCanvas.DialogueTrees.DialogueTree>("Assets/Assets/Config/Dialog/DialogueTree" + entry.SmartValue.ID + ".asset");
//                if (entry.SmartValue._dialog == null)
//                {
//                    entry.SmartValue._dialog = AssetDatabase.LoadAssetAtPath<NodeCanvas.DialogueTrees.DialogueTree>("Resources/Config/Dialog/DialogueTree" + entry.SmartValue.ID + ".asset");
//                }
//                if(entry.SmartValue._dialog == null)
//                    GUILayout.TextField(entry.SmartValue._summery + "Error: lost dialog data");
//            }
//            else
//            {
//                string newStr = EditorGUILayout.TextArea(entry.SmartValue._summery);
//                if (newStr != entry.SmartValue._summery)
//                    entry.SmartValue._summery = newStr;
//            }

//            SirenixEditorGUI.EndIndentedHorizontal();

//            GUILayout.Space(4);

//            if (entry.SmartValue._dialog != null)
//            {
//                if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
//                {
//                    //ModWindow._windowCounter++;
//                    GraphEditor window = GraphEditor.OpenWindow(entry.SmartValue._dialog, () => { });
//                }
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class DialogFilterAttribute : Attribute
//{
//    public DialogFilterAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class DialogFilterAttributeDrawer : OdinAttributeDrawer<DialogFilterAttribute, string>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<string> entry, DialogFilterAttribute attribute, GUIContent label)
//    {
//        SirenixEditorGUI.BeginIndentedHorizontal();

//        GUILayout.Label("Filter:", GUILayout.Width(40));

//        string filter = GUILayout.TextField(entry.SmartValue);
//        if (filter != entry.SmartValue)
//        {
//            ModDialogManager manager = entry.Property.ParentValues[0] as ModDialogManager;
//            if (string.IsNullOrEmpty(filter))
//            {
//                manager._showFilter = false;
//                manager._filterDialogs.Clear();
//            }
//            else
//            {
//                manager._showFilter = true;
//                manager._filterDialogs.Clear();
//                foreach (var item in manager.Dialogs)
//                {
//                    if (item._summery.Contains(filter))
//                        manager._filterDialogs.Add(item);
//                }
//            }

//            entry.SmartValue = filter;
//            entry.ApplyChanges();
//        }

//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}
#endif