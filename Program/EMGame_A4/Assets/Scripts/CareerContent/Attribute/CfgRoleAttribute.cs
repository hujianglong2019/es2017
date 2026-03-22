using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgRoleAttribute : Attribute
{
    public CfgRoleAttribute()
    {
    }
}

[OdinDrawer]
public class CfgRoleAttributeDrawer : OdinAttributeDrawer<CfgRoleAttribute, CfgCareerRole>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerRole> entry, CfgRoleAttribute attribute, GUIContent label)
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

            GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue.ID.ToString()));
            GUILayout.Label(AssetPreview.GetAssetPreview(entry.SmartValue._imageHead), GUILayout.Width(20), GUILayout.Height(20));
            GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._name));
            GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._nickName));
            

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgRoleWindow itemWindow = CfgRoleWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerRole();
                itemWindow.Role = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgRoleWindow : OdinEditorWindow
{
    public static CfgRoleWindow OpenInEditor()
    {
        CfgRoleWindow window = OdinEditorWindow.GetWindow<CfgRoleWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerRole _role;

    public CfgCareerRole Role
    {
        set { this._role = value; }
        get { return this._role; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class RoleAbilityAttribute : Attribute
{
    public RoleAbilityAttribute()
    {
    }
}

[OdinDrawer]
public class RoleAbilityAttributeDrawer : OdinAttributeDrawer<RoleAbilityAttribute, float[]>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<float[]> entry, RoleAbilityAttribute attribute, GUIContent label)
    {
        GUILayout.Label("  1级时的初始能力");

        GUILayout.Label("  能力");

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  单杀", GUILayout.Width(40));

        entry.SmartValue[0] = EditorGUILayout.FloatField(entry.SmartValue[0]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  团战", GUILayout.Width(40));

        entry.SmartValue[1] = EditorGUILayout.FloatField(entry.SmartValue[1]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  Farm", GUILayout.Width(40));

        entry.SmartValue[2] = EditorGUILayout.FloatField(entry.SmartValue[2]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  意识", GUILayout.Width(40));

        entry.SmartValue[3] = EditorGUILayout.FloatField(entry.SmartValue[3]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  判断", GUILayout.Width(40));

        entry.SmartValue[4] = EditorGUILayout.FloatField(entry.SmartValue[4]);

        SirenixEditorGUI.EndIndentedHorizontal();

        entry.ApplyChanges();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class RoleAbilityGrowthAttribute : Attribute
{
    public RoleAbilityGrowthAttribute()
    {
    }
}

[OdinDrawer]
public class RoleAbilityGrowthAttributeDrawer : OdinAttributeDrawer<RoleAbilityGrowthAttribute, float[]>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<float[]> entry, RoleAbilityGrowthAttribute attribute, GUIContent label)
    {
        GUILayout.Label("  每级的能力成长");

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  单杀", GUILayout.Width(40));

        entry.SmartValue[0] = EditorGUILayout.FloatField(entry.SmartValue[0]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  团战", GUILayout.Width(40));

        entry.SmartValue[1] = EditorGUILayout.FloatField(entry.SmartValue[1]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  Farm", GUILayout.Width(40));

        entry.SmartValue[2] = EditorGUILayout.FloatField(entry.SmartValue[2]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  意识", GUILayout.Width(40));

        entry.SmartValue[3] = EditorGUILayout.FloatField(entry.SmartValue[3]);

        SirenixEditorGUI.EndIndentedHorizontal();

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("  判断", GUILayout.Width(40));

        entry.SmartValue[4] = EditorGUILayout.FloatField(entry.SmartValue[4]);

        SirenixEditorGUI.EndIndentedHorizontal();

        entry.ApplyChanges();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class RoleAbilityRangeAttribute : Attribute
{
    public RoleAbilityRangeAttribute()
    {
    }
}

[OdinDrawer]
public class RoleAbilityRangeAttributeDrawer : OdinAttributeDrawer<RoleAbilityRangeAttribute, float[]>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<float[]> entry, RoleAbilityRangeAttribute attribute, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();

        var hideLabel = label == null;
        if (hideLabel == false)
        {
            GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
        }
        else
        {
            GUILayout.Space(5);
        }

        GUILayout.Label("下限", GUILayout.Width(40));

        entry.SmartValue[0] = EditorGUILayout.FloatField(entry.SmartValue[0]);

        GUILayout.Label("上限", GUILayout.Width(40));

        entry.SmartValue[1] = EditorGUILayout.FloatField(entry.SmartValue[1]);

        SirenixEditorGUI.EndIndentedHorizontal();

        entry.ApplyChanges();
    }
}
#endif