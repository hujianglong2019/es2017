using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTeamAttribute : Attribute
{
    public CfgTeamAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTeamAttributeDrawer : OdinAttributeDrawer<CfgTeamAttribute, CfgCareerTeam>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTeam> entry, CfgTeamAttribute attribute, GUIContent label)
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
            SirenixEditorGUI.BeginIndentedHorizontal();

            GUILayout.Label((entry.SmartValue.ID.ToString()));

            if (string.IsNullOrEmpty(entry.SmartValue._name))
            {
                GUILayout.Label("<color=red>NULL</color>");
            }
            else
            {
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._name));
            }

            SirenixEditorGUI.EndIndentedHorizontal();

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgTeamWindow itemWindow = CfgTeamWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerTeam();
                itemWindow.Team = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgTeamWindow : OdinEditorWindow
{
    public static CfgTeamWindow OpenInEditor()
    {
        CfgTeamWindow window = OdinEditorWindow.GetWindow<CfgTeamWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerTeam _Team;

    public CfgCareerTeam Team
    {
        set { this._Team = value; }
        get { return this._Team; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif