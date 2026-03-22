using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using rail;
using XL.Game.Language;

public class WeGameModPublisher
{
    public Action OnUploadComplete;
    public Action<string> OnUploadFail;

    /// <summary>
    /// 本地mod数据
    /// </summary>
    private ModStaging _stagingMod;
    public ModStaging StagingMod
    {
        get
        {
           return _stagingMod;
        }
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public WeGameModPublisher()
    {
        this._stagingMod = new ModStaging();
    }

    public void Init()
    {
        this._stagingMod.Init();
    }

    /// <summary>
    /// 发布MOD 物品
    /// </summary>
    /// <param name="inItemTitle"></param>
    /// <param name="inItemDescription"></param>
    public void SubmitMod(string inItemTitle, string inItemDescription,string version)
    {
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnSubmitCallback);

        IRailSpaceWork work = WeGameModManager._userSpaceHelper.CreateSpaceWork(EnumRailSpaceWorkType.kRailSpaceWorkTypeMod);
        work.SetName(inItemTitle);
        work.SetDescription(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.DESCRIPTION_CONTENT"));
        work.SetPreviewImage(this._stagingMod.GetPreviewImagePath());
        work.SetContentFromFolder(this._stagingMod.ModStagingFolder);
        work.SetVersion(version);
        work.SetTags(this._stagingMod.Tags);
        RailResult result = work.StartSync("SubmitMod");
        //string metaData = ModMetadata.CreateMetadata(this._stagingMod);
        if(result == RailResult.kSuccess)
        {
            //WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnSubmitCallback);
        }
        else
        {
            Debug.Log("WeGameModPublisher - Fail to submit item, wegame returned error: " + result.ToString(), null);
            WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnSubmitCallback);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail(result.ToString());
            }
        }
    }


    /// <summary>
    /// 更新物品
    /// </summary>
    /// <param name="spaceWorkID"></param>
    /// <param name="inNewTitle"></param>
    /// <param name="inNewDescription"></param>
    public void UpdateMod(SpaceWorkID spaceWorkID, string inNewTitle, string inNewDescription, string version)
    {
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnUpdateCallback);

        IRailSpaceWork work = WeGameModManager._userSpaceHelper.OpenSpaceWork(spaceWorkID);
        work.SetName(inNewTitle);
        //work.SetDescription(inNewDescription);
        //work.SetPreviewImage(this._stagingMod.GetPreviewImagePath());
        work.SetContentFromFolder(this._stagingMod.ModStagingFolder);
        work.SetVersion(version);
        work.SetTags(this._stagingMod.Tags);
        RailResult result = work.StartSync("UpdateMod");
        //string metaData = ModMetadata.CreateMetadata(this._stagingMod);
        if (result == RailResult.kSuccess)
        {
            //WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnUpdateCallback);
        }
        else
        {
            WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnUpdateCallback);
            Debug.Log("WeGameModPublisher - Fail to update item, wegame returned error: " + result.ToString(), null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail(result.ToString());
            }
        }
    }


    /// <summary>
    /// 提交回调
    /// </summary>
    /// <param name="event_id"></param>
    /// <param name="data"></param>
    private void OnSubmitCallback(RAILEventID event_id, EventBase data)
    {
        WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnSubmitCallback);

        if (event_id != RAILEventID.kRailEventUserSpaceSyncResult)
            return;

        SyncSpaceWorkResult result = data as SyncSpaceWorkResult;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("WeGameModPublisher - Success submitting item!");
            if (this.OnUploadComplete != null)
            {
                this.OnUploadComplete();
            }
        }
        else
        {
            Debug.Log("WeGameModPublisher - Fail to submit item, wegame returned error: " + result.result.ToString(), null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail(result.result.ToString());
            }
        }

    
    }

    /// <summary>
    /// 更新回调
    /// </summary>
    /// <param name="event_id"></param>
    /// <param name="data"></param>
    private void OnUpdateCallback(RAILEventID event_id, EventBase data)
    {
        WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnUpdateCallback);

        if (event_id != RAILEventID.kRailEventUserSpaceSyncResult)
            return;

        SyncSpaceWorkResult result = data as SyncSpaceWorkResult;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("WeGameModPublisher - Success update item!");
            if (this.OnUploadComplete != null)
            {
                this.OnUploadComplete();
            }
        }
        else
        {
            Debug.Log("WeGameModPublisher - Fail to update item, wegame returned error: " + result.result.ToString(), null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail(result.result.ToString());
            }
        }
    }
}
 
