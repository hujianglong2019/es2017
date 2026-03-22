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
    public class CupAttribute : Attribute
    {
        public CupAttribute()
        {

        }
    }

    [OdinDrawer]
    public class CupAttributeDrawer : OdinAttributeDrawer<CupAttribute, Cup>
    {
        protected override void DrawPropertyLayout(IPropertyValueEntry<Cup> entry, CupAttribute attribute, GUIContent label)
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
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue.name + " '" + entry.SmartValue.abbreviation + "'"));

                GUILayout.Space(4);
                if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                {
                    CupWindow itemWindow = CupWindow.OpenInEditor();
                    if (entry.SmartValue == null)
                        entry.SmartValue = new Cup();
                    itemWindow.Cup = entry.SmartValue;
                }
            }
            SirenixEditorGUI.EndIndentedHorizontal();
        }
    }

    public class CupWindow : OdinEditorWindow
    {
        public static CupWindow OpenInEditor()
        {
            CupWindow window = OdinEditorWindow.GetWindow<CupWindow>();
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
            return window;
        }

        [SerializeField]
        private Cup _cup;

        public Cup Cup
        {
            set { this._cup = value; }
            get { return this._cup; }
        }
    }
}


#endif