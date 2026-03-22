using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;
using UnityEditor;

public class AddTextScript {

	[MenuItem("Assets/AddTextScript")]
    public static void AddTextScriptComponent()
    {
        Object[] selections = Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets);

        if (null == selections || selections.Length < 1) return;

        int count = 0;

        for(int i = 0; i < selections.Length; i ++)
        {
            object[] objs = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(selections[i]));
            if(null != objs)
            {
                for(int j = 0; j < objs.Length; j ++)
                {
                    if(objs[j] is GameObject)
                    {
                        GameObject g = objs[j] as GameObject;
                        Text[] text = g.GetComponentsInChildren<Text>();
                        for (int k = 0; k < text.Length; k++)
                        {
                            if(text[k].GetComponent<TextScript>() == null)
                            {
                                text[k].gameObject.AddComponent<TextScript>();
                                count++;
                            }
                        }
                    }
                }
            }
        }

        System.GC.Collect();
        Debug.Log("Done! Modified " + count + " Text Objeect.");
    }

}
