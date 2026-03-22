using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ResourceBinaryData : ResourceAssetBase
{

	public override void Init()
	{
		base.Init();
	}

    public override bool Load()
    {
        return true;
    }

    public override bool Unload(bool forceUnload = false)
    {
 
        return true;
    }


    public override bool CacheAssetObjects()
    {
 

        return true;
    }

    public override bool UnCacheAssetObjects()
    {
        

        return true;
    }

    public static string GetFileName(string _path)
    {
        if (string.IsNullOrEmpty(_path))
            return string.Empty;

        int lastSplitIndex = _path.LastIndexOf('/');
        if (lastSplitIndex < 0)
            return _path;
        if (lastSplitIndex >= _path.Length - 1)
            return GetFileName(_path.Substring(0, _path.Length - 1));
        return _path.Substring(lastSplitIndex + 1);

    }

    public string GetResourcePath()
    {
		StringBuilder sb = new StringBuilder("file://");

		if (this.LocalStreamingAsset)
		{
			if (Application.platform == RuntimePlatform.Android)
				sb = new StringBuilder();
            sb.Append(this.StreamingAssetsPath);
		}
		else
            sb.Append(this.PersistentDataPath);


#if UNITY_EDITOR
		UnityEngine.Debug.Log("www load url: " + sb.ToString());
#endif

		return sb.ToString();
    }

}
