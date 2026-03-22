using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

 
public class SteamModPublisher
{
    public Action OnUploadComplete;
    public Action<string> OnUploadFail;

    private CallResult<CreateItemResult_t> _createItemResult = new CallResult<CreateItemResult_t>(null);
    private CallResult<SubmitItemUpdateResult_t> _submitItemResult = new CallResult<SubmitItemUpdateResult_t>(null);
    private CallResult<SubmitItemUpdateResult_t> _updateItemResult = new CallResult<SubmitItemUpdateResult_t>(null);
    private List<PublishedFileId_t> _filesPublished = new List<PublishedFileId_t>();
    private PublishedFileId_t _currentItemPublished = default(PublishedFileId_t);
    private PublishedFileId_t _updateItemPublished = default(PublishedFileId_t);
    private UGCUpdateHandle_t _uploadHandle = default(UGCUpdateHandle_t);

    private string _itemTitle;
    private string _itemDescription;
    private string _itemContentFolder;
    private ModStaging _stagingMod;

    public float UploadCompletion
    {
        get
        {
            if (!SteamManager.Initialized)
            {
                return 0f;
            }
            ulong num = 0uL;
            ulong num2 = 0uL;
            SteamUGC.GetItemUpdateProgress(this._uploadHandle, out num, out num2);
            if (num2 > 0uL)
            {
                return num / num2;
            }
            return 0f;
        }
    }
    public bool IsStaging
    {
        get
        {
            return this._stagingMod.IsTestLocal;
        }
    }
    public ModStaging StagingMod
    {
        get
        {
            return this._stagingMod;
        }
    }

    public SteamModPublisher()
    {
        this._stagingMod = new ModStaging();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Init()
    {
        this._stagingMod.Init();
    }

    /// <summary>
    /// 发布MOD 物品
    /// </summary>
    /// <param name="inItemTitle"></param>
    /// <param name="inItemDescription"></param>
    public void PublishMod(string inItemTitle, string inItemDescription)
    {
        if (SteamManager.Initialized)
        {
            this._itemTitle = inItemTitle;
            this._itemDescription = inItemDescription;
            this._itemContentFolder = this._stagingMod.ModStagingFolder;
            this._createItemResult = CallResult<CreateItemResult_t>.Create(null);
            SteamAPICall_t hAPICall = SteamUGC.CreateItem(SteamManager.Instance.AppId, EWorkshopFileType.k_EWorkshopFileTypeCommunity);
            this._createItemResult.Set(hAPICall, new CallResult<CreateItemResult_t>.APIDispatchDelegate(this.OnCreateItem));
        }
        else
        {
            Debug.Log("ModdingSystem::PublishMod - Steam is not initialized!", null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail("ModdingSystem::PublishMod - Steam is not initialized!");
            }
        }
    }

    /// <summary>
    /// 创建物品
    /// </summary>
    /// <param name="callback"></param>
    /// <param name="IOFailure"></param>
    private void OnCreateItem(CreateItemResult_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModUploader -  Fail creating new item", null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail(callback.m_eResult.ToString());
            }
        }
        else
        {
            PublishedFileId_t nPublishedFileId = callback.m_nPublishedFileId;
            this._filesPublished.Add(nPublishedFileId);
            this._currentItemPublished = nPublishedFileId;
            if (callback.m_bUserNeedsToAcceptWorkshopLegalAgreement)
            {
                SteamManager.Instance.ModManager.OpenItemWebpageOnOverlay(this._currentItemPublished);
            }

            this._submitItemResult = CallResult<SubmitItemUpdateResult_t>.Create(new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.OnSubmit));
            this._uploadHandle = SteamUGC.StartItemUpdate(SteamManager.Instance.AppId, nPublishedFileId);

            SteamUGC.SetItemTitle(this._uploadHandle, this._itemTitle);
            //SteamUGC.SetItemDescription(this._uploadHandle, this._itemDescription);
            SteamUGC.SetItemContent(this._uploadHandle, Path.GetFullPath(this._itemContentFolder));
            //this.SetItemMetadata(this._uploadHandle);
            this.SetItemPreview(this._uploadHandle);
            this.SetItemTags(this._uploadHandle);
            SteamAPICall_t hAPICall = SteamUGC.SubmitItemUpdate(this._uploadHandle, string.Empty);
            this._submitItemResult.Set(hAPICall, null);
        }
    }

    /// <summary>
    /// 更新物品
    /// </summary>
    /// <param name="inPublishedID"></param>
    /// <param name="inNewTitle"></param>
    /// <param name="inNewDescription"></param>
    public void UpdateExistingMod(PublishedFileId_t inPublishedID, string inNewTitle, string inNewDescription)
    {
        if (SteamManager.Initialized)
        {
            this._itemContentFolder = this._stagingMod.ModStagingFolder;
            this._updateItemPublished = inPublishedID;
            this._updateItemResult = CallResult<SubmitItemUpdateResult_t>.Create(new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.OnUpdate));
            this._uploadHandle = SteamUGC.StartItemUpdate(new AppId_t(SteamManager.Instance._appId), inPublishedID);
            //SteamUGC.SetItemTitle(this._uploadHandle, inNewTitle);
            //SteamUGC.SetItemDescription(this._uploadHandle, inNewDescription);
            SteamUGC.SetItemContent(this._uploadHandle, Path.GetFullPath(this._itemContentFolder));
            //this.SetItemMetadata(this._uploadHandle);
            this.SetItemPreview(this._uploadHandle);
            this.SetItemTags(this._uploadHandle);
            SteamAPICall_t hAPICall = SteamUGC.SubmitItemUpdate(this._uploadHandle, string.Empty);
            this._updateItemResult.Set(hAPICall, null);
        }
        else
        {
            Debug.Log("ModdingSystem::UpdateExistingMod - Steam is not initialized!", null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail("ModdingSystem::UpdateExistingMod - Steam is not initialized!");
            }
        }
    }


    /// <summary>
    /// 设置物品 Metadata
    /// </summary>
    /// <param name="inHandle"></param>
    private void SetItemMetadata(UGCUpdateHandle_t inHandle)
    {
        string pchMetaData = ModMetadata.CreateMetadata(this._stagingMod);
        SteamUGC.SetItemMetadata(inHandle, pchMetaData);
    }


    /// <summary>
    /// 设置物品 预览图
    /// </summary>
    /// <param name="inHandle"></param>
    private void SetItemPreview(UGCUpdateHandle_t inHandle)
    {
        string previewImagePath = this._stagingMod.GetPreviewImagePath();
        if (!string.IsNullOrEmpty(previewImagePath))
        {
            SteamUGC.SetItemPreview(inHandle, previewImagePath);
        }
    }


    /// <summary>
    /// 设置物品 标签Tags
    /// </summary>
    /// <param name="inHandle"></param>
    private void SetItemTags(UGCUpdateHandle_t inHandle)
    {
        List<string> tags = this._stagingMod.Tags;
        SteamUGC.SetItemTags(inHandle, tags);
    }

    /// <summary>
    /// 提交 事件
    /// </summary>
    /// <param name="callback"></param>
    /// <param name="IOFailure"></param>
    private void OnSubmit(SubmitItemUpdateResult_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModUploader - Fail to submit item, Steam returned error: " + callback.m_eResult.ToString(), null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail(callback.m_eResult.ToString());
            }
        }
        else
        {
            //App.instance.modManager.OpenItemWebpageOnOverlay(this.mCurrentItemPublished);
            Debug.Log("ModdingSystem::SteamModUploader - Success submitting item", null);
            if (this.OnUploadComplete != null)
            {
                this.OnUploadComplete();
            }
        }
    }

    /// <summary>
    /// 更新 事件
    /// </summary>
    /// <param name="callback"></param>
    /// <param name="IOFailure"></param>
    private void OnUpdate(SubmitItemUpdateResult_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModUploader - Fail to update item, Steam returned error: " + callback.m_eResult.ToString(), null);
            if (this.OnUploadFail != null)
            {
                this.OnUploadFail(callback.m_eResult.ToString());
            }
        }
        else
        {
            //App.instance.modManager.OpenItemWebpageOnOverlay(this.mUpdateItemPublished);
            Debug.Log("ModdingSystem::SteamModUploader - Success updating item", null);
            if (this.OnUploadComplete != null)
            {
                this.OnUploadComplete();
            }
        }
    }
}
 
