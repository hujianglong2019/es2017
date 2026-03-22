using UnityEngine;
using UnityEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.IO;
using System.Diagnostics;

using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;
using System.Threading;

[InitializeOnLoad]
public class FpsTacticsEditor : EditorWindow
{
    [MenuItem("FpsTacticsEditor/Open Editor")]
    public static void OpenFpsTacticsEditor()
    {
        if (EditorApplication.isCompiling)
        {
            EditorUtility.DisplayDialog("警告", "请等待编辑器完成编译在执行此功能", "确定");
            return;
        }

        EditorWindow.GetWindow<FpsTacticsEditor>(true, "FPS 战术编辑器", true);
    }

    void OnGUI()
    {

        Color color = GUI.backgroundColor;

        GUILayout.BeginHorizontal();
        GUI.backgroundColor = Color.yellow;

        GUI.backgroundColor = color;
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("包名: ");
        GUI.backgroundColor = color;
        GUILayout.EndHorizontal();
    }



}
