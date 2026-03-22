using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;


namespace GameNet
{
    public class GameNetModWindow : OdinMenuEditorWindow
    {
        public static GameNetModWindow _instance;

        //[MenuItem("GameNet/Mod Window")]
        public static void OpenWindow()
        {
            var window = GetWindow<GameNetModWindow>();
            // Nifty little trick to quickly position the window in the middle of the editor.
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);
            _instance = window;
        }

        public  MemberManager _memberManager;
        public TeamManager _teamManager;
        public  CupManager _cupManager;

        protected override OdinMenuTree BuildMenuTree()
        {
            _memberManager = UnityEditor.AssetDatabase.LoadAssetAtPath<MemberManager>("Assets/Assets/GameNet/MemberManager.asset");
            _teamManager = UnityEditor.AssetDatabase.LoadAssetAtPath<TeamManager>("Assets/Assets/GameNet/TeamManager.asset");
            _cupManager = UnityEditor.AssetDatabase.LoadAssetAtPath<CupManager>("Assets/Assets/GameNet/CupManager.asset");

            OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Cup", _cupManager,    EditorIcons.Car},
                { "Team", _teamManager,    EditorIcons.Airplane},
                { "Member", _memberManager,    EditorIcons.SettingsCog},
            };

            tree.Selection.OnSelectionChanged += OnSelectionChanged;

            return tree;
        }

        protected override void OnDestroy()
        {
            UnityEditor.EditorUtility.SetDirty(_memberManager);
            UnityEditor.EditorUtility.SetDirty(_teamManager);
            UnityEditor.EditorUtility.SetDirty(_cupManager);
 
            AssetDatabase.SaveAssets();

            base.OnDestroy();

            Resources.UnloadUnusedAssets();
            System.GC.Collect();
        }

        protected void OnSelectionChanged()
        {
           
        }

    }
}
#endif