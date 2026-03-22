using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgActionAttribute : Attribute
{
    public CfgActionAttribute()
    {
    }
}

[OdinDrawer]
public class CfgActionAttributeDrawer : OdinAttributeDrawer<CfgActionAttribute, CfgCareerAction>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerAction> entry, CfgActionAttribute attribute, GUIContent label)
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

            string lableText = entry.SmartValue._type.ToString();
            if(string.IsNullOrEmpty(entry.SmartValue._summary))
            {
                lableText += " Null";
            }
            else
            {
                lableText += " " + entry.SmartValue._summary;
            }

            GUILayout.Label(lableText);

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgActionWindow itemWindow = CfgActionWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerAction();
                itemWindow.Value = entry.SmartValue;
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgActionWindow : OdinEditorWindow
{
    public static CfgActionWindow OpenInEditor()
    {
        CfgActionWindow window = OdinEditorWindow.GetWindow<CfgActionWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerAction _value;

    public CfgCareerAction Value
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