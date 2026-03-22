using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgNPCRelationTalentAttribute : Attribute
{
    public CfgNPCRelationTalentAttribute()
    {
    }
}

[OdinDrawer]
public class CfgNPCRelationTalentAttributeDrawer : OdinAttributeDrawer<CfgNPCRelationTalentAttribute, CfgCareerNPCRelationTalent>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerNPCRelationTalent> entry, CfgNPCRelationTalentAttribute attribute, GUIContent label)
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

            string lableText = entry.SmartValue._level.ToString();
            GUILayout.Label(lableText);
            if(entry.SmartValue._talent!=null)
            {
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._talent._name));
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._talent.name));
            }
            else
            {
                if(string.IsNullOrEmpty( entry.SmartValue._item._summary))
                {
                    GUILayout.Label(entry.SmartValue._item._type.ToString());
                    if (entry.SmartValue._item._type == CareerActionType.GetItem)
                    {
                        GUILayout.Label(entry.SmartValue._item._item._type.ToString());
                    }
                }
                else
                {
                    GUILayout.Label(entry.SmartValue._item._summary);
                }
            }

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgNPCRelationTalentWindow itemWindow = CfgNPCRelationTalentWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerNPCRelationTalent();
                itemWindow.Value = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgNPCRelationTalentWindow : OdinEditorWindow
{
    public static CfgNPCRelationTalentWindow OpenInEditor()
    {
        CfgNPCRelationTalentWindow window = CfgNPCRelationTalentWindow.GetWindow<CfgNPCRelationTalentWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerNPCRelationTalent _value;

    public CfgCareerNPCRelationTalent Value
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