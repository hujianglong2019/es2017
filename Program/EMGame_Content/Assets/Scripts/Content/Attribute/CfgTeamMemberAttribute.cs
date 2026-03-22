using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTeamMemberAttribute : Attribute
{
    public CfgTeamMemberAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTeamMemberAttributeDrawer : OdinAttributeDrawer<CfgTeamMemberAttribute, CfgTeamMember>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgTeamMember> entry, CfgTeamMemberAttribute attribute, GUIContent label)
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

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgTeamMemberWindow window = CfgTeamMemberWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgTeamMember();
                window.TeamMember = entry.SmartValue;
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgTeamMemberWindow : OdinEditorWindow
{
    public static CfgTeamMemberWindow Instance;

    public static CfgTeamMemberWindow OpenInEditor()
    {
        Instance = OdinEditorWindow.GetWindow<CfgTeamMemberWindow>();
        Instance.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return Instance;
    }

    [SerializeField]
    private CfgTeamMember _teamMember;
    public CfgTeamMember TeamMember
    {
        set { this._teamMember = value; }
        get { return this._teamMember; }
    }
}

#endif