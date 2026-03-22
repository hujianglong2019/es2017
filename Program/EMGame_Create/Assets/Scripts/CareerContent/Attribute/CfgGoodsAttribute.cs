using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgGoodsAttribute : Attribute
{
    public CfgGoodsAttribute()
    {
    }
}

[OdinDrawer]
public class CfgGoodsAttributeDrawer : OdinAttributeDrawer<CfgGoodsAttribute, CfgCareerGoods>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerGoods> entry, CfgGoodsAttribute attribute, GUIContent label)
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
            //SirenixEditorGUI.BeginIndentedHorizontal();

            string lableText = entry.SmartValue._id.ToString();
            if(string.IsNullOrEmpty(entry.SmartValue._name))
            {
                lableText += " Null";
            }
            else
            {
                lableText += " " + LocalizationWindow.GetString(entry.SmartValue._name);
            }

            GUILayout.Label(lableText);

            //SirenixEditorGUI.EndIndentedHorizontal();

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgGoodsWindow itemWindow = CfgGoodsWindow.OpenInEditor();
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerGoods();
                itemWindow.Goods = entry.SmartValue;
                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgGoodsWindow : OdinEditorWindow
{
    public static CfgGoodsWindow OpenInEditor()
    {
        CfgGoodsWindow window = OdinEditorWindow.GetWindow<CfgGoodsWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerGoods _Goods;

    public CfgCareerGoods Goods
    {
        set { this._Goods = value; }
        get { return this._Goods; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif