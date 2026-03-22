using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgChampionBuffAttribute : Attribute
{
    public CfgChampionBuffAttribute()
    {
    }
}

[OdinDrawer]
public class CfgChampionBuffAttributeDrawer : OdinAttributeDrawer<CfgChampionBuffAttribute, CfgChampionBuff>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionBuff> entry, CfgChampionBuffAttribute attribute, GUIContent label)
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

        GUILayout.Label(entry.SmartValue._summary);

        if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
        {
            CfgChampionBuffWindow itemWindow = CfgChampionBuffWindow.OpenInEditor();
            if (entry.SmartValue == null)
                entry.SmartValue = new CfgChampionBuff();
            itemWindow.Buff = entry.SmartValue;
            entry.Values.ForceMarkDirty();
        }

        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgChampionBuffWindow : OdinEditorWindow
{
    public static CfgChampionBuffWindow OpenInEditor()
    {
        CfgChampionBuffWindow window = OdinEditorWindow.GetWindow<CfgChampionBuffWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgChampionBuff _buff;

    public CfgChampionBuff Buff
    {
        set { this._buff = value; }
        get { return this._buff; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif