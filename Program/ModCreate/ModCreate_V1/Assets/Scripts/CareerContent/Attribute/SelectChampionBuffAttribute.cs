#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class SelectChampionBuffAttribute : Attribute
//{
//    public SelectChampionBuffAttribute()
//    {

//    }
//}

//[OdinDrawer]
//public class SelectChampionBuffAttributeDrawer : OdinAttributeDrawer<SelectChampionBuffAttribute, UInt32>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectChampionBuffAttribute attribute, GUIContent label)
//    {

//        SirenixEditorGUI.BeginIndentedHorizontal();
//        {
//            var hideLabel = label == null;
//            if (hideLabel == false)
//            {
//                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
//            }
//            else
//            {
//                GUILayout.Space(5);
//            }

//            GUILayout.Label(entry.SmartValue.ToString());

//            GUILayout.Space(4);

//            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
//            {
//                ModChampionBuffSelectWindow itemWindow = ModChampionBuffSelectWindow.OpenWindow((id) =>
//                {
//                    entry.SmartValue = id;
//                    entry.ApplyChanges();
//                });
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class SelectChampionBuffItemAttribute : Attribute
//{
//    public SelectChampionBuffItemAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class SelectChampionBuffItemAttributeDrawer : OdinAttributeDrawer<SelectChampionBuffItemAttribute, CfgChampionBuff>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionBuff> entry, SelectChampionBuffItemAttribute attribute, GUIContent label)
//    {

//        SirenixEditorGUI.BeginIndentedHorizontal();
//        {
//            var hideLabel = label == null;
//            if (hideLabel == false)
//            {
//                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
//            }
//            else
//            {
//                GUILayout.Space(5);
//            }

//            GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue.ID.ToString() + "_" + entry.SmartValue._summary));

//            GUILayout.Space(4);
//            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
//            {
//                ModChampionBuffSelectWindow.instance.SetID(entry.SmartValue.ID);
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}


//public class ModChampionBuffSelectManager : ScriptableObject
//{
//    [PropertyOrder(20)]
//    [SerializeField]
//    [DisableContextMenu(true, false)]
//    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
//    [SelectChampionBuffItem]
//    private List<CfgChampionBuff> _ChampionBuffs = new List<CfgChampionBuff>();

//    public List<CfgChampionBuff> ChampionBuffs
//    {
//        get { return this._ChampionBuffs; }
//    }

//    public void Init(ModChampionBuffManager ChampionBuffManager)
//    {
//        for (int i = 0; i < ChampionBuffManager.ChampionBuffs.Count; i++)
//        {
//            ChampionBuffs.Add(ChampionBuffManager.ChampionBuffs[i].Clone());
//        }
//    }
//}

//public class ModChampionBuffSelectWindow : OdinMenuEditorWindow
//{
//    public static ModChampionBuffSelectWindow instance;

//    public static ModChampionBuffSelectWindow OpenWindow(Action<UInt32> callback)
//    {
//        //ModWindow._windowCounter++;

//        //创建窗口
//        //Rect wr = new Rect(0, 100, 1000, 900);
//        ModChampionBuffSelectWindow window = GetWindow<ModChampionBuffSelectWindow>(true, "Select ChampionBuff", true);

//        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

//        instance = window;

//        window._callback = callback;

//        return window;
//    }

//    public Action<UInt32> _callback;

//    private ModChampionBuffSelectManager _ChampionBuffManager;

//    bool _over;

//    public void SetID(UInt32 id)
//    {
//        //if (EditorUtility.DisplayChampionBuff("Confirm", "Are you sure to select " + id + " ?", "Yes", "No"))
//        //{
//        //    if (null != _callback)
//        //    {
//        //        _callback(id);
//        //    }

//        //    _over = true;
//        //}

//        _callback(id);
//        _over = true;
//    }

//    protected override OdinMenuTree BuildMenuTree()
//    {
//        _ChampionBuffManager = ScriptableObject.CreateInstance<ModChampionBuffSelectManager>();
//        _ChampionBuffManager.Init(AssetDatabase.LoadAssetAtPath<ModChampionBuffManager>("Assets/Assets/Config/ModChampionBuffManager.asset"));

//        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
//            {
//                { "ChampionBuff",  _ChampionBuffManager,    EditorIcons.Pen},
//            };

//        return tree;
//    }

//    protected override void OnGUI()
//    {
//        base.OnGUI();

//        if (_over)
//            Close();
//    }

//    protected override void OnDestroy()
//    {
//        //ModWindow._windowCounter--;
//        _ChampionBuffManager = null;
//        base.OnDestroy();
//    }
//}


#endif