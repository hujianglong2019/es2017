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
public class SelectLocalizationAttributeDrawer : OdinAttributeDrawer<SelectLocalizationAttribute>
{
    InspectorProperty _property;

    protected override void DrawPropertyLayout(InspectorProperty property, SelectLocalizationAttribute attribute, GUIContent label)
    {
        _property = property;
        var entry = (IPropertyValueEntry<string>)property.ValueEntry;

        string key = entry.SmartValue;
        string value = "";

        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            //this.CallNextDrawer(property, label);
            EditorGUILayout.PrefixLabel(property.Label);
            value = LocalizationWindow.GetString(key);
            GUILayout.Label(value);

            //GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                LocalizationWindow window = LocalizationWindow.OpenWindow();
                window.Init(OnLocaliztionSelected);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }


    void OnLocaliztionSelected(string key)
    {
        //Debug.Log(key);

        var entry = (IPropertyValueEntry<string>)_property.ValueEntry;
        entry.SmartValue = key;
        entry.ApplyChanges();
    }
}

#endif