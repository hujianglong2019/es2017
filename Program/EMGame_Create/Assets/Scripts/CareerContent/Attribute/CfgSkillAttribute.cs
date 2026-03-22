using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgSkillAttribute : Attribute
{
    public CfgSkillAttribute()
    {
    }
}

[OdinDrawer]
public class CfgSkillAttributeDrawer : OdinAttributeDrawer<CfgSkillAttribute, CfgCareerRoleHeroSkill>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerRoleHeroSkill> entry, CfgSkillAttribute attribute, GUIContent label)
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

            GUILayout.Label("Skill");

            SirenixEditorGUI.EndIndentedHorizontal();

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgSkillWindow itemWindow = CfgSkillWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerRoleHeroSkill();
                itemWindow.Skill = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgSkillWindow : OdinEditorWindow
{
    public static CfgSkillWindow OpenInEditor()
    {
        CfgSkillWindow window = OdinEditorWindow.GetWindow<CfgSkillWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerRoleHeroSkill _Skill;

    public CfgCareerRoleHeroSkill Skill
    {
        set { this._Skill = value; }
        get { return this._Skill; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

public class CfgUnderstandWindow : OdinEditorWindow
{
    public static CfgUnderstandWindow OpenInEditor()
    {
        CfgUnderstandWindow window = OdinEditorWindow.GetWindow<CfgUnderstandWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerRoleHeroUnderstand _Understand;

    public CfgCareerRoleHeroUnderstand Understand
    {
        set { this._Understand = value; }
        get { return this._Understand; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif