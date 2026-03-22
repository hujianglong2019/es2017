//#if UNITY_EDITOR
//using System;
//using UnityEngine;
//using Sirenix.OdinInspector.Editor;
//using UnityEditor;
//using Sirenix.Utilities.Editor;
//using Sirenix.Utilities;
//using System.Collections.Generic;
//using Sirenix.OdinInspector;

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class SelectTeamAttribute : Attribute
//{
//    public SelectTeamAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class SelectTeamAttributeDrawer : OdinAttributeDrawer<SelectTeamAttribute, UInt32>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectTeamAttribute attribute, GUIContent label)
//    {

//        SirenixEditorGUI.BeginIndentedHorizontal();
//        {
//            var hideLabel = label == null;
//            if (hideLabel == false)
//            {
//                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
//            }
//            else
//            {
//                GUILayout.Space(5);
//            }

 
//            GUILayout.Space(4);
//            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
//            {
//                ModItemSelectManagerWindow itemWindow = ModItemSelectManagerWindow.OpenWindow((id) => {
//                    entry.SmartValue = id;
//                    entry.ApplyChanges();
//                });
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class SelectTeamItemAttribute : Attribute
//{
//    public SelectTeamItemAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class SelectItemItemAttributeDrawer : OdinAttributeDrawer<SelectTeamItemAttribute, CfgTeam>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgTeam> entry, SelectTeamItemAttribute attribute, GUIContent label)
//    {
//        SirenixEditorGUI.BeginIndentedHorizontal();
//        {
//            var hideLabel = label == null;
//            if (hideLabel == false)
//            {
//                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
//            }
//            else
//            {
//                GUILayout.Space(5);
//            }

//            GUILayout.Space(4);
//            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
//            {
//                ModItemSelectManagerWindow.instance.SetID(entry.SmartValue.ID);
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}

//[InitializeOnLoad]
//[SirenixEditorConfig]
//public class ModTeamSelectManager : ScriptableObject
//{
//     [PropertyOrder(20)]
//    [SerializeField]
//    [DisableContextMenu(true, false)]
//    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
//    [SelectTeamItem]
//    private List<CfgTeam> _teams = new List<CfgTeam>();

//    public List<CfgTeam> Teams
//    {
//        get { return this._teams; }
//    }

//    public void Init(ModDialogManager dialogManager)
//    {
//        for (int i = 0; i < dialogManager.Dialogs.Count; i++)
//        {
//            Dialogs.Add(dialogManager.Dialogs[i].Clone());
//        }
//    }
//}

//public class ModTeamSelectManagerWindow : OdinMenuEditorWindow
//{
//    public static ModTeamSelectManagerWindow instance;

//    public static ModTeamSelectManagerWindow OpenWindow(Action<UInt32> callback, bool closeGetZero = false)
//    {
//        //创建窗口
//        //Rect wr = new Rect(0, 100, 1000, 900);
//        ModTeamSelectManagerWindow window = GetWindow<ModTeamSelectManagerWindow>(true, "Select Team", true);

//        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

//        instance = window;

//        window._callback = callback;
//        window._closeGetZero = closeGetZero;

//        return window;
//    }

//    public static ModTeamSelectManagerWindow OpenWindowForBlueprint(int x, int y, ItemSelectDelegateForBlueprint callback, bool closeGetZero = false)
//    {
//        ModTeamSelectManagerWindow window = GetWindow<ModTeamSelectManagerWindow>(true, "Select Team", true);

//        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

//        instance = window;

//        window._callbackForBlueprint = callback;
//        window._closeGetZero = closeGetZero;
//        window._blueprintParamX = x;
//        window._blueprintParamY = y;

//        return window;
//    }

//    public delegate void ItemSelectDelegateForBlueprint(int x, int y, uint value);
//    public ItemSelectDelegateForBlueprint _callbackForBlueprint;
//    public int _blueprintParamX, _blueprintParamY;

//    public Action<UInt32> _callback;

//    public bool _closeGetZero;

//    private ModTeamSelectManager _itemManager;

//    bool _over;

//    public void SetID(UInt32 id)
//    {
//        //if (EditorUtility.DisplayDialog("Confirm", "Are you sure to select " + id + " ?", "Yes", "No"))
//        //{
//        //    if (null != _callback)
//        //    {
//        //        _callback(id);
//        //    }

//        //    _over = true;
//        //}

//        if (null != _callback)
//            _callback(id);

//        if (null != _callbackForBlueprint)
//            _callbackForBlueprint(_blueprintParamX, _blueprintParamY, id);

//        _over = true;
//    }

//    protected override OdinMenuTree BuildMenuTree()
//    {
//        _itemManager = ScriptableObject.CreateInstance<ModItemSelectManager>();
//        _itemManager.Init(AssetDatabase.LoadAssetAtPath<ModItemManager>("Assets/Assets/Config/ModItemManager.asset"));

//        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
//            {
//                { "Item",  _itemManager,    EditorIcons.House},
//            };

//        return tree;
//    }

//    protected override void OnEndDrawEditors()
//    {
//        base.OnEndDrawEditors();

//        if (_over)
//            Close();
//    }

//    protected override void OnDestroy()
//    {
//        _itemManager = null;

//        if (!_over && _closeGetZero)
//        {
//            if (null != _callback)
//                _callback(0);

//            if (null != _callbackForBlueprint)
//                _callbackForBlueprint(_blueprintParamX, _blueprintParamY, 0);
//        }

//        base.OnDestroy();
//    }
//}

//#endif