using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ResourceAssetBundle : ResourceAssetBase
{
	public AssetBundle Content
	{
		get
		{
			return base.LoadedObject as AssetBundle;
		}
		set
		{
			base.LoadedObject = value;
		}
	}



    public Dictionary<string, UnityEngine.Object> _assetObjects = new Dictionary<string, UnityEngine.Object>(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, UnityEngine.Object> _assetObjects_text = new Dictionary<string, UnityEngine.Object>(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, UnityEngine.Object> _assetObjects_sprite = new Dictionary<string, UnityEngine.Object>(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, UnityEngine.Object> _assetObjects_texture = new Dictionary<string, UnityEngine.Object>(StringComparer.OrdinalIgnoreCase);


    public static Dictionary<string, Type> sMapFileExt2Type = new Dictionary<string, Type>()
	{
		{ "txt", typeof(TextAsset) },		// lua 文件后缀
		{ "bytes", typeof(TextAsset) },		// lua 编译之后文件后缀
		{ "fnt", typeof(TextAsset) },		// 字体文件
		{ "xml", typeof(TextAsset) },		// 可能的配置文件
		{ "json", typeof(TextAsset) },		// 可能用到的配置文件
		{ "png", typeof(Sprite) },		// 图片(图片默认是 Texture2D)
		{ "jpg", typeof(Sprite) },		// 图片
		{ "wav", typeof(AudioClip) },		// 音效
		{ "ogg", typeof(AudioClip) },		// 音效
		{ "mp3", typeof(AudioClip) },		// 音效
	};

    public static HashSet<string> sNeedLoadWithSubAssetsFileExt = new HashSet<string>()
	{
		"png",
		"jpg",
	};


	public override void Init()
	{
		base.Init();
        _assetLoaded = false;
	}

    public override bool Load()
    {
        try
        {
            FileStream fileStream = new FileStream(this.StreamingAssetsPath, FileMode.Open, FileAccess.Read);
            byte[] readData = new byte[fileStream.Length];
            fileStream.Read(readData, 0, (int)fileStream.Length);
            fileStream.Close();
            this.Content = AssetBundle.LoadFromMemory(readData);

        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return false;
        }

        if (this.Content == null)
        {
            return false;
        }

        //this.OnLoaded();
        return true;
    }

    public override bool Unload(bool forceUnload = false)
    {
        if (this.Content != null)
        {
            this.Content.Unload(forceUnload);
            UnityEngine.Object.Destroy(this.Content);
            this.Content = null;
            Resources.UnloadUnusedAssets();
        }
        return true;
    }


    public override bool CacheAssetObjects()
    {
        if (!Content)
            return false;

        string[] assetNames = Content.GetAllAssetNames();

        for (int i = 0; i<assetNames.Length;i++)
        {
            string name = GetFileName(assetNames[i]);
            if (string.IsNullOrEmpty(name))
                continue;

            CacheAssetsAccordingFileExt(Content, name);

        }

        _assetLoaded = true;
        return true;
    }

    public override bool UnCacheAssetObjects()
    {
        if (!Content)
            return false;

        foreach(KeyValuePair<string,UnityEngine.Object> asset in _assetObjects)
        {
            Resources.UnloadAsset(asset.Value);
            _assetObjects[asset.Key] = null;
        }

        foreach (KeyValuePair<string, UnityEngine.Object> asset in _assetObjects_text)
        {
            Resources.UnloadAsset(asset.Value);
            _assetObjects[asset.Key] = null;
        }

        foreach (KeyValuePair<string, UnityEngine.Object> asset in _assetObjects_sprite)
        {
            Resources.UnloadAsset(asset.Value);
            _assetObjects[asset.Key] = null;
        }

        foreach (KeyValuePair<string, UnityEngine.Object> asset in _assetObjects_texture)
        {
            Resources.UnloadAsset(asset.Value);
            _assetObjects[asset.Key] = null;
        }
        _assetLoaded = false;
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

    private void CacheAssetsAccordingFileExt(AssetBundle _ab, string _assetName)
    {
        int fileExtIndex = _assetName.LastIndexOf('.');
        string fileExt = _assetName.Substring(fileExtIndex + 1);
        if (sMapFileExt2Type.ContainsKey(fileExt))
        {
            //sprite texture
            if (sNeedLoadWithSubAssetsFileExt.Contains(fileExt))
            {
                if (_assetObjects_sprite.ContainsKey(_assetName) && _assetObjects_sprite[_assetName] != null)
                    return;

                if (_assetObjects_texture.ContainsKey(_assetName) && _assetObjects_texture[_assetName] != null)
                    return;

                //sprite
                UnityEngine.Object[] objs = _ab.LoadAssetWithSubAssets(_assetName, typeof(Sprite));
                for (int i = 0; i < objs.Length; i++)
                {
                    _assetObjects_sprite[objs[i].name] = objs[i];
                }

                if (objs.Length>0)
                     _assetObjects_sprite[_assetName] = _ab.LoadAsset(_assetName, typeof(Texture2D));

                //texture 
                if (objs == null || objs.Length <= 0)
                    _assetObjects_texture[_assetName] = _ab.LoadAsset(_assetName,typeof(Texture2D));
            }

            //text
            if (sMapFileExt2Type[fileExt] == typeof(TextAsset) && (!_assetObjects.ContainsKey(_assetName)  || null == _assetObjects_text[_assetName]))
                _assetObjects_text[_assetName] = _ab.LoadAsset(_assetName, typeof(TextAsset));

        }

        if (!_assetObjects.ContainsKey(_assetName) || null == _assetObjects[_assetName])
        {
            _assetObjects[_assetName] = _ab.LoadAsset(_assetName);
        }
    }
}
