using System;
using System.Collections.Generic;
using UnityEngine;
using NodeCanvas.DialogueTrees;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModDialogManager.asset", menuName = "Config/Create ModDialogManager")]
public class ModDialogManager : ScriptableObject
{
//    [HideInInspector]
//    public UInt32 _currentID;

//    [HideInInspector]
//    public bool _showFilter;

//#if UNITY_EDITOR
//    [DialogFilter]
//#endif
//    public string _filter;

//#if UNITY_EDITOR
//    [PropertyOrder(20)]
//    [SerializeField]
//    [DisableContextMenu(true, false)]
//    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, AlwaysAddDefaultValue = true, OnElementRemove = "OnElementRemove")]
//    [HideIf("_showFilter")]
//    //[CfgDialogAttribute]
//#endif
//    public List<CfgCareerDialog> _dialogs = new List<CfgCareerDialog>();

//#if UNITY_EDITOR
//    [PropertyOrder(20)]
//    [SerializeField]
//    [DisableContextMenu(true, false)]
//    [ListDrawerSettings(IsReadOnly = true)]
//    [ShowIf("_showFilter")]
//    //[CfgDialogAttribute]
//#endif
//    public List<CfgCareerDialog> _filterDialogs = new List<CfgCareerDialog>();

    public static Action<DialogueTree, string, Action<bool>> OnStartDialogue;
    public static Action<DialogueTree, Action> OnStartDialogueByID;

    public static void StartDialogue(DialogueTree dialog, Action callback)
    {
        if (dialog != null)
        {
            OnStartDialogueByID(dialog, callback);
        }
    }

    public static void StartDialogue(DialogueTree dialogue, string actorName, Action<bool> callback = null)
    {
        if (dialogue != null)
        {
            OnStartDialogue(dialogue, actorName, callback);
        }
    }

//    public List<CfgCareerDialog> Dialogs
//    {
//        get { return this._dialogs; }
//    }

//    public ModDialogManager Clone()
//    {
//        return (ModDialogManager)this.MemberwiseClone();
//    }

//    public UInt32 GetID()
//    {
//        return ++_currentID;
//    }

//    void OnElementRemove(int index)
//    {
//#if UNITY_EDITOR
//        if (_dialogs.Count > index && _dialogs[index] != null && _dialogs[index]._dialog != null)
//        {
//            string path = Application.dataPath + "/Assets/Config/Dialog/" + _dialogs[index]._dialog.name + ".asset";
//            if (System.IO.File.Exists(path))
//            {
//                (new System.IO.FileInfo(path)).IsReadOnly = false;
//                System.IO.File.Delete(path);
//                UnityEditor.AssetDatabase.Refresh();
//            }
//        }
//#endif
//    }

    //#region Singleton
    //private static ModDialogManager _instance;
    //public static ModDialogManager Instance
    //{
    //    get
    //    {
    //        if (_instance == null)
    //            _instance = new ModDialogManager();

    //        return _instance;
    //    }
    //}
    //public static bool Exist
    //{
    //    get
    //    {
    //        return _instance != null;
    //    }
    //}
    //#endregion

    private Dictionary<UInt32, CfgCareerDialog> _allDialogs;

    public void ResetDic()
    {
        //_filterDialogs.Clear();

        //_allDialogs = new Dictionary<uint, CfgCareerDialog>();
        //foreach (var item in Dialogs)
        //{
        //    _allDialogs.Add(item.ID, item);
        //}
    }

    //public CfgCareerDialog GetDialog(UInt32 id)
    //{
    //    CfgCareerDialog result;
    //    _allDialogs.TryGetValue(id, out result);
    //    return result;
    //}

    //public static void LoadAssetBundle(AssetBundle ab)
    //{
    //    _instance = ab.LoadAsset<ModDialogManager>("ModDialogManager").Clone();
    //    _instance.ResetDic();
    //}
}