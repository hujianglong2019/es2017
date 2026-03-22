using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgNPCActivityAttribute : Attribute
{
    public CfgNPCActivityAttribute()
    {
    }
}

[OdinDrawer]
public class CfgNPCActivityAttributeDrawer : OdinAttributeDrawer<CfgNPCActivityAttribute, CfgCareerNPCActivity>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerNPCActivity> entry, CfgNPCActivityAttribute attribute, GUIContent label)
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
            SirenixEditorGUI.BeginIndentedHorizontal();

            if (string.IsNullOrEmpty(entry.SmartValue._summery))
            {
                GUILayout.Label("<color=red>NULL</color>");
            }
            else
            {
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._summery));
            }

            SirenixEditorGUI.EndIndentedHorizontal();

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgNPCActivityWindow itemWindow = CfgNPCActivityWindow.OpenInEditor();
                itemWindow._npc = 0;
                InspectorProperty pp = entry.Property;
                while (null != pp)
                {
                    if (null != pp.ParentValues[0])
                    {
                        Debug.Log(pp.ParentValues[0]);
                        if (pp.ParentValues[0] is CfgCareerNPC)
                        {
                            itemWindow._npc = ((CfgCareerNPC)pp.ParentValues[0]).ID;
                            break;
                        }
                        else
                            pp = pp.Parent;
                    }
                    else
                    {
                        break;
                    }
                }
                if (entry.SmartValue == null)
                        entry.SmartValue = new CfgCareerNPCActivity();
                    itemWindow.NPCActivity = entry.SmartValue;

                entry.Values.ForceMarkDirty();
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgNPCActivityWindow : OdinEditorWindow
{
    public static CfgNPCActivityWindow OpenInEditor()
    {
        CfgNPCActivityWindow window = OdinEditorWindow.GetWindow<CfgNPCActivityWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [HideInInspector]
    public uint _npc;

    [SerializeField]
    private CfgCareerNPCActivity _NPCActivity;

    public CfgCareerNPCActivity NPCActivity
    {
        set { this._NPCActivity = value; }
        get { return this._NPCActivity; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif