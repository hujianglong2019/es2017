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
public class SelectStoreAttribute : Attribute
{
    public SelectStoreAttribute()
    {

    }
}

[OdinDrawer]
public class SelectStoreAttributeDrawer : OdinAttributeDrawer<SelectStoreAttribute, string>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<string> entry, SelectStoreAttribute attribute, GUIContent label)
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

            CfgCareerStore store = ModCfgManager.GetCfgStore(entry.SmartValue);
            GUILayout.Space(4);
            if (null == store || string.IsNullOrEmpty(store._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(store._name));

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                ModStoreSelectWindow itemWindow = ModStoreSelectWindow.OpenWindow((name) =>
                {
                    entry.SmartValue = name;
                    entry.ApplyChanges();
                    bool modify = entry.ApplyChanges();
                    if (modify)
                    {
                        AssetDatabase.SaveAssets();
                        AssetDatabase.Refresh();
                    }
                });
            }

            //if (SirenixEditorGUI.IconButton(EditorIcons.X))
            //{
            //    entry.SmartValue = 0;
            //    entry.ApplyChanges();
            //}
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectStoreItemAttribute : Attribute
{
    public SelectStoreItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectStoreItemAttributeDrawer : OdinAttributeDrawer<SelectStoreItemAttribute, CfgCareerStore>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerStore> entry, SelectStoreItemAttribute attribute, GUIContent label)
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

            GUILayout.Label(entry.SmartValue.name);

            if (string.IsNullOrEmpty(entry.SmartValue._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._name));

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                ModStoreSelectWindow.instance.SetID(entry.SmartValue._name);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class ModStoreSelectManager : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectStoreItem]
    private List<CfgCareerStore> _values = new List<CfgCareerStore>();

    public List<CfgCareerStore> Values
    {
        get { return this._values; }
    }

    public void Init(ModStoreManager StoreManager)
    {
        for (int i = 0; i < StoreManager.Stores.Count; i++)
        {
            Values.Add(StoreManager.Stores[i].Clone());
        }
    }
}

public class ModStoreSelectWindow : OdinMenuEditorWindow
{
    public static ModStoreSelectWindow instance;

    public static ModStoreSelectWindow OpenWindow(Action<string> callback)
    {
        //ModWindow._windowCounter++;

        //创建窗口
        //Rect wr = new Rect(0, 100, 1000, 900);
        ModStoreSelectWindow window = GetWindow<ModStoreSelectWindow>(true, "Select Store", true);

        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

        instance = window;

        window._callback = callback;

        return window;
    }

    public Action<string> _callback;

    private ModStoreSelectManager _selectManager;

    bool _over;

    public void SetID(string name)
    {
        //if (EditorUtility.DisplayGoods("Confirm", "Are you sure to select " + id + " ?", "Yes", "No"))
        //{
        //    if (null != _callback)
        //    {
        //        _callback(id);
        //    }

        //    _over = true;
        //}

        _callback(name);
        _over = true;
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        _selectManager = ScriptableObject.CreateInstance<ModStoreSelectManager>();
        _selectManager.Init(AssetDatabase.LoadAssetAtPath<ModStoreManager>("Assets/Resources/Config/ModStoreManager.asset"));

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Store",  _selectManager,    EditorIcons.Pen},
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
        _selectManager = null;
        base.OnDestroy();
    }
}

#endif