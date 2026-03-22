//using System;
//using UnityEngine;

//#if UNITY_EDITOR
//using Sirenix.OdinInspector.Editor;
//using UnityEditor;
//using Sirenix.Utilities.Editor;
//using Sirenix.Utilities;
//using NodeCanvas.Editor;

//[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
//public class CfgChampionDistributionAttribute : Attribute
//{
//    public CfgChampionDistributionAttribute()
//    {
//    }
//}

//[OdinDrawer]
//public class CfgChampionDistributionAttributeDrawer : OdinAttributeDrawer<CfgChampionDistributionAttribute, CfgChampionDistribution>
//{
//    protected override void DrawPropertyLayout(IPropertyValueEntry<CfgChampionDistribution> entry, CfgChampionDistributionAttribute attribute, GUIContent label)
//    {

//        SirenixEditorGUI.BeginIndentedHorizontal();
//        {
//            var hideLabel = label == null;
//            if (hideLabel == false)
//            {
//                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 19).ExpandWidth(false));
//            }
//            else
//            {
//                GUILayout.Space(5);
//            }
//            SirenixEditorGUI.BeginIndentedHorizontal();

//            GUILayout.Label(entry.SmartValue._summary);

//            SirenixEditorGUI.EndIndentedHorizontal();

//            GUILayout.Space(4);

//            if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
//            {
//                CfgChampionDistributionWindow itemWindow = CfgChampionDistributionWindow.OpenInEditor();
//                itemWindow.myCamera = Camera.main;

//                itemWindow.renderTexture = new RenderTexture(480, 270, 1);  //获取renderTexture

//                if (entry.SmartValue == null)
//                    entry.SmartValue = new CfgChampionDistribution();
//                itemWindow.Distribution = entry.SmartValue;
//            }
//        }
//        SirenixEditorGUI.EndIndentedHorizontal();
//    }
//}

//public class CfgChampionDistributionWindow : OdinEditorWindow
//{
//    public static CfgChampionDistributionWindow OpenInEditor()
//    {
//        CfgChampionDistributionWindow window = OdinEditorWindow.GetWindow<CfgChampionDistributionWindow>();
//        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(700, 700);

//        //window.myCamera = Camera.main;

//        //if (null == window.sprite)
//        //{
//        //    window.sprite = (new GameObject("Sprite")).AddComponent<SpriteRenderer>();
//        //}

//        //window.renderTexture = new RenderTexture((int)window.position.width, (int)window.position.height, 1);  //获取renderTexture

//        return window;
//    }

//    [SerializeField]
//    private CfgChampionDistribution _distribution;

//    public CfgChampionDistribution Distribution
//    {
//        set { this._distribution = value; }
//        get { return this._distribution; }
//    }

//    [HideInInspector]
//    public Camera myCamera;  //获取摄像机
//    [HideInInspector]
//    public RenderTexture renderTexture;
//    [HideInInspector]
//    public HelperMap map;

//    void Update()
//    {
//        if(null == map)
//        {
//            map = Instantiate(Resources.Load<HelperMap>("Map"));
//            Utility.SetParent(map.transform, null);
//            map.Init(_distribution);
//        }

//        if (null != map)
//            map.UpdateDistribution();

//        if (myCamera != null)
//        {
//            myCamera.targetTexture = renderTexture;
//        }
//    }

//    protected override void OnGUI()
//    {
//        base.OnGUI();

//        //GUI.Label(new Rect(20, 380, 480, 20), "显示不全的部分到scene窗口查看");

//        if (renderTexture != null)
//        {
//            GUI.DrawTexture(new Rect(250, 400, 480, 270), renderTexture);//, ScaleMode.ScaleToFit, true);
//        }

//    }

//    void OnDisable()
//    {
//        if (null != map)
//            DestroyImmediate(map.gameObject);

//        map = null;
//        renderTexture = null;
//        myCamera.targetTexture = null;
//    }

//    protected override void OnDestroy()
//    {
//        base.OnDestroy();
//    }
//}

//#endif