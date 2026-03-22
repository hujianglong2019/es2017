using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class ExportAsset
{
    public class node
    {
        public string text;
        public Vector2 position;
        public string type = "NodeCanvas.DialogueTrees.StatementNode";
        public int id;
        public int npc;
        public override string ToString()
        {
            string content = "{\n";
            content += "\"statement\": {\n";
            content += "\"_npc\":" + npc.ToString() + ",\n";
            content += "\"_text\": \"" + text + "\"\n";
            content += "},\n";
            content += "\"_position\": {\n";
            content += "\"x\": " + position.x.ToString() + ",\n";
            content += "\"y\": " + position.y.ToString() + "\n";
            content += "},\n";
            content += "\"$type\": \"NodeCanvas.DialogueTrees.StatementNode\"\n";
            content += "\"$id\": \"" + id.ToString() + "\",\n";
            content += "}";
            return content;
        }
    }

    public class connection
    {
        public int _sourceNode;
        public int _targetNode;
        public string type = "NodeCanvas.DialogueTrees.DTConnection";

        public override string ToString()
        {
            string content = "{\n";
            content += "\"_sourceNode\": {\n";
            content += "\"$ref\": \""+ _sourceNode.ToString()+ "\"";
            content += "},\n";
            content += "\"_targetNode\": {\n";
            content += "\"$ref\": \"" + _targetNode.ToString() + "\"";
            content += "},\n";
            content += "\"$type\": \"NodeCanvas.DialogueTrees.DTConnection\"\n";
            content += "}";
            return content;
        }
    }

    public class dialogTree
    {
        public List<node> nodes;
        public List<connection> connections;

        public void Add(int npc,string text)
        {
            node n = new node();
            n.id = nodes.Count;
            n.text = text;
            n.npc = npc;
            if (nodes.Count>0)
                n.position = new Vector2(500, nodes[nodes.Count-1].position.y+100);
            else n.position = new Vector2(500,500);
            nodes.Add(n);
        }

        void AddContent(node start,node end)
        {
            connection c = new connection();
            c._sourceNode = start.id;
            c._targetNode = end.id;
            connections.Add(c);
        }


        public override string ToString()
        {
            string content = "{\n";
            content += "\"version\": 2.7,\n";
            content += "\"type\": \"NodeCanvas.DialogueTrees.DialogueTree\",\n";

            content += "\"nodes\": [";
            for (int i = 0; i < nodes.Count; i++)
            {
                content += nodes[i].ToString();
                if (i < nodes.Count - 1)
                    content += ",\n";
                else content += "\n";

                if(i>0)
                {
                    AddContent(nodes[i-1], nodes[i]);
                }
            }
            content += "],\n";

            content += "\"connections\": [";
            for (int i = 0; i < connections.Count; i++)
            {
                content += connections[i].ToString();
                if (i < connections.Count - 1)
                    content += ",\n";
                else content += "\n";
            }
            content += "],\n";
            content += "\"localBlackboard\": {\n";
            content += "\"_name\": \"Local Blackboard\",\n";
            content += "\"_variables\": {\n";
            content += " }\n";
            content += " },\n";
            content += "\"derivedData\": {\n";
            content += "\"actorParameters\": [],\n";
            content += "\"$type\": \"NodeCanvas.DialogueTrees.DialogueTree+DerivedSerializationData\"\n";
            content += "}\n";
            content += "}\n";
            return content;
        }
    }

    [MenuItem("Game/DialogBuild")]
    static void DialogBuilds()
    {
        string tag = "SHOP_MALL.MOVIE_STORE_CONTENT";
        string story = "BASIC_EVENT_DIG01";
        string start1 = "STRINGS.CAREER.SCENES." + tag + "."+ story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag+ "_" + story);

        story = "RANDOM_EVENT_DIG01";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);

        story = "RANDOM_EVENT_DIG02";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);

        story = "RANDOM_EVENT_DIG03";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);

        story = "RANDOM_EVENT_DIG04";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);


        tag = "SHOP_MALL.GYM_STORE_CONTENT";
        story = "BASIC_EVENT_DIG01";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);

        story = "RANDOM_EVENT_DIG01";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);

        story = "RANDOM_EVENT_DIG02";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);

        story = "RANDOM_EVENT_DIG03";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);

        story = "RANDOM_EVENT_DIG04";
        start1 = "STRINGS.CAREER.SCENES." + tag + "." + story + ".DAY_STORY_WORD_1";
        DialogBuild(start1, tag + "_" + story);



        //story = "STORY_02";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_03";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_04";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_05";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_06";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_07";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_08";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_09";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

        //story = "STORY_10";
        //start1 = "STRINGS.CAREER.ROLES." + tag + ".COMMON_DIG." + story + ".DAY_STORY_WORD_1";
        //DialogBuild(start1, tag + "_" + story);

    }

    static void DialogBuild(string startkey,string fileName)
    {
        dialogTree  ds = new dialogTree();
        ds.nodes = new List<node>();
        ds.connections = new List<connection>();

        string start = startkey;
        for(int i=1;i<1000;i++)
        {
            string k = start + i.ToString("D3");
            string v =  LocalizationWindow.GetStringNull(k);
            if(v!="null")
            {
                int npcID = 0;
                ds.Add(npcID, k);
            }
        }

        string  content = ds.ToString();

        string path = Application.streamingAssetsPath + "/DialogBuild/" + fileName + ".DT";
        FileStream stream = File.Create(path);
        using (StreamWriter writer = new StreamWriter(stream))
        {
            writer.Write(content);
            writer.Close();
            writer.Dispose();
        }
    }


    [MenuItem("Mod/Build", priority = 3)]
    static void ExportAB()
    {
        string savepath = Application.streamingAssetsPath + "/CareerMod";
        if (!Directory.Exists(savepath))
        {
            Debug.LogError("Can't find target path" + savepath);
        }

        DirectoryInfo dirDelete = new DirectoryInfo(savepath);
        foreach (var file in GetAllFiles(dirDelete))
        {
            file.IsReadOnly = false;
            file.Delete();
        }

        ResetScenePosition();

        string path = Application.streamingAssetsPath + "/Languages/PO";
        DirectoryInfo dir = new DirectoryInfo(path);
        foreach (var file in GetAllFiles(dir))
        {
            if (file.Name.EndsWith(".pot"))
            {
                string targetPath = savepath +"/"+ file.Name;
                if (File.Exists(targetPath))
                {
                    new FileInfo(targetPath).IsReadOnly = false;
                }
                else
                {
                    FileStream fs = File.Create(targetPath);
                    fs.Close();
                }
                file.CopyTo(targetPath, true);
            }
        }
 
        BuildPipeline.BuildAssetBundles(savepath, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);

        EditorUtility.DisplayDialog("Success", "Build Complete.", "Ok");
    }

    [MenuItem("Game/Build To A3")]
    static void ExportABForTest()
    {
        string savepath = Application.streamingAssetsPath + "/AssetBundles/" + GetPlat(BuildTarget.StandaloneWindows);
        if (!Directory.Exists(savepath))
        {
            Debug.LogError("Can't find target path" + savepath);
        }

        DirectoryInfo dirDelete = new DirectoryInfo(savepath);
        foreach (var file in GetAllFiles(dirDelete))
        {
            file.IsReadOnly = false;
            file.Delete();
        }

        ResetScenePosition();
        //ExportLanguae();
        ExportScript();


        string pathPO = Application.streamingAssetsPath + "/Languages/PO";
        DirectoryInfo dirPO = new DirectoryInfo(pathPO);
        foreach (var file in GetAllFiles(dirPO))
        {
            if (file.Name.EndsWith(".pot"))
            {
                string targetPath = savepath + "/" + file.Name;
                if (File.Exists(targetPath))
                {
                    new FileInfo(targetPath).IsReadOnly = false;
                }
                else
                {
                    FileStream fs = File.Create(targetPath);
                    fs.Close();
                }
                file.CopyTo(targetPath, true);
            }
        }

        BuildPipeline.BuildAssetBundles(savepath, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);

        string localResourcePath =  savepath;
        string targetResourcePath = localResourcePath.Replace("EMGame_Create", "EMGame_A3");
        if (!Directory.Exists(targetResourcePath))
        {
            Debug.LogError("Can't find target resource path");
        }
        else
        {
            DirectoryInfo dir = new DirectoryInfo(localResourcePath);

            foreach (var d in GetAllDirs(dir))
            {
                string path = d.FullName.Replace("EMGame_Create", "EMGame_A3");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }

            foreach (var file in GetAllFiles(dir))
            {
                //if (!file.Name.EndsWith(".meta"))
                {
                    string path = file.FullName.Replace("EMGame_Create", "EMGame_A3");
                    if (File.Exists(path))
                    {
                        new FileInfo(path).IsReadOnly = false;
                    }
                    else
                    {
                        FileStream fs = File.Create(path);
                        fs.Close();
                    }
                    file.CopyTo(path, true);
                }
            }
        }

        EditorUtility.DisplayDialog("Success", "Export Complete.", "Ok");
    }

    static void ExportLanguae()
    {
        //导出本地化
        string localStringPath = Application.streamingAssetsPath + "/Languages/strings.lua";
        (new FileInfo(localStringPath)).IsReadOnly = false;
        string targetStringPath = localStringPath.Replace("EMGame_Create", "EMGame_A3");
        if (!File.Exists(targetStringPath))
        {
            Debug.LogError("Can't find target strings path");
        }
        else
        {
            (new FileInfo(targetStringPath)).IsReadOnly = false;
            string content = "";
            FileStream stream = File.Open(targetStringPath, FileMode.Open);
            using (StreamReader reader = new StreamReader(stream))
            {
                content = reader.ReadToEnd();
                reader.Close();
                reader.Dispose();
            }

            int start = content.IndexOf("    CAREER = {");
            int end = content.IndexOf("\n    }", start) + 7;
            string replace = content.Substring(start, end - start);
            if (!replace.EndsWith(","))
                replace = content.Substring(start, end - start - 1);
            content = content.Replace(replace, "");

            string local = "";
            stream = File.Open(localStringPath, FileMode.Open);
            using (StreamReader reader = new StreamReader(stream))
            {
                local = reader.ReadToEnd();
                reader.Close();
                reader.Dispose();
            }
            local = local.Substring(local.IndexOf("STRINGS") + 11);
            local = local.Substring(0, local.Length - 1);

            content = content.Insert(content.Length - 2, local);

            FileStream fileStream = File.Create(targetStringPath);
            using (StreamWriter writer = new StreamWriter(fileStream))
            {
                writer.Write(content);
                writer.Close();
                writer.Dispose();
            }

            stream.Dispose();
            fileStream.Dispose();
        }

    }

    static void ExportScript()
    {
        string sourcePath = Application.dataPath + "/Resources/Config";
        string contentPath = sourcePath.Replace("Resources/Config", "Scripts/CareerContent");
        if (!Directory.Exists(contentPath))
        {
            Debug.LogError("Can't find script content path of game project !");
        }
        else
        {
            //导出脚本
            DirectoryInfo dir = new DirectoryInfo(contentPath);

            foreach (var d in GetAllDirs(dir))
            {
                string path = d.FullName.Replace("EMGame_Create", "EMGame_A3");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }

            foreach (var file in GetAllFiles(dir))
            {
                //if (!file.Name.EndsWith(".meta"))
                {
                    string path = file.FullName.Replace("EMGame_Create", "EMGame_A3");
                    if (File.Exists(path))
                    {
                        new FileInfo(path).IsReadOnly = false;
                    }
                    else
                    {
                        FileStream fs = File.Create(path);
                        fs.Close();
                    }
                    file.CopyTo(path, true);
                }
            }
        }
    }

    [MenuItem("Game/Export To A3", priority = 1)]
    static void CreateAssetBundle()
    {
        try
        {
            string targetPath = Application.dataPath.Replace("EMGame_Create", "EMGame_A3");
            string sourcePath = Application.dataPath + "/Resources/Config";

            if (!Directory.Exists(targetPath))
            {
                Debug.LogError("Can't find assetbundle path of Game project ! " + targetPath);
                return;
            }
            else
            {
                ResetScenePosition();

                //导出配置
                DirectoryInfo dir = new DirectoryInfo(sourcePath);

                foreach (var d in GetAllDirs(dir))
                {
                    string path = d.FullName.Replace("EMGame_Create\\Assets\\Resources\\Config", "EMGame_A3\\Assets\\Resources\\Config");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                }

                foreach (var file in GetAllFiles(dir))
                {
                    //if (!file.Name.EndsWith(".meta"))
                    {
                        string path = file.FullName.Replace("EMGame_Create\\Assets\\Resources\\Config", "EMGame_A3\\Assets\\Resources\\Config");
                        if (File.Exists(path))
                        {
                            new FileInfo(path).IsReadOnly = false;
                        }
                        else
                        {
                            FileStream fs = File.Create(path);
                            fs.Close();
                        }
                        file.CopyTo(path, true);
                    }
                }
            }


            ExportScript();
            //ExportLanguae();

            //导出资源
            string localResourcePath = Application.dataPath + "/Resources/Career";
            string targetResourcePath = localResourcePath.Replace("EMGame_Create", "EMGame_A3");
            if (!Directory.Exists(targetResourcePath))
            {
                Debug.LogError("Can't find target resource path");
            }
            else
            {
                DirectoryInfo dir = new DirectoryInfo(localResourcePath);

                foreach (var d in GetAllDirs(dir))
                {
                    string path = d.FullName.Replace("EMGame_Create", "EMGame_A3");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                }

                foreach (var file in GetAllFiles(dir))
                {
                    //if (!file.Name.EndsWith(".meta"))
                    {
                        string path = file.FullName.Replace("EMGame_Create", "EMGame_A3");
                        if (File.Exists(path))
                        {
                            new FileInfo(path).IsReadOnly = false;
                        }
                        else
                        {
                            FileStream fs = File.Create(path);
                            fs.Close();
                        }
                        file.CopyTo(path, true);
                    }
                }
            }

            Debug.Log("Export Complete.");

            EditorUtility.DisplayDialog("Success", "Export Complete.", "Ok");

            //System.Diagnostics.Process.Start(targetPath);

            AssetDatabase.Refresh();
        }

        catch (System.Exception e)
        {
            EditorUtility.DisplayDialog("Fail", e.Message, "Cancel");
        }
    }

    static string GetPlat(BuildTarget tag)
    {
        switch (tag)
        {
            case BuildTarget.Android:
                return "Android";
            case BuildTarget.StandaloneWindows:
            case BuildTarget.StandaloneWindows64:
                return "Windows";
            case BuildTarget.iOS:
                return "IOS";
            default:
                return "Windows";
        }
    }

    [MenuItem("GameObject/Game/Add Scene Element", false, -1)]
    static void AddSceneElement()
    {
        GameObject go = new GameObject("SceneElement");
        go.AddComponent<SceneElement>();
        if(null != Selection.activeGameObject)
        {
            Utility.SetParent(go.transform, Selection.activeGameObject.transform);
        }
        else
        {
            Utility.SetParent(go.transform, null);
        }
    }

    [MenuItem("GameObject/Game/Add Spawn Object", false, -1)]
    static void AddSpawnObject()
    {
        GameObject go = new GameObject("SpawnObject");
        go.AddComponent<SceneObjectSpawn>();
        if (null != Selection.activeGameObject)
        {
            Utility.SetParent(go.transform, Selection.activeGameObject.transform);
        }
        else
        {
            Utility.SetParent(go.transform, null);
        }
    }

    [MenuItem("GameObject/Game/Set Scene Sites", false , -1)]
    static void SetSceneSites()
    {
        PrefabUtility.InstantiateAttachedAsset(Resources.Load<GameObject>("UIMap"));
    }

    [MenuItem("GameObject/Game/Save Scene Sites", false, -1)]
    static void SaveSceneSites()
    {
        GameObject go = Selection.activeGameObject;
        if (null != go && go.name.Contains("UIMap"))
        {
            PrefabUtility.ReplacePrefab(go, Resources.Load<GameObject>("UIMap"));
            ResetScenePosition();
        }
    }

    static void ResetScenePosition()
    {
        ModSceneManager manager = AssetDatabase.LoadAssetAtPath<ModSceneManager>("Assets/Resources/Config/ModSceneManager.asset");
        manager._scenePositions = new List<CfgCareerScenePosition>();

        foreach (var item in Resources.Load<GameObject>("UIMap").GetComponentsInChildren<UIMapSite>())
        {
            manager._scenePositions.Add(new CfgCareerScenePosition()
            {
                _sceneID = item._sceneID,
                _position = item.GetComponent<RectTransform>().anchoredPosition
            });
        }

        EditorUtility.SetDirty(manager);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    static List<FileInfo> GetAllFiles(DirectoryInfo dir)
    {
        List<FileInfo> result = new List<FileInfo>();
        result.AddRange(dir.GetFiles());
        foreach (var item in dir.GetDirectories())
        {
            result.AddRange(GetAllFiles(item));
        }
        return result;
    }

    static List<DirectoryInfo> GetAllDirs(DirectoryInfo dir)
    {
        List<DirectoryInfo> result = new List<DirectoryInfo>();
        result.AddRange(dir.GetDirectories());
        foreach (var item in dir.GetDirectories())
        {
            result.AddRange(GetAllDirs(item));
        }
        return result;
    }
}
