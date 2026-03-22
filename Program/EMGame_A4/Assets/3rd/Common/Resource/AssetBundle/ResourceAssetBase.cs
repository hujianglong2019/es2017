using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public abstract class ResourceAssetBase
{
    public eContentType ContentType
    {
        get;
        set;
    }

    public string FullName
    {
        get;
        set;
    }

    public string Name
    {
        get;
        set;
    }

    public bool Local
    {
        get;
        set;
    }

    public int Version
    {
        get;
        set;
    }


    public long DownloadSize
    {
        get;
        set;
    }

    public bool IsMandatory
    {
        get;
        set;
    }

    public string Md5Hash
    {
        get;
        set;
    }


    public object LoadedObject
    {
        get;
        set;
    }

    public  bool IsLoaded
    {
        get
        {
            return this.LoadedObject != null;
        }
    }

    public bool _assetLoaded = false;

    // check file exists and the size is match or not
    public  bool IsDownloaded
    {
        get
        {
            if (File.Exists(this.PersistentDataPath))
            {
                FileInfo fi = new FileInfo(this.PersistentDataPath);
                //检测下载的大小是否一致，后续应该要加入其它的判断条件，需要保证下载到本地的资源文件是正确的。
                if (fi.Length == this.DownloadSize)
                    return true;
            }

            return false;
        }
    }

	public bool LocalStreamingAsset
	{
		get
		{
			//.0000 和 无后缀 为 初始版本
            if (this.StreamingAssetsPath.LastIndexOf(".0000") >= 0 || this.StreamingAssetsPath.IndexOf(".") < 0)
                return true;
			return false;
		}
	}


    public string StreamingAssetsPath
	{
		get;
		protected set;
	}

    public string PersistentDataPath
	{
		get;
		protected set;
	}

	public string WWWUrl
	{
		get;
		protected set;
	}

	public string FileExt
	{
		get;
		set;
	}

    public WWW DownloadWWW
    {
        get;
        set;
    }

   
  
    #region Serialize Deserialize

    public static ResourceAssetBase Deserialize(BinaryReader reader, int manifestVersion)
	{
		try
		{
			int contentType = reader.ReadInt32();//1

            ResourceAssetBase rawAssetBase =  null;

            if (contentType == (int)eContentType.AssetBundles)
            {
                rawAssetBase = new ResourceAssetBundle();
            }
            else if (contentType == (int)eContentType.BinaryDatas)
            {
                rawAssetBase = new ResourceBinaryData();
            }
            else if (contentType == (int)eContentType.Images)
            {
                rawAssetBase = new ResourceImage();
            }
            else
            {
                rawAssetBase = new ResourceBinaryData();
            }

			rawAssetBase.FullName = reader.ReadString();//2
		    rawAssetBase.DownloadSize = reader.ReadInt64();//3
			rawAssetBase.ContentType = (eContentType)contentType;
		    rawAssetBase.IsMandatory = reader.ReadBoolean();//4
            rawAssetBase.Md5Hash = reader.ReadString();//5

			rawAssetBase.Init();
			return rawAssetBase;
		}
		catch (Exception)
		{

		}
		return null;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write((int)this.ContentType);//1
		writer.Write(this.FullName);//2
		writer.Write(this.DownloadSize);//3
		writer.Write(this.IsMandatory);//4
        writer.Write(this.Md5Hash ?? string.Empty);//5
	}


    #endregion

    #region Init 
    public virtual void Init()
	{
		this.CalculateName();
		this.CalculateWWWUrl();
        this.CalculatePersistentDataPath();
        this.CalculateStreamingAssetsPath();
	}
	protected virtual void CalculateName()
	{
		if (string.IsNullOrEmpty(this.FullName))
		{
			return;
		}
		this.FileExt = Path.GetExtension(this.FullName);
        //version local
        int version = -1;

		if (string.IsNullOrEmpty(this.FileExt))
		{
			this.Name = this.FullName;
		}
		else
		{
			this.Name = this.FullName.Replace(this.FileExt, string.Empty);
            if (!int.TryParse(FileExt.Substring(1), out version))
                version = 0;
		}

      
        this.Version = version;
        if (version > 0)
            this.Local = false;
        else
            this.Local = true;

	}
	protected virtual void CalculateWWWUrl()
	{

		StringBuilder stringBuilder = StringBuilderPool.GetPooled();
		stringBuilder.AppendFormat("{0}/{1}/{2}", new object[]
        {
            ResourceManager.DynamicContentWWWURL,
            this.ContentType.ToString (),
            this.FullName
        });

		stringBuilder = stringBuilder.Replace(Path.DirectorySeparatorChar, '/');
		this.WWWUrl = stringBuilder.ToString();
		StringBuilderPool.Discard(stringBuilder);

	}
    protected virtual void CalculatePersistentDataPath()
	{

		StringBuilder stringBuilder = new StringBuilder();

		stringBuilder.AppendFormat("{0}/{1}/{2}", new object[]
		{
			ResourceManager.DynamicContentLocalPath,
			this.ContentType.ToString (),
			this.FullName
		});

		stringBuilder = stringBuilder.Replace('/', Path.DirectorySeparatorChar);
		this.PersistentDataPath = stringBuilder.ToString();
		StringBuilderPool.Discard(stringBuilder);

	}
	protected virtual void CalculateStreamingAssetsPath()
	{
		StringBuilder stringBuilder = new StringBuilder();

		stringBuilder.AppendFormat("{0}/{1}/{2}", new object[]
			{
				ResourceManager.LocalStreamingAssetsPath,
				this.ContentType.ToString (),
				this.FullName
			});

		//stringBuilder = stringBuilder.Replace ('/', Path.DirectorySeparatorChar);
		stringBuilder = stringBuilder.Replace(Path.DirectorySeparatorChar, '/');
		this.StreamingAssetsPath = stringBuilder.ToString();
		StringBuilderPool.Discard(stringBuilder);


	}
    #endregion

    #region file load delelet
    public virtual void DeleteLocalFile()
	{
		if (this.IsLoaded)
		{
			return;
		}
		if (File.Exists(this.PersistentDataPath))
		{
            FileAttributes fileAttributes = File.GetAttributes(this.PersistentDataPath);
			if ((fileAttributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
			{
				fileAttributes &= ~FileAttributes.ReadOnly;
                File.SetAttributes(this.PersistentDataPath, fileAttributes);
			}
            File.Delete(this.PersistentDataPath);
		}
	}

    public abstract bool Load();
    public abstract bool Unload(bool forceUnload = false);
    public abstract bool CacheAssetObjects();
    public abstract bool UnCacheAssetObjects();
    #endregion

    public override string ToString()
	{
		StringBuilder pooled = StringBuilderPool.GetPooled();
        pooled.AppendFormat("{0}: {1}, {2}, ver:{3}, downloadSize:{5}, {6}, {7}, {8}", new object[]
        {
            this.FullName,
            this.ContentType,
            (!this.Local) ? "remote" : "local",
            this.Version,
            this.DownloadSize,
            (this.LoadedObject != null) ? "loaded" : "not loaded",
            (!this.IsDownloaded) ? "not downloaded" : "downloaded",
            (!this.IsMandatory) ? "not mandatory" : "mandatory"
        });
        string result = pooled.ToString();
        StringBuilderPool.Discard(pooled);
		return result;
	}
}
