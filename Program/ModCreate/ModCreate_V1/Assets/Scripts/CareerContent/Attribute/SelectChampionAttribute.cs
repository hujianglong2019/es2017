#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectChampionAttribute : Attribute
{
    public SelectChampionAttribute()
    {

    }
}

[OdinDrawer]
public class SelectChampionAttributeDrawer : OdinAttributeDrawer<SelectChampionAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectChampionAttribute attribute, GUIContent label)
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

            CfgChampionNew Champion = ModCfgManager.GetCfgChampion(entry.SmartValue);

            if (null == Champion || string.IsNullOrEmpty(Champion._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(Champion.GetEditorLabel());

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                ModChampionSelectWindow itemWindow = ModChampionSelectWindow.OpenWindow((id) =>
                {
                    entry.SmartValue = id;
                    entry.ApplyChanges();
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
public class SelectChampionItemAttribute : Attribute
{
    public SelectChampionItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectChampionItemAttributeDrawer : OdinAttributeDrawer<SelectChampionItemAttribute, CfgChampionNew>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionNew> entry, SelectChampionItemAttribute attribute, GUIContent label)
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
                GUILayout.Label(entry.SmartValue.GetEditorLabel());

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                ModChampionSelectWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}


public class ModChampionSelectManager : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectChampionItem]
    private List<CfgChampionNew> _Champions = new List<CfgChampionNew>();

    public List<CfgChampionNew> Champions
    {
        get { return this._Champions; }
    }

    public void Init(ModChampionManager ChampionManager)
    {
        for (int i = 0; i < ChampionManager.Champions.Count; i++)
        {
            Champions.Add(ChampionManager.Champions[i].Clone());
        }
    }
}

public class ModChampionSelectWindow : OdinMenuEditorWindow
{
    public static ModChampionSelectWindow instance;

    public static ModChampionSelectWindow OpenWindow(Action<UInt32> callback)
    {
        //ModWindow._windowCounter++;

        //创建窗口
        //Rect wr = new Rect(0, 100, 1000, 900);
        ModChampionSelectWindow window = GetWindow<ModChampionSelectWindow>(true, "Select Champion", true);

        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

        instance = window;

        window._callback = callback;

        return window;
    }

    public Action<UInt32> _callback;

    private ModChampionSelectManager _ChampionManager;

    bool _over;

    public void SetID(UInt32 id)
    {
        //if (EditorUtility.DisplayChampion("Confirm", "Are you sure to select " + id + " ?", "Yes", "No"))
        //{
        //    if (null != _callback)
        //    {
        //        _callback(id);
        //    }

        //    _over = true;
        //}

        _callback(id);
        _over = true;
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        _ChampionManager = ScriptableObject.CreateInstance<ModChampionSelectManager>();
        _ChampionManager.Init(AssetDatabase.LoadAssetAtPath<ModChampionManager>("Assets/Resources/Config/ModChampionManager.asset"));

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Champion",  _ChampionManager,    EditorIcons.Pen},
            };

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
        //ModWindow._windowCounter--;
        _ChampionManager = null;
        base.OnDestroy();
    }
}


#endif