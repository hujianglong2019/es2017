using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class ExportAsset : MonoBehaviour {

    /// <summary>  
    /// 将选中的预制分别打包  
    /// </summary>  
    [MenuItem("EMGame/Build AssetBundles")]
    static void CreateAssetBundle()
    {
        try
        {
            string targetPath = Application.dataPath + "/StreamingAssets/AssetBundle";

            if (Directory.Exists(targetPath))
            {
                Directory.Delete(targetPath, true);
            }
            Directory.CreateDirectory(targetPath);

            BuildPipeline.BuildAssetBundles(targetPath, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);

            DirectoryInfo dir = new DirectoryInfo(targetPath);
            foreach (var file in dir.GetFiles())
            {
                if (file.Extension == ".manifest" || file.Name == "StreamingAssets")
                {
                    file.Delete();
                }
            }

            //刷新编辑器（不写的话要手动刷新,否则打包的资源不能及时在Project视图内显示）  
            //AssetDatabase.Refresh();

            //把AB资源和Content脚本拷贝到Game工程
            string abPath = targetPath.Replace("BM_CreateContent/BMGameCreateContent", "BM_GameV1/BMGame");
            string contentPath = abPath.Replace("StreamingAssets/AssetBundle", "Scripts/Content");

            if (!Directory.Exists(abPath))
            {
                Debug.LogError("Can't find assetbundle path of game project !");
            }
            else
            {
                dir = new DirectoryInfo(targetPath.Replace("/AssetBundle", ""));
                foreach (var file in GetAllFiles(dir))
                {
                    if (!file.Name.EndsWith(".meta"))
                    {
                        string path = file.FullName.Replace("BM_CreateContent\\BMGameCreateContent", "BM_GameV1\\BMGame");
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

            if (!Directory.Exists(contentPath))
            {
                Debug.LogError("Can't find script content path of game project !");
            }
            else
            {
                dir = new DirectoryInfo(targetPath.Replace("StreamingAssets/AssetBundle", "Scripts/Content"));
                foreach (var file in GetAllFiles(dir))
                {
                    if (!file.Name.EndsWith(".meta"))
                    {
                        string path = file.FullName.Replace("BM_CreateContent\\BMGameCreateContent", "BM_GameV1\\BMGame");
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
}
