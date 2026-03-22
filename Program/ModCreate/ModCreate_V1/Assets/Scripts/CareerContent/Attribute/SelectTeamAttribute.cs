#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using System.IO;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectTeamAttribute : Attribute
{
    public SelectTeamAttribute()
    {

    }
}

[OdinDrawer]
public class SelectTeamAttributeDrawer : OdinAttributeDrawer<SelectTeamAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectTeamAttribute attribute, GUIContent label)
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

            CfgCareerTeam Team = ModCfgManager.GetCfgTeam(entry.SmartValue);

            if (null == Team || string.IsNullOrEmpty(Team._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(Team._name));

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                SelecteamSelectWindow itemWindow = SelecteamSelectWindow.OpenWindow((id) =>
                {
                    entry.SmartValue = id;
                    bool modify = entry.ApplyChanges();
                    if (modify)
                    {
                        AssetDatabase.SaveAssets();
                        AssetDatabase.Refresh();
                    }
                });
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectTeamItemAttribute : Attribute
{
    public SelectTeamItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectTeamItemAttributeDrawer : OdinAttributeDrawer<SelectTeamItemAttribute, CfgCareerTeam>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTeam> entry, SelectTeamItemAttribute attribute, GUIContent label)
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

            if (string.IsNullOrEmpty(entry.SmartValue._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._name));

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                SelecteamSelectWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}


public class SelecteamSelectWindow : OdinMenuEditorWindow
{
    public static SelecteamSelectWindow instance;

    public Action<UInt32> _callback;

    bool _over;

    List<SelectTeamList> values = new List<SelectTeamList>();

    public static SelecteamSelectWindow OpenWindow(Action<UInt32> callback)
    {
        SelecteamSelectWindow window = GetWindow<SelecteamSelectWindow>(true, "Select Team", true);

        //window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

        instance = window;

        window._callback = callback;

        return window;
    }

    public void SetID(UInt32 id)
    {
        _callback(id);
        _over = false;
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true);

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirectories(Application.dataPath + "/Resources/Career/Team", ref dirs);

        for (int i=0;i<dirs.Count;i++)
        {
            List<string> files = new List<string>();
            ModCfgManager.GetFiles(dirs[i], ref files);
            SelectTeamList ts = (SelectTeamList)ScriptableObject.CreateInstance("SelectTeamList");
            values.Add(ts); 
            for (int j = 0; j < files.Count; j++)
            {
                CfgCareerTeam team = Resources.Load<CfgCareerTeam>(files[j]);
                if (team != null)
                {
                    ts.Values.Add(team);
                }
            }

            string dir =  dirs[i].Replace(Application.dataPath + "/Resources/Career/", "");
            dir = dir.Replace(Path.DirectorySeparatorChar, '/');
            if (ts.Values.Count > 0)
                dir += "(" + ts.Values.Count.ToString() + ")";
            tree.Add(dir, ts);
        }

        return tree;
    }

    protected override void OnGUI()
    {
        base.OnGUI();

        if (_over)
            Close();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}


#endif