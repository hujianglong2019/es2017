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
public class SelectNPCAttribute : Attribute
{
    public SelectNPCAttribute()
    {

    }
}

[OdinDrawer]
public class SelectNPCAttributeDrawer : OdinAttributeDrawer<SelectNPCAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectNPCAttribute attribute, GUIContent label)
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

            CfgCareerNPC NPC = ModCfgManager.GetCfgNPC(entry.SmartValue);

            if (null == NPC || string.IsNullOrEmpty(NPC._roleData._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(NPC._roleData._name));

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                SelectNPCWindow itemWindow = SelectNPCWindow.OpenWindow((id) =>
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
public class SelectNPCItemAttribute : Attribute
{
    public SelectNPCItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectNPCItemAttributeDrawer : OdinAttributeDrawer<SelectNPCItemAttribute, CfgCareerNPC>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerNPC> entry, SelectNPCItemAttribute attribute, GUIContent label)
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

            if (string.IsNullOrEmpty(entry.SmartValue._roleData._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(entry.SmartValue.ID + "_" + LocalizationWindow.GetString(entry.SmartValue._roleData._name));

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                SelectNPCWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class SelectNPCWindow : OdinMenuEditorWindow
{
    public static SelectNPCWindow instance;

    public Action<UInt32> _callback;

    bool _over;

    List<SelectNPCList> values = new List<SelectNPCList>();

    public static SelectNPCWindow OpenWindow(Action<UInt32> callback)
    {
        SelectNPCWindow window = GetWindow<SelectNPCWindow>(true, "Select NPC", true);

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
        ModCfgManager.GetDirectories(Application.dataPath + "/Resources/Career/Npcs", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            List<string> files = new List<string>();
            ModCfgManager.GetFiles(dirs[i], ref files);
            SelectNPCList ts = (SelectNPCList)ScriptableObject.CreateInstance("SelectNPCList");
            values.Add(ts);
            for (int j = 0; j < files.Count; j++)
            {
                CfgCareerNPC item = Resources.Load<CfgCareerNPC>(files[j]);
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