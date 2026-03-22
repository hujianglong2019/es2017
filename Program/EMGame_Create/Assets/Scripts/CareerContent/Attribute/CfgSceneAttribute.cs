using System;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using NodeCanvas.Editor;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class CfgSceneAttribute : Attribute
{
    public CfgSceneAttribute()
    {
    }
}

[OdinDrawer]
public class CfgSceneAttributeDrawer : OdinAttributeDrawer<CfgSceneAttribute, CfgCareerScene>
{
    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgCareerScene> entry, CfgSceneAttribute attribute, GUIContent label)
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

            if (string.IsNullOrEmpty(entry.SmartValue._name))
            {
                GUILayout.Label("<color=red>NULL</color>");
            }
            else
            {
                GUILayout.Label(LocalizationWindow.GetString(entry.SmartValue._name));
            }

            SirenixEditorGUI.EndIndentedHorizontal();

            GUILayout.Space(4);

            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
            {
                CfgSceneWindow itemWindow = CfgSceneWindow.OpenInEditor();
                //itemWindow.myCamera = Camera.main;

                //itemWindow.renderTexture = new RenderTexture(480, 270, 1);  //获取renderTexture

                if (entry.SmartValue == null)
                    entry.SmartValue = new CfgCareerScene();
                itemWindow.Scene = entry.SmartValue;
                entry.Values.ForceMarkDirty();

                //if (null == itemWindow.border)
                //{
                //    itemWindow.border = HelperBorder.Instantiate(Resources.Load<HelperBorder>("Border"));
                //}
            }
        }
        SirenixEditorGUI.EndIndentedHorizontal();
    }
}

public class CfgSceneWindow : OdinEditorWindow
{
    public static CfgSceneWindow OpenInEditor()
    {
        CfgSceneWindow window = OdinEditorWindow.GetWindow<CfgSceneWindow>();
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);

        //window.myCamera = Camera.main;

        //if (null == window.sprite)
        //{
        //    window.sprite = (new GameObject("Sprite")).AddComponent<SpriteRenderer>();
        //}

        //window.renderTexture = new RenderTexture((int)window.position.width, (int)window.position.height, 1);  //获取renderTexture

        return window;
    }

    [SerializeField]
    private CfgCareerScene _Scene;

    public CfgCareerScene Scene
    {
        set { this._Scene = value; }
        get { return this._Scene; }
    }

    //[HideInInspector]
    //public Camera myCamera;  //获取摄像机
    //[HideInInspector]
    //public RenderTexture renderTexture;
    //[HideInInspector]
    //public GameObject scene;
    //[HideInInspector]
    //public HelperBorder border;

    //void Update()
    //{
    //    if(null == scene)
    //    {
    //        if (null != Scene._prefabs[0])
    //        {
    //            scene = GameObject.Instantiate(Scene._prefabs[0]);
    //            Utility.SetParent(scene.transform, null);
    //        }
    //    }

    //    if (myCamera != null)
    //    {
    //        myCamera.targetTexture = renderTexture;
    //    }
    //}

    //protected override void OnGUI()
    //{
    //    base.OnGUI();

    //    GUI.Label(new Rect(20, 380, 480, 20), "显示不全的部分到scene窗口查看");

    //    if (renderTexture != null)
    //    {
    //        GUI.DrawTexture(new Rect(20, 400, 480, 270), renderTexture);//, ScaleMode.ScaleToFit, true);
    //    }

    //    border.Show(Scene._rangeTop, Scene._rangeBottom, Scene._rangeLeft, Scene._rangeRight);

    //}

    //void OnDisable()
    //{
    //    if (null != scene)
    //        DestroyImmediate(scene);
    //    DestroyImmediate(border.gameObject);

    //    scene = null;
    //    border = null;
    //    renderTexture = null;
    //    myCamera.targetTexture = null;
    //}

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

#endif