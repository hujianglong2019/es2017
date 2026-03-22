using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

namespace GameNet
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class TeamAttribute : Attribute
    {
        public TeamAttribute()
        {

        }
    }

    [OdinDrawer]
    public class TeamAttributeDrawer : OdinAttributeDrawer<TeamAttribute, Team>
    {
        protected override void DrawPropertyLayout(IPropertyValueEntry<Team> entry, TeamAttribute attribute, GUIContent label)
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

                GUILayout.BeginHorizontal(GUILayout.Width(10));
                GUILayout.Label(entry.SmartValue.id.ToString());
                GUILayout.EndHorizontal();
                GUILayout.Label(AssetPreview.GetAssetPreview(entry.SmartValue.logo), GUILayout.Width(50), GUILayout.Height(50));
                GUILayout.Label(entry.SmartValue.name+" '" + entry.SmartValue.nickName + "'");

                GUILayout.Space(4);
                if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                {
                    TeamWindow itemWindow = TeamWindow.OpenInEditor();
                    if (entry.SmartValue == null)
                        entry.SmartValue = new Team();
                    itemWindow.Team = entry.SmartValue;
                }
            }
            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }

    public class TeamWindow : OdinEditorWindow
    {
        public static TeamWindow OpenInEditor()
        {
            TeamWindow window = OdinEditorWindow.GetWindow<TeamWindow>();
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
            return window;
        }

        [SerializeField]
        private Team _team;

        public Team Team
        {
            set { this._team = value; }
            get { return this._team; }
        }
    }
}


#endif