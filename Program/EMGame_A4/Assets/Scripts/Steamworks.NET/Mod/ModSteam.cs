using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ModSteam : ModBase
{
    private static List<Texture2D> _downloadedTextures = new List<Texture2D>();
    public Texture2D _previewTexture;
    public Action OnFetchPreview;

  
    public string _previewImageURL
    {
        private set;
        get;
    }

 
    private SteamUGCDetails_t _modDetails = default(SteamUGCDetails_t);


    public SteamUGCDetails_t ModDetails
    {
        get
        {
            return this._modDetails;
        }
    }

    public override List<string> Tags
    {
        get
        {
            return new List<string>(_modDetails.m_rgchTags.Split(','));
        }

    }

    public bool IsInstalled
    {
        get
        {
            return ModSteam.HasFlagState(this._modDetails.m_nPublishedFileId, 4u);
        }
    }

    public bool IsSubscribed
    {
        get
        {
            return ModSteam.HasFlagState(this._modDetails.m_nPublishedFileId, 1u);
        }
    }

    public bool NeedsUpdate
    {
        get
        {
            return ModSteam.HasFlagState(this._modDetails.m_nPublishedFileId, 8u);
        }
    }

    public bool IsDownloading
    {
        get
        {
            return ModSteam.HasFlagState(this._modDetails.m_nPublishedFileId, 16u) || ModSteam.HasFlagState(this._modDetails.m_nPublishedFileId, 32u);
        }
    }

    public string AuthorName
    {
        get
        {
            return SteamFriends.GetFriendPersonaName((CSteamID)this.ModDetails.m_ulSteamIDOwner);
        }
    }


    public float Score
    {
        get
        {
            return this.ModDetails.m_flScore;
        }
    }

    public uint TotalVotes
    {
        get
        {
            return this.ModDetails.m_unVotesUp + this.ModDetails.m_unVotesDown;
        }
    }

    public int Stars
    {
        get
        {
            return Mathf.CeilToInt(5f * this.Score);
        }
    }

    public ModSteam(SteamUGCDetails_t modDetails)
    {
        this._modDetails = modDetails;
    }


    protected override void LoadModFolderInfo()
    {
        ulong num = 0uL;
        string mModFolder = null;
        uint num2 = 0u;
        if (SteamUGC.GetItemInstallInfo(this.ModDetails.m_nPublishedFileId, out num, out mModFolder, 260u, out num2))
        {
            this._modFolder = mModFolder;
            base.LoadModFolderInfo();
        }
    }

    public static bool HasFlagState(PublishedFileId_t publishedID, uint inItemState)
    {
        uint itemState = SteamUGC.GetItemState(publishedID);
        uint num = itemState & inItemState;
        return num == inItemState;
    }

    public static bool HasPersonChangeStateFlag(EPersonaChange inPersonaChange, int inPersonaChangeFlag)
    {
        int num = (int)(inPersonaChange & (EPersonaChange)inPersonaChangeFlag);
        return num == inPersonaChangeFlag;
    }

    public void SetPreviewURL(string inURL)
    {
        this._previewImageURL = inURL;
    }


    public static void UnloadDownloadedTextures()
    {
        for (int i = 0; i < ModSteam._downloadedTextures.Count; i++)
        {
            UnityEngine.Object.DestroyImmediate(ModSteam._downloadedTextures[i]);
        }
        ModSteam._downloadedTextures.Clear();
    }

    public IEnumerator DownloadPreviewTexture()
    {
        yield return new WaitForSeconds(1f);

        WWW download = new WWW(this._previewImageURL);
        yield return download;

        if (download.error != null)
        {
            Utility.LogError(download.error);
            download.Dispose();
            yield break;
        }

        this._previewTexture = new Texture2D(0, 0, TextureFormat.DXT1, false);
        download.LoadImageIntoTexture(this._previewTexture);

        download.Dispose();
        download = null;

        ModSteam._downloadedTextures.Add(this._previewTexture);

        if (this.OnFetchPreview != null)
        {
            this.OnFetchPreview();
        }

        yield return null;
    }
}
 
