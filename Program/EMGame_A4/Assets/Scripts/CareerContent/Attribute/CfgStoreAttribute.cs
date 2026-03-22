using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgStoreAttribute : Attribute
{
    public CfgStoreAttribute()
    {
    }
}

[OdinDrawer]
public class CfgStoreAttributeDrawer : OdinAttributeDrawer<CfgStoreAttribute, CfgCareerStore>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerStore> entry, CfgStoreAttribute attribute, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }

            string lableText = "";
            if(string.IsNullOrEmpty(entry.SmartValue._name))
            {
                lableText = " Null";
            }
            else
            {
                lableText = LocalizationWindow.GetString(entry.SmartValue._name);
            }

            GUILayout.Label(lableText);

            GUILayout.Space(4);

            GUILayout.Label(entry.SmartValue.name);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgStoreWindow itemWindow = CfgStoreWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerStore();
                itemWindow.Value = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgStoreWindow : OdinEditorWindow
{
    public static CfgStoreWindow OpenInEditor()
    {
        CfgStoreWindow window = OdinEditorWindow.GetWindow<CfgStoreWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerStore _value;

    public CfgCareerStore Value
    {
        set { this._value = value; }
        get { return this._value; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif