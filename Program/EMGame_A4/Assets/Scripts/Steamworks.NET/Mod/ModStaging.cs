using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
 
public class ModStaging : ModBase
{
    public static readonly string _modStagingRoot = "Modding";
    public static readonly string _imagePath = "preview.png";
    public static readonly string _abDataPath = "/Data/";
    public static readonly string _abImagePath = "/Image/";
    public static readonly string _abMapPath = "/Map/";
    public static readonly string _abLanguagePath = "/Language/";
    public static readonly string _abCareerPath = "/Career/";
    private FileInfo _previewFileInfo;
 
    public string ModStagingFolder
    {
        get
        {
			return Path.Combine(Application.streamingAssetsPath, ModStaging._modStagingRoot).Replace('/',Path.DirectorySeparatorChar);
        }
    }

    public bool AssestBundleDataReady
    {
        get
        {
            return this._modFiles.Count > 0;
        }
    }

    private bool _isTestLocal;
    public bool IsTestLocal
    {
        get
        {
            return this._isTestLocal;
        }
        set
        {
            this._isTestLocal = value;
        }
    }

    public override void Init()
    {
        this.CreateFoldersIfNeeded();
        this._modFolder = this.ModStagingFolder;
        base.Init();
    }

    private void CreateFoldersIfNeeded()
    {
        if (!Directory.Exists(this.ModStagingFolder))
        {
            Directory.CreateDirectory(this.ModStagingFolder);
        }

        string text = Path.Combine(this.ModStagingFolder, "Data");
        if (!Directory.Exists(text))
        {
            Directory.CreateDirectory(text);
        }

        text = Path.Combine(this.ModStagingFolder, "Image");
        if (!Directory.Exists(text))
        {
            Directory.CreateDirectory(text);
        }


        text = Path.Combine(this.ModStagingFolder, "Map");
        if (!Directory.Exists(text))
        {
            Directory.CreateDirectory(text);
        }

        text = Path.Combine(this.ModStagingFolder, "Language");
        if (!Directory.Exists(text))
        {
            Directory.CreateDirectory(text);
        }

        text = Path.Combine(this.ModStagingFolder, "Career");
        if (!Directory.Exists(text))
        {
            Directory.CreateDirectory(text);
        }
    }

    protected override void LoadModFolderInfo()
    {
        string text = Path.Combine(this._modFolder, ModStaging._imagePath).Replace("\\", "/");
        if (File.Exists(text))
        {
            this._previewFileInfo = new FileInfo(text);
        }
        else
        {
            this._previewFileInfo = null;
        }
        base.LoadModFolderInfo();
    }

    public Texture2D GetPreviewImage()
    {
        Texture2D texture2D = null;
        if (this._previewFileInfo != null && File.Exists(this._previewFileInfo.FullName))
        {
            byte[] data = File.ReadAllBytes(this._previewFileInfo.FullName);
            texture2D = new Texture2D(2, 2);
            texture2D.LoadImage(data);
        }
        return texture2D;
    }

    public override List<string> Tags
    {
        get
        {
            List<string> list = new List<string>();
            for (int i = 0; i < base._modFiles.Count; i++)
            {
                string modFileTag = base._modFiles[i].GetModFileTag();
                if (!string.IsNullOrEmpty(modFileTag) && !list.Contains(modFileTag))
                {
                    list.Add(modFileTag);
                }
            }
            return list;
        }
    }

    public string GetPreviewImagePath()
    {
        string result = null;
        if (this._previewFileInfo != null && this.IsPreviewImageCorrectSize())
        {
            result = this._previewFileInfo.FullName;
        }
        return result;
    }

    public bool IsPreviewImageCorrectSize()
    {
        return this._previewFileInfo == null || this._previewFileInfo.Length <= 1024000L;
    }

}
 
