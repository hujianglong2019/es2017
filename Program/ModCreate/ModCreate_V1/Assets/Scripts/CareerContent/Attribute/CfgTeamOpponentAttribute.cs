using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTeamOpponentAttribute : Attribute
{
    public CfgTeamOpponentAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTeamOpponentAttributeDrawer : OdinAttributeDrawer<CfgTeamOpponentAttribute, CfgCareerTeamOpponent>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTeamOpponent> entry, CfgTeamOpponentAttribute attribute, GUIContent label)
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

            CfgCareerRole role = ModCfgManager.GetCfgRole(entry.SmartValue._roleDataID);
            GUILayout.Label((role.ID.ToString()));
            GUILayout.Label(LocalizationWindow.GetString(role._name));
            GUILayout.Label(role._position.ToString());

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgTeamOpponentWindow itemWindow = CfgTeamOpponentWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerTeamOpponent();
                itemWindow.Value = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgTeamOpponentWindow : OdinEditorWindow
{
    public static CfgTeamOpponentWindow OpenInEditor()
    {
        CfgTeamOpponentWindow window = OdinEditorWindow.GetWindow<CfgTeamOpponentWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerTeamOpponent _value;

    public CfgCareerTeamOpponent Value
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