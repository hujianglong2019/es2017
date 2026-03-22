using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgChampionAttribute : Attribute
{
    public CfgChampionAttribute()
    {
    }
}

[OdinDrawer]
public class CfgChampionAttributeDrawer : OdinAttributeDrawer<CfgChampionAttribute, CfgChampionNew>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionNew> entry, CfgChampionAttribute attribute, GUIContent label)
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

            GUILayout.Label(entry.SmartValue.GetEditorLabel());

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgChampionWindow itemWindow = CfgChampionWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgChampionNew();
                itemWindow.Champion = entry.SmartValue;
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgChampionWindow : OdinEditorWindow
{
    public static CfgChampionWindow OpenInEditor()
    {
        CfgChampionWindow window = OdinEditorWindow.GetWindow<CfgChampionWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgChampionNew _Champion;

    public CfgChampionNew Champion
    {
        set { this._Champion = value; }
        get { return this._Champion; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class IncrementalValueAttribute : Attribute
{
    public IncrementalValueAttribute()
    {
    }
}

[OdinDrawer]
public class IncrementalValueAttributeDrawer : OdinAttributeDrawer<IncrementalValueAttribute, IncrementalValue>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<IncrementalValue> entry, IncrementalValueAttribute attribute, GUIContent label)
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

        GUILayout.Label("Base", GUILayout.Width(40));
        entry.SmartValue._base = EditorGUILayout.FloatField(entry.SmartValue._base);
        GUILayout.Label("Add", GUILayout.Width(40));
        entry.SmartValue._add = EditorGUILayout.FloatField(entry.SmartValue._add);

        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class HeroCharacterAttribute : Attribute
{
    public HeroCharacterAttribute()
    {
    }
}

[OdinDrawer]
public class HeroCharacterAttributeDrawer : OdinAttributeDrawer<HeroCharacterAttribute, CfgChampionNew.Character>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionNew.Character> entry, HeroCharacterAttribute attribute, GUIContent label)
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

        GUILayout.Label("Role", GUILayout.Width(40));
        entry.SmartValue._role = (EMCharacter)EditorGUILayout.EnumPopup(entry.SmartValue._role);
        GUILayout.Label("Ability", GUILayout.Width(60));
        entry.SmartValue._roleAbility = EditorGUILayout.IntField(entry.SmartValue._roleAbility);

        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class KeyValueBuffAttribute : Attribute
{
    public KeyValueBuffAttribute()
    {
    }
}

[OdinDrawer]
public class KeyValueBuffAttributeDrawer : OdinAttributeDrawer<KeyValueBuffAttribute, CfgChampionNew.KeyValueBuff>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionNew.KeyValueBuff> entry, KeyValueBuffAttribute attribute, GUIContent label)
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

        GUILayout.Label("Key", GUILayout.Width(40));
        entry.SmartValue._key = EditorGUILayout.IntField(entry.SmartValue._key, GUILayout.Width(160));
        GUILayout.Label("Buff", GUILayout.Width(40));

        if (null == entry.SmartValue._buff)
            GUILayout.Label("Null");
        else
            GUILayout.Label(entry.SmartValue._buff._summary);

        if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
        {
            CfgChampionBuffWindow itemWindow = CfgChampionBuffWindow.OpenInEditor();
            if (null == entry.SmartValue._buff)
                entry.SmartValue._buff = new CfgChampionBuff();
            itemWindow.Buff = entry.SmartValue._buff;
            entry.Values.ForceMarkDirty();
            //entry.ApplyChanges();
            //EditorUtility.SetDirty(entry.Property.Parent.ParentValues[0] as CfgChampionNew);
        }

        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class ChampionRelationAttribute : Attribute
{
    public ChampionRelationAttribute()
    {
    }
}

[OdinDrawer]
public class ChampionRelationAttributeDrawer : OdinAttributeDrawer<ChampionRelationAttribute, CfgChampionNew.ChampionRelation>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionNew.ChampionRelation> entry, ChampionRelationAttribute attribute, GUIContent label)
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

        GUILayout.Label("Champion", GUILayout.Width(60));
        CfgChampionNew champion = ModCfgManager.GetCfgChampion(entry.SmartValue._champion);
        if (null == champion)
            GUILayout.Label("Null", GUILayout.Width(120));
        else
            GUILayout.Label(champion.GetEditorLabel());

        GUILayout.Label("Buff", GUILayout.Width(40));

        if (entry.SmartValue._buff == null)
            GUILayout.Label("Null");
        else
            GUILayout.Label(entry.SmartValue._buff._summary);

        if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
        {
            CfgChampionRelationWindow itemWindow = CfgChampionRelationWindow.OpenInEditor();
            if (entry.SmartValue == null)
                entry.SmartValue = new  CfgChampionNew.ChampionRelation();
            itemWindow.Champion = entry.SmartValue;
            entry.Values.ForceMarkDirty();
        }

        //GUILayout.Label("Buff", GUILayout.Width(40));
        //CfgChampionBuff buff = ModCfgManager.GetCfgChampionBuff(entry.SmartValue._buff);
        //if (null == buff)
        //    GUILayout.Label("Null");
        //else
        //    GUILayout.Label(buff.ID + "_" + buff._summary);

        //if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
        //{
        //    ModChampionBuffSelectWindow itemWindow = ModChampionBuffSelectWindow.OpenWindow((id) =>
        //    {
        //        entry.SmartValue._buff = id;
        //        entry.ApplyChanges();
        //    });
        //}

        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgChampionRelationWindow : OdinEditorWindow
{
    public static CfgChampionRelationWindow OpenInEditor()
    {
        CfgChampionRelationWindow window = OdinEditorWindow.GetWindow<CfgChampionRelationWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgChampionNew.ChampionRelation _Champion;

    public CfgChampionNew.ChampionRelation Champion
    {
        set { this._Champion = value; }
        get { return this._Champion; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif