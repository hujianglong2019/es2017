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
    public class SelectMemberAttribute : Attribute
    {
        public string callback { get; set; }

        public SelectMemberAttribute()
        {

        }
    }

    [OdinDrawer]
    public class SelectMemberAttributeDrawer : OdinAttributeDrawer<SelectMemberAttribute, uint>
    {
        protected override void DrawPropertyLayout(IPropertyValueEntry<uint> entry, SelectMemberAttribute attribute, GUIContent label)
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

                MemberSelectManagerWindow.DrawInfo(entry.SmartValue);

                GUILayout.Space(4);
                if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                {
                    MemberSelectManagerWindow window = MemberSelectManagerWindow.OpenWindow((id) =>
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
    public class SelectMemberItemAttribute : Attribute
    {
        public SelectMemberItemAttribute()
        {

        }
    }

    [OdinDrawer]
    public class SelectMemberItemAttributeDrawer : OdinAttributeDrawer<SelectMemberItemAttribute, Member>
    {
        protected override void DrawPropertyLayout(IPropertyValueEntry<Member> entry, SelectMemberItemAttribute attribute, GUIContent label)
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

                MemberSelectManagerWindow.DrawInfo(entry.SmartValue);

                GUILayout.Space(4);
                if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
                {
                    MemberSelectManagerWindow.instance.SetID(entry.SmartValue.id);
                }
            }
            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }

    [InitializeOnLoad]
    [SirenixEditorConfig]
    public class MemberSelectManager : ScriptableObject
    {
        [PropertyOrder(20)]
        [SerializeField]
        [DisableContextMenu(true, false)]
        [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
        [SelectMemberItem]
        public List<Member> _members = new List<Member>();

        public void Init(MemberManager manager)
        {
            for (int i = 0; i < manager._members.Count; i++)
            {
                _members.Add(manager._members[i].Clone());
            }
        }
    }

    public class MemberSelectManagerWindow : OdinMenuEditorWindow
    {
        public static MemberSelectManagerWindow instance;

        public static MemberSelectManagerWindow OpenWindow(Action<UInt32> callback)
        {
            MemberSelectManagerWindow window = GetWindow<MemberSelectManagerWindow>(true, "Select Member", true);

            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

            instance = window;

            window._callback = callback;

            return window;
        }

        public Action<UInt32> _callback;

        private MemberSelectManager _manager;

        bool _over;

        public void SetID(UInt32 id)
        {
            _callback(id);
            _over = true;
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            _manager = ScriptableObject.CreateInstance<MemberSelectManager>();
            _manager.Init(AssetDatabase.LoadAssetAtPath<MemberManager>("Assets/Assets/GameNet/MemberManager.asset"));

            OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Member",  _manager,    EditorIcons.Pen},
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
        public static void DrawInfo(uint id)
        {
            if (id <= 0)
            {
                DrawInfo(null);
                return;
            }

            MemberManager memberManager = AssetDatabase.LoadAssetAtPath<MemberManager>("Assets/Assets/GameNet/MemberManager.asset");
            memberManager.Reset();
            Member member = memberManager.GetValue(id);
            DrawInfo(member);
        }

        public static void DrawInfo(Member member)
        {
            if (null == member)
            {
                SirenixEditorGUI.BeginIndentedHorizontal();
                GUILayout.Label("(<color=red>Null</color>)");
                SirenixEditorGUI.EndIndentedHorizontal();
                return;
            }

            SirenixEditorGUI.BeginIndentedHorizontal();

            GUILayout.BeginHorizontal(GUILayout.Width(10));
            GUILayout.Label(member.id.ToString());
            GUILayout.EndHorizontal();
            GUILayout.Label(AssetPreview.GetAssetPreview(member.figure), GUILayout.Width(50), GUILayout.Height(50));
            GUILayout.Label(member.FullName);

            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }
}
#endif