using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using rail;
using XL.Game.Language;

public class ModWeGame : ModBase
{
    protected Texture2D _previewTexture;
    public Texture2D PreviewTexture
    {
        get
        {
            return _previewTexture;
        }
    }

    public bool IsSubscribed
    {
        get;
        set;
    }

    public bool IsInstalled
    {
        get;
        set;
    }

    public bool NeedsUpdate
    {
        get;
        set;
    }

    public bool IsDownloading
    {
        get;
        set;
    }

    public string AuthorName
    {
        get;
        set;
    }

    public ulong Score
    {
        get;
        set;
    }

    public uint TotalSubs
    {
        get;
        set;
    }

    public uint TotalGood
    {
        get;
        set;
    }

    public uint TotalBad
    {
        get;
        set;
    }

    public string Version
    {
        get;
        set;
    }

    public int MyVote
    {
        get;
        set;
    }

    public string URL
    {
        get;
        set;
    }


    private SpaceWorkID _ID_Wegame;
    public SpaceWorkID ID_Wegame
    {
        set
        {
            _ID_Wegame = value;
        }
        get
        {
            return _ID_Wegame;
        }
    }

    private IRailSpaceWork _modDetail;
    public IRailSpaceWork ModDetail
    {
        get
        {
            return _modDetail;
        }
    }

    public ulong WorkFileSize
    {
        get;
        set;
    }

    public uint CreateTime
    {
        get;
        set;
    }

    public uint LastUpdateTime
    {
        get;
        set;
    }

    public Action OnUpdate;

    public ModWeGame(RailSpaceWorkDescriptor descriptor,bool isSubscribed =false)
    {
        this.ID_Wegame = descriptor.id;
        this.ID = descriptor.id.id_;
        this.IsSubscribed = isSubscribed;
        this._name = descriptor.name;

        WeGameManager.Instance.ModManager.ModFetcher.OnUpdateMetadataSuccess += OnUpdateMetadataSuccess;
        WeGameManager.Instance.ModManager.ModFetcher.OnUpdateMetadataFailure += OnUpdateMetadataFailed;
        WeGameManager.Instance.ModManager.ModFetcher.UpdateMetadata(this.ID_Wegame, out _modDetail);
    }

    public void UpdateWorkspace()
    {
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnSyncCallback);
        RailResult StartSyncResult = _modDetail.StartSync("StartSync" + this.ID.ToString());
        if (StartSyncResult == RailResult.kSuccess)
        {
            this.IsDownloading = true;
        }
    }

    private void OnUpdateMetadataSuccess(AsyncUpdateMetadataResult result)
    {
        if (result.user_data != "UpdateMetadata" + this.ID.ToString())
            return;

        WeGameManager.Instance.ModManager.ModFetcher.OnUpdateMetadataSuccess -= OnUpdateMetadataSuccess;
        WeGameManager.Instance.ModManager.ModFetcher.OnUpdateMetadataFailure -= OnUpdateMetadataFailed;
     
        List<RailSpaceWorkVoteDetail> vote_details = new List<RailSpaceWorkVoteDetail>();
        _modDetail.GetVoteDetail(vote_details);

        uint rate = 0;
        uint rateCount = 0;
        this.TotalGood = 0;
        this.TotalBad = 0;

        foreach (var v in vote_details)
        {
            if((int)v.vote_value == (int)EnumRailSpaceWorkVoteValue.kRailSpaceWorkVoteFive || (int)v.vote_value == (int)EnumRailSpaceWorkVoteValue.kRailSpaceWorkVoteOne)
            {
                rateCount += (uint)v.voted_players;
                rate += (uint)v.vote_value * (uint)v.voted_players;
            }

            if ((int)v.vote_value == (int)EnumRailSpaceWorkVoteValue.kRailSpaceWorkVoteFive)
            {
                this.TotalGood += (uint)v.voted_players;
            }

            if ((int)v.vote_value == (int)EnumRailSpaceWorkVoteValue.kRailSpaceWorkVoteOne)
            {
                this.TotalBad += (uint)v.voted_players;
            }

        }
        if (rateCount == 0)
            rateCount = 1;

        this.Score = (ulong)(((float)rate / (float)rateCount)*20);

        this.TotalSubs = (uint)_modDetail.GetSubscribedCount();
        this.MyVote = (int)_modDetail.GetMyVote();
        string version= "";
        _modDetail.GetVersion(out version);
        this.Version = version;
        _modDetail.GetTags(_tags);
        _modDetail.GetDescription(out this._description);
        _modDetail.GetWorkLocalFolder(out this._modFolder);
        this.CreateTime= _modDetail.GetCreateTime();
        this.LastUpdateTime = _modDetail.GetLastUpdateTime();
        this.WorkFileSize = _modDetail.GetWorkFileSize();
        string url = "";
        _modDetail.GetUrl(out url);
        this.URL = url;

        List<RailID> uploader = new List<RailID>();
        _modDetail.GetUploaderIDs(uploader);

        if (OnUpdate != null)
            OnUpdate();

        IRailUsersHelper playerHelp = rail_api.RailFactory().RailUsersHelper();
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUsersGetUsersInfo, OnGetUsersInfoCallback);
        RailResult AsyncGetUsersInfoResult = playerHelp.AsyncGetUsersInfo(uploader, "GetUsersInfo" + this.ID.ToString());
        if (AsyncGetUsersInfoResult == RailResult.kFailure)
        {
            WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUsersGetUsersInfo, OnGetUsersInfoCallback);
        }

        uint state = _modDetail.GetState();
        string localVersion;
        _modDetail.GetLocalVersion(out localVersion);
        string cloudVersion;
        _modDetail.GetVersion(out cloudVersion);

        IsDownloading = false;
        NeedsUpdate = false;
        IsInstalled = false;
        if ((state & (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloading) == (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloading)
        {
            IsDownloading = true;
        }
        else if (cloudVersion != localVersion)
        {
            NeedsUpdate = true;
        }
        else if ((state & (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloaded) == (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloaded)
        {
            IsInstalled = true;
        }
    }

    private void OnUpdateMetadataFailed(AsyncUpdateMetadataResult result)
    {
        if (result.user_data != "UpdateMetadata" + this.ID.ToString())
            return;

        WeGameManager.Instance.ModManager.ModFetcher.OnUpdateMetadataSuccess -= OnUpdateMetadataSuccess;
        WeGameManager.Instance.ModManager.ModFetcher.OnUpdateMetadataFailure -= OnUpdateMetadataFailed;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.UPDATE_MOD_DETAIL_FAILED"),this.Name), UIDialogBtnStat.ok, null);
    }

    private void OnGetUsersInfoCallback(RAILEventID event_id, EventBase resultdata)
    {
        if (resultdata.user_data != "GetUsersInfo" + this.ID.ToString())
            return;

        WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUsersGetUsersInfo, OnGetUsersInfoCallback);

        if (event_id != RAILEventID.kRailEventUsersGetUsersInfo || !(resultdata is RailUsersInfoData))
            return;

        RailUsersInfoData result = resultdata as RailUsersInfoData;

        if (result.result == RailResult.kSuccess)
        {
            List<PlayerPersonalInfo> editors = result.user_info_list;
            string editorStr = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.MODEDITOR");
            editorStr += " : ";
            foreach (var item in editors)
                editorStr += item.rail_name + " ";
            this.AuthorName = editorStr;

            if (OnUpdate != null)
                OnUpdate();
        }
    }

    private void OnSyncCallback(RAILEventID event_id, EventBase data)
    {
        if (event_id != RAILEventID.kRailEventUserSpaceSyncResult)
            return;

        SyncSpaceWorkResult result = data as SyncSpaceWorkResult;

        if (result.user_data != "StartSync" + this.ID.ToString())
            return;

        WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnSyncCallback);

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("StartSync - Successed! Name: " + this.Name);

            uint state = _modDetail.GetState();
            IsDownloading = false;
            NeedsUpdate = false;
            IsInstalled = false;
            if ((state & (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloading) == (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloading)
            {
                IsDownloading = true;
            }
            else if ((state & (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateNeedsSync) == (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateNeedsSync)
            {
                NeedsUpdate = true;
            }
            else if ((state & (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloaded) == (uint)EnumRailSpaceWorkState.kRailSpaceWorkStateDownloaded)
            {
                IsInstalled = true;
            }

            if (OnUpdate != null)
                OnUpdate();
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "",string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.STARTSYNCFAILED"),this.Name), UIDialogBtnStat.ok, null);
            Debug.Log("StartSync - Fail!, wegame returned error: " + result.result.ToString() + " name: " + this.Name);
        }
    }

    protected override void LoadModFolderInfo()
    {
        _modDetail.GetWorkLocalFolder(out this._modFolder);
        base.LoadModFolderInfo();
    }
}