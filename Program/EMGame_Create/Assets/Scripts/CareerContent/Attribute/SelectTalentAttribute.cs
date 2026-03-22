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
public class SelectTalentAttribute : Attribute
{
    public SelectTalentAttribute()
    {

    }
}

[OdinDrawer]
public class SelectTalentAttributeDrawer : OdinAttributeDrawer<SelectTalentAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectTalentAttribute attribute, GUIContent label)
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

            CfgCareerTalent Talent = ModCfgManager.GetCfgTalent(entry.SmartValue);

            if (null == Talent || string.IsNullOrEmpty(Talent._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(Talent._name));

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                SelectTalentWindow itemWindow = SelectTalentWindow.OpenWindow((id) =>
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
public class SelectTalentItemAttribute : Attribute
{
    public SelectTalentItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectTalentItemAttributeDrawer : OdinAttributeDrawer<SelectTalentItemAttribute, CfgCareerTalent>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTalent> entry, SelectTalentItemAttribute attribute, GUIContent label)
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
                SelectTalentWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class SelectTalentWindow : OdinMenuEditorWindow
{
    public static SelectTalentWindow instance;
    public Action<UInt32> _callback;
    bool _over;
    List<SelectTalentList> values = new List<SelectTalentList>();

    public static SelectTalentWindow OpenWindow(Action<UInt32> callback)
    {
        SelectTalentWindow window = GetWindow<SelectTalentWindow>(true, "Select Talent", true);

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
        ModCfgManager.GetDirectories(Application.dataPath + "/Resources/Career/Talent", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            List<string> files = new List<string>();
            ModCfgManager.GetFiles(dirs[i], ref files);
            SelectTalentList ts = (SelectTalentList)ScriptableObject.CreateInstance("SelectTalentList");
            values.Add(ts);
            for (int j = 0; j < files.Count; j++)
            {
                CfgCareerTalent item = Resources.Load<CfgCareerTalent>(files[j]);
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