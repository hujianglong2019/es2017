using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEditor;
using UnityEngine;
using System.Threading;
using System.Text;
using System.Text.RegularExpressions;

public class ReferenceFinderData
{
    //缓存路径
    private const string CACHE_PATH = "Library/ReferenceFinderCache";
    //资源引用信息字典
    public Dictionary<string, AssetDescription> assetDict = new Dictionary<string, AssetDescription>();
    public const int MinThreadCount = 8;
    public int ThreadCount = Math.Max(MinThreadCount, Environment.ProcessorCount);
    public List<Thread> threadList = new List<Thread>();
    public int totalCount = 0;
    public int curReadAssetCount = 0;
    public string[] allAssets;
    public string basePath;

    public List<Dictionary<string, AssetDescription>> threadAssetDict = new List<Dictionary<string, AssetDescription>>();

    //收集资源引用信息并更新缓存
    public void CollectDependenciesInfo()
    {
        try
        {
			basePath = Application.dataPath.Replace("/Assets", "");

			ReadFromCache();
            allAssets = AssetDatabase.GetAllAssetPaths();
            totalCount = allAssets.Length;

            threadList.Clear();
            curReadAssetCount = 0;

            foreach (var i in threadAssetDict)
            {
                i.Clear();
            }
            threadAssetDict.Clear();

            for (int i = 0; i < ThreadCount; i++)
            {
                threadAssetDict.Add(new Dictionary<string, AssetDescription>());
            }

            //原来的单线程写法，测试用
            /*
            for (int i = 0; i < allAssets.Length; i++)
            {
                //每遍历100个Asset，更新一下进度条，同时对进度条的取消操作进行处理
                if ((i % 100 == 0) && EditorUtility.DisplayCancelableProgressBar("更新中", string.Format("处理 {0}", i), (float)i / totalCount))
                {
                    EditorUtility.ClearProgressBar();
                    return;
                }
                if (File.Exists(allAssets[i]))
                    ImportAsset(allAssets[i]);
                if (i % 2000 == 0)
                    GC.Collect();
            }  */


            
            bool allThreadFinish = false;
            for (int i = 0; i < ThreadCount; i++)
            {
                ThreadStart method = () => ReadAssetInfo();
                Thread readThread = new Thread(method);
                threadList.Add(readThread);
                readThread.Start();

            }

            while (!allThreadFinish)
            {
                if ((curReadAssetCount % 500 == 0) && EditorUtility.DisplayCancelableProgressBar("更新中", string.Format("处理 {0}", curReadAssetCount), (float)curReadAssetCount / totalCount))
                {
                    EditorUtility.ClearProgressBar();
                    foreach (var i in threadList)
                    {
                        i.Abort();
                    }
                    return;
                }

                allThreadFinish = true;

                foreach (var i in threadList)
                {
                    if (i.IsAlive)
                    {
                        allThreadFinish = false;
                        break;
                    }
                }
            }

            foreach (var dict in threadAssetDict)
            {
                foreach (var j in dict)
                {
                    assetDict[j.Key] = j.Value;
                }

            }

            //将信息写入缓存
            EditorUtility.DisplayCancelableProgressBar("更新中", "写入缓存", 1f);
            WriteToChache();
            //生成引用数据
            EditorUtility.DisplayCancelableProgressBar("更新中", "生成引用数据", 1f);
            UpdateReferenceInfo();
            EditorUtility.ClearProgressBar();
        }
        catch(Exception e)
        {
            Debug.LogError(e);
            EditorUtility.ClearProgressBar();
        }
    }

    public void ReadAssetInfo()
    {
        int index = Thread.CurrentThread.ManagedThreadId % ThreadCount;
        int intervalLength = totalCount / ThreadCount;
        int start = intervalLength * index;
        int end = start + intervalLength;
        if (totalCount - end < intervalLength)
        {
            end = totalCount;
        }
        int readAssetCount = 0;

        for (int i = start; i < end; i++)
        {
            if (readAssetCount % 100 == 0)
            {
                curReadAssetCount += readAssetCount;
                readAssetCount = 0;
            }
            GetAsset(basePath, allAssets[i]);
            readAssetCount++;
        }
    }


    public HashSet<string> fileExtension = new HashSet<string>()
    {
        ".prefab",
        ".unity",
        ".mat",
		".asset",
        ".anim",
        ".controller",
        ".overridecontroller",
    };
    

    public Regex guidRegex = new Regex("guid: ([a-z0-9]{32})");
    public void GetAsset(string dataPath, string assetPath)
    {
        string fileName = string.Format("{0}/{1}",dataPath,assetPath);
        string metaFile = string.Format("{0}/{1}.meta",dataPath,assetPath);
        bool parseMeta = !fileExtension.Contains(Path.GetExtension(assetPath).ToLower());

        if (File.Exists(fileName) && File.Exists(metaFile))
        {
            string parseFile = parseMeta ? metaFile : fileName;
            string metaFileText = File.ReadAllText(parseFile, Encoding.UTF8);
            string lastModifyTime = File.GetLastWriteTime(fileName).ToString() + File.GetLastWriteTime(metaFile).ToString();

            string selfGuid = "";

            string curGuid = "";
            List<string> depend = new List<string>();

            MatchCollection guids = guidRegex.Matches(metaFileText);

            if (!parseMeta)
            {
                string[] metaText = File.ReadAllLines(metaFile);
                selfGuid = guidRegex.Matches(metaText[1])[0].Groups[1].Value;
            }
            else
            {
                selfGuid = guids[0].Groups[1].Value;
            }

            int curListIndex = Thread.CurrentThread.ManagedThreadId % ThreadCount;
            var curDict = threadAssetDict[curListIndex];

            if (!curDict.ContainsKey(selfGuid) || curDict[selfGuid].assetDependencyHashString != lastModifyTime)
            {
                foreach (Match i in guids)
                {
                    curGuid = i.Groups[1].Value;
                    if (curGuid == selfGuid)
                    {
                        continue;
                    }
                    depend.Add(curGuid);
                }
                
                AssetDescription ad = new AssetDescription();
                ad.name = Path.GetFileNameWithoutExtension(assetPath);
                ad.path = assetPath;
                ad.assetDependencyHashString = lastModifyTime;
                ad.dependencies = depend;

                if (curDict.ContainsKey(selfGuid))
                    curDict[selfGuid] = ad;
                else
                    curDict.Add(selfGuid, ad);
            }
        }
    }

    //通过依赖信息更新引用信息
    private void UpdateReferenceInfo()
    {
        foreach(var asset in assetDict)
        {
            foreach(var assetGuid in asset.Value.dependencies)
            {
                if (assetDict.ContainsKey(assetGuid))
                {
                    assetDict[assetGuid].references.Add(asset.Key);
                }
                
            }
        }
    }

    //生成并加入引用信息
    private void ImportAsset(string path)
    {
        //通过path获取guid进行储存      
        string guid = AssetDatabase.AssetPathToGUID(path);
        
        //获取该资源的最后修改时间，用于之后的修改判断
        string assetDependencyHash = AssetDatabase.GetAssetDependencyHash(path).ToString();
        //如果assetDict没包含该guid或包含了修改时间不一样则需要更新
        if (!assetDict.ContainsKey(guid) || assetDict[guid].assetDependencyHashString != assetDependencyHash)
        {
            //将每个资源的直接依赖资源转化为guid进行储存
            var guids = AssetDatabase.GetDependencies(path, false).
                Select(p => AssetDatabase.AssetPathToGUID(p)).
                ToList();

            //生成asset依赖信息，被引用需要在所有的asset依赖信息生成完后才能生成
            AssetDescription ad = new AssetDescription();
            ad.name = Path.GetFileNameWithoutExtension(path);
            ad.path = path;
            ad.assetDependencyHashString = assetDependencyHash;
            ad.dependencies = guids;

            if (assetDict.ContainsKey(guid))
                assetDict[guid] = ad;
            else
                assetDict.Add(guid, ad);
        }
    }

    //读取缓存信息
    public bool ReadFromCache()
    {
        assetDict.Clear();
        if (File.Exists(CACHE_PATH))
        {
            var serializedGuid = new List<string>();
            var serializedDependencyHash = new List<string>();
            var serializedDenpendencies = new List<int[]>();
            //反序列化数据
            using (FileStream fs = File.OpenRead(CACHE_PATH))
            {
                BinaryFormatter bf = new BinaryFormatter();
                if (EditorUtility.DisplayCancelableProgressBar("Import Cache", "Reading Cache", 0))
                {
                    EditorUtility.ClearProgressBar();
                    return false;
                }
                
                serializedGuid = (List<string>)bf.Deserialize(fs);
                serializedDependencyHash = (List<string>)bf.Deserialize(fs);
                serializedDenpendencies = (List<int[]>)bf.Deserialize(fs);
                EditorUtility.ClearProgressBar();
            }

            for (int i = 0; i < serializedGuid.Count; ++i)
            {
                string path = AssetDatabase.GUIDToAssetPath(serializedGuid[i]);
                if (!string.IsNullOrEmpty(path))
                {
                    var ad = new AssetDescription();
                    ad.name = Path.GetFileNameWithoutExtension(path);
                    ad.path = path;
                    ad.assetDependencyHashString = serializedDependencyHash[i];
                    assetDict.Add(serializedGuid[i], ad);
                }
            }

            for(int i = 0; i < serializedGuid.Count; ++i)
            {
                string guid = serializedGuid[i];
                if (assetDict.ContainsKey(guid))
                {
                    var guids = serializedDenpendencies[i].
                        Select(index => serializedGuid[index]).
                        Where(g => assetDict.ContainsKey(g)).
                        ToList();
                    assetDict[guid].dependencies = guids;
                }
            }
            UpdateReferenceInfo();
            return true;
        }
        return false;
    }

    //写入缓存
    private void WriteToChache()
    {
        if (File.Exists(CACHE_PATH))
            File.Delete(CACHE_PATH);
        var serializedGuid = new List<string>();
        var serializedDependencyHash = new List<string>();
        var serializedDenpendencies = new List<int[]>();
        //辅助映射字典
        var guidIndex = new Dictionary<string, int>();
        //序列化
        using (FileStream fs = File.OpenWrite(CACHE_PATH))
        {
            foreach (var pair in assetDict)
            {
                guidIndex.Add(pair.Key, guidIndex.Count);
                serializedGuid.Add(pair.Key);
                serializedDependencyHash.Add(pair.Value.assetDependencyHashString);
                
            }
            
            foreach(var guid in serializedGuid)
            {
                List<int> res = new List<int>();
                foreach(var i in assetDict[guid].dependencies)
                {
                    if (guidIndex.ContainsKey(i))
                    {
                        res.Add(guidIndex[i]);
                    }
                }
                int[] indexes = res.ToArray();
                serializedDenpendencies.Add(indexes);               
            }

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, serializedGuid);
            bf.Serialize(fs, serializedDependencyHash);
            bf.Serialize(fs, serializedDenpendencies);
        }
    }
    
    //更新引用信息状态
    public void UpdateAssetState(string guid)
    {
        AssetDescription ad;
        if (assetDict.TryGetValue(guid,out ad) && ad.state != AssetState.NODATA)
        {            
            if (File.Exists(ad.path) && File.Exists(string.Format("{0}.meta",ad.path)))
            {
                string lastWriteTime = File.GetLastWriteTime(ad.path).ToString() + File.GetLastWriteTime(string.Format("{0}.meta",ad.path)).ToString();
                //修改时间与记录的不同为修改过的资源
                if (ad.assetDependencyHashString != lastWriteTime)
                {
                    ad.state = AssetState.CHANGED;

                }
                else
                {
                    //默认为普通资源
                    ad.state = AssetState.NORMAL;
                }
            }
            //不存在为丢失
            else
            {
                ad.state = AssetState.MISSING;
            }
        }
        
        //字典中没有该数据
        else if(!assetDict.TryGetValue(guid, out ad))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            ad = new AssetDescription();
            ad.name = Path.GetFileNameWithoutExtension(path);
            ad.path = path;
            ad.state = AssetState.NODATA;
            assetDict.Add(guid, ad);
        }
    }

    //根据引用信息状态获取状态描述
    public static string GetInfoByState(AssetState state)
    {
        if(state == AssetState.CHANGED)
        {
            return "<color=red>与缓存不符</color>";
        }
        else if (state == AssetState.MISSING)
        {
            return "<color=red>丢失</color>";
        }
        else if(state == AssetState.NODATA)
        {
            return "<color=yellow>没缓存</color>";
        }
        return "<color=green>缓存正常</color>";
    }

    public class AssetDescription
    {
        public string name = "";
        public string path = "";
        public string assetDependencyHashString;        
        public List<string> dependencies = new List<string>();
        public List<string> references = new List<string>();
        public AssetState state = AssetState.NORMAL;
    }

    public enum AssetState
    {
        NORMAL,
        CHANGED,
        MISSING,
        NODATA,        
    }


    
}
