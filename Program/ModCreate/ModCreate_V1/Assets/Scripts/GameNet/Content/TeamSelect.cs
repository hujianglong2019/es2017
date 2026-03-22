#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;
namespace GameNet
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class SelectTeamAttribute : Attribute
    {
        public string callback { get; set; }

        public SelectTeamAttribute()
        {

        }
    }

    [OdinDrawer]
    public class SelectTeamAttributeDrawer : OdinAttributeDrawer<SelectTeamAttribute, uint>
    {
        protected override void DrawPropertyLayout(IPropertyValueEntry<uint> entry, SelectTeamAttribute attribute, GUIContent label)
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

                TeamSelectManagerWindow.DrawInfo(entry.SmartValue);

                GUILayout.Space(4);
                if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                {
                    TeamSelectManagerWindow window = TeamSelectManagerWindow.OpenWindow((id) =>
                    {
                        entry.SmartValue = id;
                        entry.ApplyChanges();
                    });
                }
            }
            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class SelectTeamItemAttribute : Attribute
    {
        public SelectTeamItemAttribute()
        {

        }
    }

    [OdinDrawer]
    public class SelectTeamItemAttributeDrawer : OdinAttributeDrawer<SelectTeamItemAttribute, Team>
    {
        protected override void DrawPropertyLayout(IPropertyValueEntry<Team> entry, SelectTeamItemAttribute attribute, GUIContent label)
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

                TeamSelectManagerWindow.DrawInfo(entry.SmartValue);

                GUILayout.Space(4);
                if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
                {
                    TeamSelectManagerWindow.instance.SetID(entry.SmartValue.id);
                }
            }
            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }

    [InitializeOnLoad]
    [SirenixEditorConfig]
    public class TeamSelectManager : ScriptableObject
    {
        [PropertyOrder(20)]
        [SerializeField]
        [DisableContextMenu(true, false)]
        [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
        [SelectTeamItem]
        public List<Team> _Teams = new List<Team>();

        public void Init(TeamManager manager)
        {
            for (int i = 0; i < manager._teams.Count; i++)
            {
                _Teams.Add(manager._teams[i].Clone());
            }
        }
    }

    public class TeamSelectManagerWindow : OdinMenuEditorWindow
    {
        public static TeamSelectManagerWindow instance;

        public static TeamSelectManagerWindow OpenWindow(Action<UInt32> callback)
        {
            TeamSelectManagerWindow window = GetWindow<TeamSelectManagerWindow>(true, "Select Team", true);

            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

            instance = window;

            window._callback = callback;

            return window;
        }

        public Action<UInt32> _callback;

        private TeamSelectManager _manager;

        bool _over;

        public void SetID(UInt32 id)
        {
            _callback(id);
            _over = true;
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            _manager = ScriptableObject.CreateInstance<TeamSelectManager>();
            _manager.Init(AssetDatabase.LoadAssetAtPath<TeamManager>("Assets/Assets/GameNet/TeamManager.asset"));

            OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Team",  _manager,    EditorIcons.Pen},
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
            _manager = null;
            base.OnDestroy();
        }


        /// <summary>
        /// 绘制配方简略信息
        /// </summary>
        /// <param name="id"></param>
        public static void DrawInfo(System.UInt32 id)
        {
            if (id <= 0)
            {
                DrawInfo(null);
                return;
            }

            TeamManager TeamManager = AssetDatabase.LoadAssetAtPath<TeamManager>("Assets/Assets/GameNet/TeamManager.asset");
            TeamManager.Reset();
            Team Team = TeamManager.GetValue(id);
            DrawInfo(Team);
        }

        public static void DrawInfo(Team Team)
        {
            if (null == Team)
            {
                SirenixEditorGUI.BeginIndentedHorizontal();
                GUILayout.Label("<color=red>Null</color>");
                SirenixEditorGUI.EndIndentedHorizontal();
                return;
            }

            SirenixEditorGUI.BeginIndentedHorizontal();

            GUILayout.BeginHorizontal(GUILayout.Width(10));
            GUILayout.Label(Team.id.ToString());
            GUILayout.EndHorizontal();
            GUILayout.Label(AssetPreview.GetAssetPreview(Team.logo), GUILayout.Width(50), GUILayout.Height(50));
            GUILayout.Label(Team.name + " '" +Team.nickName +"'");

            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }
}
#endif