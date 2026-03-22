#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectTeamMemberAttribute : Attribute
{
    public SelectTeamMemberAttribute()
    {
    }
}

[OdinDrawer]
public class SelectTeamMemberAttributeDrawer : OdinAttributeDrawer<SelectTeamMemberAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectTeamMemberAttribute attribute, GUIContent label)
    {

        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }


            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                ModTeamMemberSelectManagerWindow itemWindow = ModTeamMemberSelectManagerWindow.OpenWindow((id) =>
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
public class SelectTeamMemberItemAttribute : Attribute
{
    public SelectTeamMemberItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectTeamMemberItemAttributeDrawer : OdinAttributeDrawer<SelectTeamMemberItemAttribute, CfgTeamMember>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgTeamMember> entry, SelectTeamMemberItemAttribute attribute, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();
        {
            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                ModTeamMemberSelectManagerWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

[InitializeOnLoad]
[SirenixEditorConfig]
public class ModTeamMemberSelectManager : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectTeamMemberItem]
    private List<CfgTeamMember> _teamMembers = new List<CfgTeamMember>();

    public List<CfgTeamMember> TeamMembers
    {
        get { return this._teamMembers; }
    }

    public void Init(ModTeamMemberManager teamMemberManager)
    {
        for (int i = 0; i < teamMemberManager.TeamMembers.Count; i++)
        {
            TeamMembers.Add(teamMemberManager.TeamMembers[i]);
        }
    }
}

public class ModTeamMemberSelectManagerWindow : OdinMenuEditorWindow
{
    public static ModTeamMemberSelectManagerWindow instance;
    public Action<UInt32> _callback;
    private ModTeamMemberSelectManager _itemSelectManager;


    public static ModTeamMemberSelectManagerWindow OpenWindow(Action<UInt32> callback)
    {
        //创建窗口
        //Rect wr = new Rect(0, 100, 1000, 900);
        ModTeamMemberSelectManagerWindow window = GetWindow<ModTeamMemberSelectManagerWindow>(true, "Select TeamMember", true);

        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

        instance = window;

        window._callback = callback;
 
        return window;
    }

    public void SetID(UInt32 id)
    {
        //if (EditorUtility.DisplayDialog("Confirm", "Are you sure to select " + id + " ?", "Yes", "No"))
        //{
        //    if (null != _callback)
        //    {
        //        _callback(id);
        //    }

        //    _over = true;
        //}

        if (null != _callback)
            _callback(id);
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        _itemSelectManager = ScriptableObject.CreateInstance<ModTeamMemberSelectManager>();
        _itemSelectManager.Init(AssetDatabase.LoadAssetAtPath<ModTeamMemberManager>("Assets/Assets/Config/ModTeamMemberManager.asset"));

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "TeamMember",  _itemSelectManager,    EditorIcons.DayCalendar},
            };

        return tree;
    }

    protected override void OnEndDrawEditors()
    {
        base.OnEndDrawEditors();
    }

    protected override void OnDestroy()
    {
        _itemSelectManager = null;

        if (null != _callback)
            _callback(0);
 

        base.OnDestroy();
    }
}

#endif