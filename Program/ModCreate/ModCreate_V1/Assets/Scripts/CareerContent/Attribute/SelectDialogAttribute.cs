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
//public class SelectDialogAttribute : Attribute
//{
//    public SelectDialogAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class SelectDialogAttributeDrawer : OdinAttributeDrawer<SelectDialogAttribute, UInt32>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectDialogAttribute attribute, GUIContent label)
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

//            CfgCareerDialog dialog = ModCfgManager.GetCfgDialog(entry.SmartValue);
//            if(null != dialog)
//                GUILayout.Label(dialog._summery); 
//            else
//                GUILayout.Label("Null");

//            GUILayout.Space(4);

//            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
//            {
//                ModDialogSelectWindow itemWindow = ModDialogSelectWindow.OpenWindow((id) =>
//                {
//                    entry.SmartValue = id;
//                    entry.ApplyChanges();
//                });
//            }

//            if (SirenixEditorGUI.IconButton(EditorIcons.X))
//            {
//                entry.SmartValue = 0;
//                entry.ApplyChanges();
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class SelectDialogItemAttribute : Attribute
//{
//    public SelectDialogItemAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class SelectDialogItemAttributeDrawer : OdinAttributeDrawer<SelectDialogItemAttribute, CfgCareerDialog>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerDialog> entry, SelectDialogItemAttribute attribute, GUIContent label)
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

//            GUILayout.Label(entry.SmartValue._summery);

//            GUILayout.Space(4);
//            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
//            {
//                ModDialogSelectWindow.instance.SetID(entry.SmartValue.ID);
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}


//public class ModDialogSelectManager : ScriptableObject
//{
//    [PropertyOrder(20)]
//    [SerializeField]
//    [DisableContextMenu(true, false)]
//    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
//    [SelectDialogItem]
//    private List<CfgCareerDialog> _dialogs = new List<CfgCareerDialog>();

//    public List<CfgCareerDialog> Dialogs
//    {
//        get { return this._dialogs; }
//    }

//    public void Init(ModDialogManager dialogManager)
//    {
//        for (int i = 0; i < dialogManager.Dialogs.Count; i++)
//        {
//            Dialogs.Add(dialogManager.Dialogs[i].Clone());
//        }
//    }
//}

//public class ModDialogSelectWindow : OdinMenuEditorWindow
//{
//    public static ModDialogSelectWindow instance;

//    public static ModDialogSelectWindow OpenWindow(Action<UInt32> callback)
//    {
//        //ModWindow._windowCounter++;

//        //创建窗口
//        //Rect wr = new Rect(0, 100, 1000, 900);
//        ModDialogSelectWindow window = GetWindow<ModDialogSelectWindow>(true, "Select Dialog", true);

//        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

//        instance = window;

//        window._callback = callback;

//        return window;
//    }

//    public Action<UInt32> _callback;

//    private ModDialogSelectManager _dialogManager;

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

//        _callback(id);
//        _over = true;
//    }

//    protected override OdinMenuTree BuildMenuTree()
//    {
//        _dialogManager = ScriptableObject.CreateInstance<ModDialogSelectManager>();
//        _dialogManager.Init(AssetDatabase.LoadAssetAtPath<ModDialogManager>("Assets/Assets/Config/ModDialogManager.asset"));

//        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
//            {
//                { "Dialog",  _dialogManager,    EditorIcons.Pen},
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
//        _dialogManager = null;
//        base.OnDestroy();
//    }
//}


//#endif