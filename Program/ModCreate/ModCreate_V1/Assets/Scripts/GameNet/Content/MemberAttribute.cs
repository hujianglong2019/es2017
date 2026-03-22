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
    public class MemberAttribute : Attribute
    {
        public MemberAttribute()
        {

        }
    }

    [OdinDrawer]
    public class MemberAttributeDrawer : OdinAttributeDrawer<MemberAttribute, Member>
    {
        protected override void DrawPropertyLayout(IPropertyValueEntry<Member> entry, MemberAttribute attribute, GUIContent label)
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
                GUILayout.Label(AssetPreview.GetAssetPreview(entry.SmartValue.figure), GUILayout.Width(50), GUILayout.Height(50));
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue.FullName));

                GUILayout.Space(4);
                if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                {
                    MemberWindow itemWindow = MemberWindow.OpenInEditor();
                    if (entry.SmartValue == null)
                        entry.SmartValue = new Member();
                    itemWindow.Member = entry.SmartValue;
                }
            }
            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }

    public class MemberWindow : OdinEditorWindow
    {
        public static MemberWindow OpenInEditor()
        {
            MemberWindow window = OdinEditorWindow.GetWindow<MemberWindow>();
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
            return window;
        }

        [SerializeField]
        private Member _member;

        public Member Member
        {
            set { this._member = value; }
            get { return this._member; }
        }
    }
}


#endif