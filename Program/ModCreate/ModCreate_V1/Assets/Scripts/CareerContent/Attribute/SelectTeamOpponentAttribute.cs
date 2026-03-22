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

/// <summary>
/// 选择后显示内容
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectTeamOpponentAttribute : Attribute
{
    public SelectTeamOpponentAttribute()
    {

    }
}

[OdinDrawer]
public class SelectTeamOpponentAttributeDrawer : OdinAttributeDrawer<SelectTeamOpponentAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectTeamOpponentAttribute attribute, GUIContent label)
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

            CfgCareerTeamOpponent TeamOpponent = ModCfgManager.GetCfgTeamOpponent(entry.SmartValue);
            if(TeamOpponent!=null)
            {
                CfgCareerRole role = ModCfgManager.GetCfgRole(TeamOpponent._roleDataID);

                if (null == role || string.IsNullOrEmpty(role._name))
                    GUILayout.Label("<color=red>NULL</color>");
                else
                    GUILayout.Label(role.ID.ToString() + " " + LocalizationWindow.GetString(role._name) + " " + role._position.ToString());
            }
            else
            {
                GUILayout.Label("<color=red>NULL</color>");
            }
          
            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                SelectTeamOpponentWindow itemWindow = SelectTeamOpponentWindow.OpenWindow((id) =>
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


/// <summary>
/// 选择时列表显示内容
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectTeamOpponentItemAttribute : Attribute
{
    public SelectTeamOpponentItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectTeamOpponentItemAttributeDrawer : OdinAttributeDrawer<SelectTeamOpponentItemAttribute, CfgCareerTeamOpponent>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTeamOpponent> entry, SelectTeamOpponentItemAttribute attribute, GUIContent label)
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

            if (role==null && string.IsNullOrEmpty(role._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(role.ID.ToString() + " " + LocalizationWindow.GetString(role._name) + " " + role._position.ToString());

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                SelectTeamOpponentWindow.instance.SetID(role.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}


public class SelectTeamOpponentWindow : OdinMenuEditorWindow
{
    public static SelectTeamOpponentWindow instance;

    public Action<UInt32> _callback;

    bool _over;

    public static SelectTeamOpponentWindow OpenWindow(Action<UInt32> callback)
    {
        SelectTeamOpponentWindow window = GetWindow<SelectTeamOpponentWindow>(true, "Select Team Opponent", true);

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

    List<SelectTeamOpponentList> values = new List<SelectTeamOpponentList>();

    protected override OdinMenuTree BuildMenuTree()
    {
        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true);

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirectories(Application.dataPath + "/Resources/Career/TeamOpponent", ref dirs);

        for (int i=0;i<dirs.Count;i++)
        {
            List<string> files = new List<string>();
            ModCfgManager.GetFiles(dirs[i], ref files);
            SelectTeamOpponentList ts = (SelectTeamOpponentList)ScriptableObject.CreateInstance("SelectTeamOpponentList");
            values.Add(ts); 
            for (int j = 0; j < files.Count; j++)
            {
                CfgCareerTeamOpponent team = Resources.Load<CfgCareerTeamOpponent>(files[j]);
                if (team != null)
                {
                    ts.Values.Add(team);
                }
            }

            string dir =  dirs[i].Replace(Application.dataPath + "/Resources/Career/", "");
            dir = dir.Replace(Path.DirectorySeparatorChar, '/');
            if(ts.Values.Count>0)
                dir+="("+ ts.Values.Count.ToString()+ ")";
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