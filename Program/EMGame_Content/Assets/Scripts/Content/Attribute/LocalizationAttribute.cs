using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class LocalizationAttribute : Attribute
{
    public LocalizationAttribute()
    {
    }
}

[OdinDrawer]
public class LocalizationAttributeDrawer : OdinAttributeDrawer<LocalizationAttribute, Localization>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<Localization> entry, LocalizationAttribute attribute, GUIContent label)
    {

        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }

            GUILayout.Label(entry.SmartValue.GetKey());

        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

#endif

