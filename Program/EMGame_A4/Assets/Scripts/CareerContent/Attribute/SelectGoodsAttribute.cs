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
public class SelectGoodsAttribute : Attribute
{
    public SelectGoodsAttribute()
    {

    }
}

[OdinDrawer]
public class SelectGoodsAttributeDrawer : OdinAttributeDrawer<SelectGoodsAttribute, int>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<int> entry, SelectGoodsAttribute attribute, GUIContent label)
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

            CfgCareerGoods Goods = ModCfgManager.GetCfgGoods(entry.SmartValue);

            if (null == Goods || string.IsNullOrEmpty(Goods._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(Goods._name));

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                ModGoodsSelectWindow itemWindow = ModGoodsSelectWindow.OpenWindow((id) =>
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
public class SelectGoodsItemAttribute : Attribute
{
    public SelectGoodsItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectGoodsItemAttributeDrawer : OdinAttributeDrawer<SelectGoodsItemAttribute, CfgCareerGoods>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerGoods> entry, SelectGoodsItemAttribute attribute, GUIContent label)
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
                ModGoodsSelectWindow.instance.SetID(entry.SmartValue._id);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}


public class ModGoodsSelectManager : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectGoodsItem]
    private List<CfgCareerGoods> _Goodss = new List<CfgCareerGoods>();

    public List<CfgCareerGoods> Goodss
    {
        get { return this._Goodss; }
    }

    public void Init(ModGoodsManager GoodsManager)
    {
        for (int i = 0; i < GoodsManager.Goods.Count; i++)
        {
            Goodss.Add(GoodsManager.Goods[i].Clone());
        }
    }
}

public class ModGoodsSelectWindow : OdinMenuEditorWindow
{
    public static ModGoodsSelectWindow instance;

    public static ModGoodsSelectWindow OpenWindow(Action<int> callback)
    {
        //ModWindow._windowCounter++;

        //创建窗口
        //Rect wr = new Rect(0, 100, 1000, 900);
        ModGoodsSelectWindow window = GetWindow<ModGoodsSelectWindow>(true, "Select Goods", true);

        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

        instance = window;

        window._callback = callback;

        return window;
    }

    public Action<int> _callback;

    private ModGoodsSelectManager _GoodsManager;

    bool _over;

    public void SetID(int id)
    {
        //if (EditorUtility.DisplayGoods("Confirm", "Are you sure to select " + id + " ?", "Yes", "No"))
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
        _GoodsManager = ScriptableObject.CreateInstance<ModGoodsSelectManager>();
        _GoodsManager.Init(AssetDatabase.LoadAssetAtPath<ModGoodsManager>("Assets/Resources/Config/ModGoodsManager.asset"));

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Goods",  _GoodsManager,    EditorIcons.Pen},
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
        _GoodsManager = null;
        base.OnDestroy();
    }
}


#endif