using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ModFileInfo
{
    /// <summary>
    /// 文件
    /// </summary>
    protected FileInfo _fileInfo;
    public FileInfo FileInfo
    {
        set
        {
            _fileInfo = value;
        }
        get
        {
            return this._fileInfo;
        }
    }

    /// <summary>
    /// 缓存
    /// </summary>
    protected Dictionary<string, object> _cachedAssets = new Dictionary<string, object>();
    public Dictionary<string, object> cachedAssets
    {
        get
        {
            return _cachedAssets;
        }
    }


    /// <summary>
    ///  载入资源
    /// </summary>
    public virtual void LoadAssets()
    {
        this._cachedAssets.Clear();
        AssetBundle assetBundle = AssetBundle.LoadFromFile(this.FileInfo.FullName);

        if (assetBundle != null)
        {
            UnityEngine.Object[] array = assetBundle.LoadAllAssets();
            for (int i = 0; i < array.Length; i++)
            {
                if (!this._cachedAssets.ContainsKey(array[i].name))
                    this._cachedAssets.Add(array[i].name, array[i]);
            }
            assetBundle.Unload(false);
        }
    }


    /// <summary>
    /// 卸载资源
    /// </summary>
    public void UnloadAssets()
    {
        this._cachedAssets.Clear();
    }


    public T GetAsset<T>(string inAssetName) where T : UnityEngine.Object
    {
        if (this._cachedAssets.ContainsKey(inAssetName))
        {
            return (T)((object)this._cachedAssets[inAssetName]);
        }
        return (T)((object)null);
    }

    public bool ContainsAsset(string inAssetName)
    {
        return this._cachedAssets.ContainsKey(inAssetName);
    }

    public virtual string GetModFileTag()
    {
        return null;
    }

    public bool HasCachedAssets()
    {
        return this._cachedAssets.Count > 0;
    }
}
 
