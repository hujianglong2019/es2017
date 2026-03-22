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
public class SelectSceneAttribute : Attribute
{
    public SelectSceneAttribute()
    {

    }
}

[OdinDrawer]
public class SelectSceneAttributeDrawer : OdinAttributeDrawer<SelectSceneAttribute, UInt32>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<UInt32> entry, SelectSceneAttribute attribute, GUIContent label)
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

            CfgCareerScene Scene = ModCfgManager.GetCfgScene(entry.SmartValue);

            if (null == Scene || string.IsNullOrEmpty(Scene._name))
                GUILayout.Label("无");
            else
                GUILayout.Label(LocalizationWindow.GetString(Scene._name));

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.X))
            {
                entry.Values.ForceMarkDirty();
                entry.SmartValue = 0;
                bool modify = entry.ApplyChanges();
                if (modify)
                {
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                }
            }
            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                entry.Values.ForceMarkDirty();
                ModSceneSelectWindow itemWindow = ModSceneSelectWindow.OpenWindow((id) =>
                {
                    entry.SmartValue = id;
                    bool modify = entry.ApplyChanges();
                    if (modify)
                    {
                        AssetDatabase.SaveAssets();
                        AssetDatabase.Refresh();
                    }
                });
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();

        //object parent = entry.Property.ParentValues[0];
        //if (parent is CfgCareerNPCActivityDetail || parent is CfgCareerSceneAccess || parent is CfgCareerNPCAppointment)
        //{
        //    SirenixEditorGUI.BeginIndentedHorizontal();
        //    GUILayout.Label("Position");
        //    if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
        //    {
        //        if (parent is CfgCareerNPCActivityDetail)
        //        {
        //            CfgScenePreviewWindow itemWindow = CfgScenePreviewWindow.OpenInEditor((CfgCareerNPCActivityDetail)parent);
        //            InspectorProperty pp = entry.Property.Parent;
        //            while (null != pp)
        //            {
        //                if (null != pp.ParentValues[0])
        //                {
        //                    Debug.Log(pp.ParentValues[0]);
        //                    if (pp.ParentValues[0] is CfgNPCActivityWindow)
        //                    {
        //                        itemWindow._npc = ((CfgNPCActivityWindow)pp.ParentValues[0])._npc;
        //                        break;
        //                    }
        //                    else
        //                        pp = pp.Parent;
        //                }
        //                else
        //                {
        //                    break;
        //                }
        //            }
        //        }
        //        else if(parent is CfgCareerNPCAppointment)
        //        {
        //            InspectorProperty pp = entry.Property.Parent.Parent;
        //            if(pp.ParentValues[0] is CfgCareerNPC)
        //            {
        //                CfgScenePreviewWindow itemWindow = CfgScenePreviewWindow.OpenInEditor((CfgCareerNPCAppointment)parent);
        //                itemWindow._npc = ((CfgCareerNPC)pp.ParentValues[0]).ID;
        //            }
        //        }
        //        else if (parent is CfgCareerSceneAccess)
        //        {
        //            CfgScenePreviewWindow itemWindow = CfgScenePreviewWindow.OpenInEditor((CfgCareerSceneAccess)parent);
        //        }
        //    }
        //    SirenixEditorGUI.EndIndentedHorizontal();
        //}
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SelectSceneItemAttribute : Attribute
{
    public SelectSceneItemAttribute()
    {
    }
}

[OdinDrawer]
public class SelectSceneItemAttributeDrawer : OdinAttributeDrawer<SelectSceneItemAttribute, CfgCareerScene>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerScene> entry, SelectSceneItemAttribute attribute, GUIContent label)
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

            if (string.IsNullOrEmpty(entry.SmartValue._name))
                GUILayout.Label("<color=red>NULL</color>");
            else
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._name));

            GUILayout.Space(4);
            if (SirenixEditorGUI.IconButton(EditorIcons.Checkmark))
            {
                ModSceneSelectWindow.instance.SetID(entry.SmartValue.ID);
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}


public class ModSceneSelectManager : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectSceneItem]
    private List<CfgCareerScene> _Scenes = new List<CfgCareerScene>();

    public List<CfgCareerScene> Scenes
    {
        get { return this._Scenes; }
    }

    public void Init(ModSceneManager SceneManager)
    {
        for (int i = 0; i < SceneManager._scenes.Count; i++)
        {
            Scenes.Add(SceneManager._scenes[i].Clone());
        }
    }
}

public class ModSceneSelectWindow : OdinMenuEditorWindow
{
    public static ModSceneSelectWindow instance;

    public static ModSceneSelectWindow OpenWindow(Action<UInt32> callback)
    {
        //ModWindow._windowCounter++;

        //创建窗口
        //Rect wr = new Rect(0, 100, 1000, 900);
        ModSceneSelectWindow window = GetWindow<ModSceneSelectWindow>(true, "Select Scene", true);

        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);

        instance = window;

        window._callback = callback;

        return window;
    }

    public Action<UInt32> _callback;

    private ModSceneSelectManager _SceneManager;

    bool _over;

    public void SetID(UInt32 id)
    {
        //if (EditorUtility.DisplayScene("Confirm", "Are you sure to select " + id + " ?", "Yes", "No"))
        //{
        //    if (null != _callback)
        //    {
        //        _callback(id);
        //    }

        //    _over = true;
        //}

        _callback(id);
        _over = true;
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        _SceneManager = ScriptableObject.CreateInstance<ModSceneSelectManager>();
        _SceneManager.Init(AssetDatabase.LoadAssetAtPath<ModSceneManager>("Assets/Resources/Config/ModSceneManager.asset"));

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Scene",  _SceneManager,    EditorIcons.Pen},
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
        //ModWindow._windowCounter--;
        _SceneManager = null;
        base.OnDestroy();
    }
}

public class CfgScenePreviewWindow : OdinEditorWindow
{
    //public Vector2 _rolePosition;

    public static CfgScenePreviewWindow OpenInEditor()
    {
        CfgScenePreviewWindow window = OdinEditorWindow.GetWindow<CfgScenePreviewWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);

        window.myCamera = Camera.main;

        window.renderTexture = new RenderTexture(480, 270, 1);  //获取renderTexture

        if (null == window.border)
        {
            window.border = HelperBorder.Instantiate(Resources.Load<HelperBorder>("Border"));
        }

        return window;
    }

    public static CfgScenePreviewWindow OpenInEditor(CfgCareerNPCActivityDetail detail)
    {
        CfgScenePreviewWindow window = OpenInEditor();
        window._Scene = ModCfgManager.GetCfgScene(detail._scene);
        window._detail = detail;
        window._access = null;
        window._appintment = null;
        window._npc = 0;
        //window._rolePosition = detail._position.Vector2;

        //window.role.transform.position = detail._position.Vector2;

        return window;
    }

    public static CfgScenePreviewWindow OpenInEditor(CfgCareerNPCAppointment app)
    {
        CfgScenePreviewWindow window = OpenInEditor();
        //window._Scene = ModCfgManager.GetCfgScene(app._scene);
        window._detail = null;
        window._access = null;
        window._appintment = app;
        window._npc = 0;
        //window._rolePosition = detail._position.Vector2;

        //window.role.transform.position = detail._position.Vector2;

        return window;
    }

    public static CfgScenePreviewWindow OpenInEditor(CfgCareerSceneAccess access)
    {
        CfgScenePreviewWindow window = OpenInEditor();
        window._Scene = null;// ModCfgManager.GetCfgScene(access._toScene);
        window._detail = null;
        window._appintment = null;
        window._access = access;
        //window._rolePosition = access._position.Vector2;

        //window.role.transform.position = access._position.Vector2;

        return window;
    }

    [HideInInspector]
    public CfgCareerScene _Scene;

    [HideInInspector]
    public CfgCareerNPCActivityDetail _detail;
    [HideInInspector]
    public CfgCareerSceneAccess _access;
    [HideInInspector]
    public CfgCareerNPCAppointment _appintment;
    [HideInInspector]
    public uint _npc;

    [HideInInspector]
    public Camera myCamera;  //获取摄像机
    [HideInInspector]
    public RenderTexture renderTexture;
    [HideInInspector]
    public GameObject scene;
    [HideInInspector]
    public GameObject role;
    [HideInInspector]
    public HelperBorder border;

    void Update()
    {
        if (null == scene)
        {
            if (null != _Scene && null != _Scene._prefabs[0])
            {
                scene = GameObject.Instantiate(_Scene._prefabs[0]);
                Utility.SetParent(scene.transform, null);
            }
        }

        if (null == role)
        {
            if (null != _detail || null != _access || null != _appintment)
            {
                //CfgCareerNPC cfgNPC = ModCfgManager.GetCfgNPC(_npc);
                //if (null != cfgNPC && cfgNPC._roleData._prefab != null)
                //{
                //    role = Instantiate(cfgNPC._roleData._prefab);
                //    if (null != _detail)
                //    {
                //        role.transform.position = _detail._position.Vector2;
                //    }
                //    else if(null != _appintment)
                //    {
                //        //role.transform.position = _appintment._position.Vector2;
                //    }
                //}
                //else
                //    cfgNPC = null;

                //if (null == cfgNPC)
                {
                    role = new GameObject("Role");
                    SpriteRenderer roleSP = role.AddComponent<SpriteRenderer>();
                    roleSP.sortingOrder = 1;
                    roleSP.sprite = Resources.Load<Sprite>("face_1");

                    if (null != _detail)
                        role.transform.position = _detail._position.Vector2;
                    if (null != _access)
                        role.transform.position = _access._position.Vector2;
                }
            }
        }
        else
        {
            //if (null != role)
            {
                if (null != _detail)
                {
                    _detail._position = new Position2Float(role.transform.position.x, role.transform.position.y);
                    //role.transform.position = new Vector3(_detail._position.x, _detail._position.y);
                }

                //if(null != _appintment)
                //    _appintment._position = new Position2Float(role.transform.position.x, role.transform.position.y);

                if (null != _access)
                {
                    _access._position = new Position2Float(role.transform.position.x, role.transform.position.y);
                    //role.transform.position = new Vector3(_access._position.x, _access._position.y);
                }
            }
        }

        if (myCamera != null)
        {
            myCamera.targetTexture = renderTexture;
        }
    }

    protected override void OnGUI()
    {
        base.OnGUI();

        GUI.Label(new Rect(20, 180, 480, 20), "到scene窗口拖动对象完成位置设施");

        if (renderTexture != null)
        {
            GUI.DrawTexture(new Rect(20, 200, 480, 270), renderTexture);//, ScaleMode.ScaleToFit, true);
        }

        border.Show(_Scene._rangeTop, _Scene._rangeBottom, _Scene._rangeLeft, _Scene._rangeRight);
    }

    void OnDisable()
    {
        if(null != scene)
            DestroyImmediate(scene);
        DestroyImmediate(role.gameObject);
        DestroyImmediate(border.gameObject);

        _detail = null;
        _access = null;
        _appintment = null;

        role = null;
        scene = null;
        border = null;
        renderTexture = null;
        myCamera.targetTexture = null;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif