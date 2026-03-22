using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

public class ModWindowOut : OdinMenuEditorWindow
{
    public static ModWindowOut _instance;

    //[MenuItem("Mod/Content")]
    public static void OpenWindow()
    {
        var window = GetWindow<ModWindowOut>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);
        _instance = window;
    }

    ModChampionManager _modChampionManager;
    ModTeamManager _modTeamManager;
    ModTeamOpponentManager _modTeamOpponentManager;

    protected override OdinMenuTree BuildMenuTree()
    {
        _modChampionManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionManager>("Assets/Resources/Config/ModChampionManager.asset");
        _modTeamManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamManager>("Assets/Resources/Config/ModTeamManager.asset");
        _modTeamOpponentManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamOpponentManager>("Assets/Resources/Config/ModTeamOpponentManager.asset");

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
        {
            { "Team", _modTeamManager,    EditorIcons.Flag},
            { "TeamOpponent", _modTeamOpponentManager,    EditorIcons.DayCalendar},
            { "Champion", _modChampionManager,    EditorIcons.Crosshair},
        };

        return tree;
    }

    protected override void OnDestroy()
    {
        _modTeamManager.Save();
        _modTeamOpponentManager.Save();

        UnityEditor.EditorUtility.SetDirty(_modChampionManager);
        AssetDatabase.SaveAssets();

        base.OnDestroy();
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
    }
}

#endif