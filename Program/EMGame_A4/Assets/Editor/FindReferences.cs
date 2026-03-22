using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;
using UnityEditor;

public class FindReferences
{

    [MenuItem("Assets/FindReferences")]
    public static void FindReference()
    {
        Object[] selections = Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets);

        if (null == selections || selections.Length < 1) return;

        int count = 0;

        for (int i = 0; i < selections.Length; i++)
        {
            object[] objs = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(selections[i]));
            if (null != objs)
            {
                for (int j = 0; j < objs.Length; j++)
                {
                    if (objs[j] is GameObject)
                    {
                        GameObject g = objs[j] as GameObject;
                        UIHintCustom hint = g.GetComponent<UIHintCustom>();
                        //if (null != g.GetComponent<UIHintCustom>())
                        if(null != hint && !string.IsNullOrEmpty(hint._content) && !hint._content.StartsWith("STRINGS."))
                        {
                            Debug.Log(hint._content);

                            string result = g.name;
                            Transform t = g.transform;
                            while(null != t.parent)
                            {
                                result += " from " + t.parent.name;
                                t = t.parent;
                            }
                            count++;
                            Debug.Log(result);
                        }
                    }
                }
            }
        }

        AssetDatabase.SaveAssets();
        System.GC.Collect();
        Debug.Log("Done! Find " + count + " Object.");
    }

    [MenuItem("Assets/FixReferences")]
    public static void FixReference()
    {
        string[] ids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/Resources/UIPrefabs" });
        for (int i = 0; i < ids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(ids[i]);

            GameObject origin = AssetDatabase.LoadAssetAtPath(path, typeof(GameObject)) as GameObject;
            ScrollRect[] scrollrects = origin.GetComponentsInChildren<ScrollRect>(true);
            if (scrollrects.Length > 0)
            {
                GameObject replace = PrefabUtility.InstantiatePrefab(origin) as GameObject;
                bool bReplaced = false;
                foreach (var scroll in replace.GetComponentsInChildren<ScrollRect>(true))
                {
                    if(scroll.movementType == ScrollRect.MovementType.Clamped)
                    {
                        scroll.movementType = ScrollRect.MovementType.Elastic;
                        scroll.elasticity = 0;
                        bReplaced = true;
                    }
                }

                if(bReplaced)
                {
                    PrefabUtility.ReplacePrefab(replace, origin, ReplacePrefabOptions.Default);
                    MonoBehaviour.DestroyImmediate(replace);
                    Debug.Log(path);
                }
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Done");
    }
}
