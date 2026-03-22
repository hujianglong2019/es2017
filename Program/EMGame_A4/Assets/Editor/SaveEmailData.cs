using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

public class SaveEmailData
{
	[MenuItem("Tools/SaveEmailData")]
    public static void BuildDialogData()
    {
        GameObject[] objs = Resources.LoadAll<GameObject>("UIPrefabs/Email/Content");
        if (null != objs)
        {
            GameObject root = new GameObject("Email_Content");
            for (int i = 0; i < objs.Length; i++)
            {
                GameObject ob = GameObject.Instantiate(objs[i]);
                ob.transform.SetParent(root.transform);
                ob.transform.localPosition = objs[i].transform.localPosition;
                ob.transform.localScale = objs[i].transform.localScale;
                ob.transform.localRotation = objs[i].transform.localRotation;
                ob.name = objs[i].name;
            }
            string savePath = "Assets/Resources/UIPrefabs/Email/Email_Content.prefab";
            PrefabUtility.CreatePrefab(savePath, root);
            GameObject.DestroyImmediate(root);
        }
        Debug.Log("SaveEmailData Succeed!");
 
    }
}
