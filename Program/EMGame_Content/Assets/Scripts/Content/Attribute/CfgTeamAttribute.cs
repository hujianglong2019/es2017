using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgTeamAttribute : Attribute
{
    public CfgTeamAttribute()
    {
    }
}

[OdinDrawer]
public class CfgTeamAttributeDrawer : OdinAttributeDrawer<CfgTeamAttribute, CfgTeam>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgTeam> entry, CfgTeamAttribute attribute, GUIContent label)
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
                CfgTeamWindow window = CfgTeamWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgTeam();
                window.Team = entry.SmartValue;
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

 
public class CfgTeamWindow : OdinEditorWindow
{
    public static CfgTeamWindow Instance;

    public static CfgTeamWindow OpenInEditor()
    {
        Instance = OdinEditorWindow.GetWindow<CfgTeamWindow>();
        Instance.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return Instance;
    }

    [SerializeField]
    private CfgTeam _team;
    public CfgTeam Team
    {
        set { this._team = value; }
        get { return this._team; }
    }
}

#endif