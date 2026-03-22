using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgNPCAttribute : Attribute
{
    public CfgNPCAttribute()
    {
    }
}

[OdinDrawer]
public class CfgNPCAttributeDrawer : OdinAttributeDrawer<CfgNPCAttribute, CfgCareerNPC>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerNPC> entry, CfgNPCAttribute attribute, GUIContent label)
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

            string name = LocalizationWindow.GetString(entry.SmartValue._roleData._name);

            GUILayout.Label(entry.SmartValue.ID + "_" + name);
            if(entry.SmartValue._relationTag!="")
            {
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._relationTag));
                //bool checkRef = true;
                //for(int i=0;i< entry.SmartValue._relationTalent.Count;i++)
                //{
                //    if(entry.SmartValue._relationTalent[i]._talent ==null)
                //    {
                //        checkRef = false;
                //        break;
                //    }
                //}

                //if(!checkRef)
                //{
                //    GUILayout.Label("<color=red>Talent NULL</color>");
                //}
            }
               

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgNPCWindow itemWindow = CfgNPCWindow.OpenInEditor(name);
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerNPC();
                itemWindow.NPC = entry.SmartValue;
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgNPCWindow : OdinEditorWindow
{
    public static CfgNPCWindow OpenInEditor(string name)
    {
        CfgNPCWindow window = OdinEditorWindow.GetWindow<CfgNPCWindow>(name);
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerNPC _NPC;

    public CfgCareerNPC NPC
    {
        set { this._NPC = value; }
        get { return this._NPC; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgNPCAppointmentAttribute : Attribute
{
    public CfgNPCAppointmentAttribute()
    {
    }
}

[OdinDrawer]
public class CfgNPCAppointmentAttributeDrawer : OdinAttributeDrawer<CfgNPCAppointmentAttribute, CfgCareerNPCAppointment>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerNPCAppointment> entry, CfgNPCAppointmentAttribute attribute, GUIContent label)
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

            string name = LocalizationWindow.GetString(entry.SmartValue._summary);

            GUILayout.Label(name);

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgNPCAppointmentWindow itemWindow = CfgNPCAppointmentWindow.OpenInEditor(name);
                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerNPCAppointment();
                itemWindow.NPC = entry.SmartValue;
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgNPCAppointmentWindow : OdinEditorWindow
{
    public static CfgNPCAppointmentWindow OpenInEditor(string name)
    {
        CfgNPCAppointmentWindow window = OdinEditorWindow.GetWindow<CfgNPCAppointmentWindow>(name);
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerNPCAppointment _NPC;

    public CfgCareerNPCAppointment NPC
    {
        set { this._NPC = value; }
        get { return this._NPC; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

public class CfgActionGetItemWindow : OdinEditorWindow
{
    public static CfgActionGetItemWindow OpenInEditor(string name)
    {
        CfgActionGetItemWindow window = OdinEditorWindow.GetWindow<CfgActionGetItemWindow>(name);
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);
        return window;
    }

    [SerializeField]
    private CfgCareerItem _item;

    public CfgCareerItem Item
    {
        set { this._item = value; }
        get { return this._item; }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif