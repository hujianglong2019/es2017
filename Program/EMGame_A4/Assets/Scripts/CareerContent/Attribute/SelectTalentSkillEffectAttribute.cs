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
public class SelectTalentSkillEffectAttribute : Attribute
{
    public SelectTalentSkillEffectAttribute()
    {

    }
}

[OdinDrawer]
public class SelectTalentSkillEffectAttributeDrawer : OdinAttributeDrawer<SelectTalentSkillEffectAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectTalentSkillEffectAttribute attribute, GUIContent label)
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

            CfgCareerTalentSkillEffect effect = ModCfgManager.GetCfgTalentSkillEffect(entry.SmartValue);

            if (null == effect || string.IsNullOrEmpty(effect._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(effect._name));

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                SelectTalentSkillEffecttWindow itemWindow = SelectTalentSkillEffecttWindow.OpenWindow((id) =>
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
public class SelectTalentSkillEffectItemAttribute : Attribute
{
    public SelectTalentSkillEffectItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectTalentSkillEffectItemAttributeDrawer : OdinAttributeDrawer<SelectTalentItemAttribute, CfgCareerTalentSkillEffect>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerTalentSkillEffect> entry, SelectTalentItemAttribute attribute, GUIContent label)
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
                SelectTalentSkillEffecttWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class SelectTalentSkillEffecttWindow : OdinMenuEditorWindow
{
    public static SelectTalentSkillEffecttWindow instance;
    public Action<UInt32> _callback;
    bool _over;
    List<SelectTalentSkillEffectList> values = new List<SelectTalentSkillEffectList>();

    public static SelectTalentSkillEffecttWindow OpenWindow(Action<UInt32> callback)
    {
        SelectTalentSkillEffecttWindow window = GetWindow<SelectTalentSkillEffecttWindow>(true, "Select SkillEffect", true);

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
        ModCfgManager.GetDirectories(Application.dataPath + "/Resources/Career/TalentSkillEffect", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            List<string> files = new List<string>();
            ModCfgManager.GetFiles(dirs[i], ref files);
            SelectTalentSkillEffectList ts = (SelectTalentSkillEffectList)ScriptableObject.CreateInstance("SelectTalentSkillEffectList");
            values.Add(ts);
            for (int j = 0; j < files.Count; j++)
            {
                CfgCareerTalentSkillEffect item = Resources.Load<CfgCareerTalentSkillEffect>(files[j]);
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