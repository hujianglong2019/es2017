#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectRoleAttribute : Attribute
{
    public SelectRoleAttribute()
    {

    }
}

[OdinDrawer]
public class SelectRoleAttributeDrawer : OdinAttributeDrawer<SelectRoleAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectRoleAttribute attribute, GUIContent label)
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

            CfgCareerRole role = ModCfgManager.GetCfgRole(entry.SmartValue);

            if (null == role || string.IsNullOrEmpty(role._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(role.ID.ToString() +" " + LocalizationWindow.GetString(role._name) + " " + role._position.ToString());

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                ModRoleSelectWindow itemWindow = ModRoleSelectWindow.OpenWindow((id) =>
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
public class SelectRoleItemAttribute : Attribute
{
    public SelectRoleItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectRoleItemAttributeDrawer : OdinAttributeDrawer<SelectRoleItemAttribute, CfgCareerRole>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerRole> entry, SelectRoleItemAttribute attribute, GUIContent label)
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
                GUILayout.Label(entry.SmartValue.ID.ToString() + " " + LocalizationWindow.GetString(entry.SmartValue._name) + " " + entry.SmartValue._position.ToString());

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                ModRoleSelectWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class ModRoleSelectWindow : OdinMenuEditorWindow
{
    public static ModRoleSelectWindow instance;

    public Action<UInt32> _callback;

    bool _over;

    List<SelectRoleList> values = new List<SelectRoleList>();

    public static ModRoleSelectWindow OpenWindow(Action<UInt32> callback)
    {
        ModRoleSelectWindow window = GetWindow<ModRoleSelectWindow>(true, "Select Role", true);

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
        ModCfgManager.GetDirectories(Application.dataPath + "/Resources/Career/Roles", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            List<string> files = new List<string>();
            ModCfgManager.GetFiles(dirs[i], ref files);
            SelectRoleList ts = (SelectRoleList)ScriptableObject.CreateInstance("SelectRoleList");
            values.Add(ts);
            for (int j = 0; j < files.Count; j++)
            {
                CfgCareerRole item = Resources.Load<CfgCareerRole>(files[j]);
                if (item != null)
                {
                    ts.Values.Add(item);
                }
            }

            string dir = dirs[i].Replace(Application.dataPath + "/Resources/Career/", "");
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