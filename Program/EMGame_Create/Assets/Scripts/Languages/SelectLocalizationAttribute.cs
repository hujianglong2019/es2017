using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;


[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectLocalizationAttribute : Attribute
{
    public SelectLocalizationAttribute()
    {

    }
}

[OdinDrawer]
public class SelectLocalizationAttributeDrawer : OdinAttributeDrawer<SelectLocalizationAttribute, string>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<string> entry, SelectLocalizationAttribute attribute, GUIContent label)
    {
        string key = entry.SmartValue;
        string value = "";

        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            //this.CallNextDrawer(property, label);
            //EditorGUILayout.PrefixLabel(label);
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }
            value = LocalizationWindow.GetString(key);

            if(key!=null)
                GUILayout.TextArea(value);
            else GUILayout.TextArea("Null");
            //GUILayout.Label(value);

            //GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                LocalizationWindow window = LocalizationWindow.OpenWindow(key);
                //window.Init(OnLocaliztionSelected);
                window.Init((n) =>
                {
                    entry.SmartValue = n;
                    bool modify = entry.ApplyChanges();
                    if (modify)
                    {
                        AssetDatabase.SaveAssets();
                        AssetDatabase.Refresh();
                    }
                });
            }

            if (SirenixEditorGUI.IconButton(EditorIcons.X))
            {
                entry.SmartValue = "";
                entry.Values.ForceMarkDirty();
                bool modify = entry.ApplyChanges();
                if (modify)
                {
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                }
            }


        }
        SirenixEditorGUI.EndIndentedHorizontal();

    }
}

#endif