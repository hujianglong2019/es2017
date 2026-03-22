using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

public class ModWindow : OdinMenuEditorWindow
{
    [MenuItem("EMGame/Mod Window")]
    private static void OpenWindow()
    {
        var window = GetWindow<ModWindow>();
        // Nifty little trick to quickly position the window in the middle of the editor.
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        ModTeamManager _teamManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamManager>("Assets/Assets/Config/ModTeamManager.asset");

        ModTeamMemberManager _teamMemberManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamMemberManager>("Assets/Assets/Config/ModTeamMemberManager.asset");

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Team",  _teamManager,EditorIcons.Car},
                { "TeamMember",  _teamMemberManager,EditorIcons.DayCalendar}
            };

        tree.Selection.OnSelectionChanged += OnSelectionChanged;

        return tree;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
    }

    protected void OnSelectionChanged()
    {
        
    }
}

#endif