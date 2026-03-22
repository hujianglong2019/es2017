using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

 
public class SteamModFetcher
{
    public Action<List<ModSteam>, uint> OnFetchSubscribedSuccess;
    public Action<string> OnFetchSubscribedFailure;
    public Action<List<ModSteam>, uint> OnFetchPublishedSuccess;
    public Action<string> OnFetchPublishedFailure;
    public Action<List<ModSteam>, uint> OnFetchAllWorkshopItemsSuccess;
    public Action<string> OnFetchAllWorkshopItemsFailure;
    public Action<List<ModSteam>, uint> OnFetchWorkshopItemsDetailsSuccess;
    public Action<string> OnFetchWorkshopItemsDetailsFailure;
    public Action<ulong> OnFetchSteamModAuthor;

    private CallResult<SteamUGCQueryCompleted_t> _queryAllSubscribedCompleted = new CallResult<SteamUGCQueryCompleted_t>(null);
    private CallResult<SteamUGCQueryCompleted_t> _queryPublishedCompleted = new CallResult<SteamUGCQueryCompleted_t>(null);
    private CallResult<SteamUGCQueryCompleted_t> _queryAllWorkshopItemsCompleted = new CallResult<SteamUGCQueryCompleted_t>(null);
    private CallResult<SteamUGCQueryCompleted_t> _querySubscribedItemsCompleted = new CallResult<SteamUGCQueryCompleted_t>(null);
    private CallResult<SteamUGCQueryCompleted_t> _queryGetItemsDetailsCompleted = new CallResult<SteamUGCQueryCompleted_t>(null);
    private Callback<PersonaStateChange_t> _personStateChange;

    private uint _allSubscribedItemsCount;
    private uint _publishedItemsCount;
    private uint _allWorkshopItemsCount;
    private uint _subscribedItemsCount;

    public uint PublishedItemsCount
    {
        get
        {
            return this._publishedItemsCount;
        }
    }

    public uint SubscribedItemsCount
    {
        get
        {
            return this._subscribedItemsCount;
        }
    }
    public uint AllWorkshopItemsCount
    {
        get
        {
            return this._allWorkshopItemsCount;
        }
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Init()
    {
        this._personStateChange = Callback<PersonaStateChange_t>.Create(new Callback<PersonaStateChange_t>.DispatchDelegate(this.OnPersonaStateChange));
    }

    /// <summary>
    /// 得到mod 的作者
    /// </summary>
    /// <param name="inSteamMod"></param>
    /// <param name="inAuthorName"></param>
    /// <returns></returns>
    public bool FetchAuthorName(ModSteam inSteamMod, out string inAuthorName)
    {
        inAuthorName = string.Empty;
        CSteamID cSteamID = (CSteamID)inSteamMod.ModDetails.m_ulSteamIDOwner;
        if (!SteamFriends.RequestUserInformation(cSteamID, false))
        {
            inAuthorName = SteamFriends.GetFriendPersonaName(cSteamID);
        }
        return !string.IsNullOrEmpty(inAuthorName);
    }


    private void OnPersonaStateChange(PersonaStateChange_t inPersonStateChangeCallback)
    {
        bool flag = ModSteam.HasPersonChangeStateFlag(inPersonStateChangeCallback.m_nChangeFlags, 1);
        if (flag && this.OnFetchSteamModAuthor != null)
        {
            this.OnFetchSteamModAuthor(inPersonStateChangeCallback.m_ulSteamID);
        }
    }


    private CallResult<SteamUGCQueryCompleted_t> QueryUserUGCRequest(EUserUGCList inListType, CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate dispatchDelegate, string[] includeTags, string[] excludeTags, uint inPaging = 1u)
    {
        if (SteamManager.Initialized)
        {
            AccountID_t accountID = SteamUser.GetSteamID().GetAccountID();
            CallResult<SteamUGCQueryCompleted_t> callResult = CallResult<SteamUGCQueryCompleted_t>.Create(dispatchDelegate);
            UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryUserUGCRequest(accountID, inListType, EUGCMatchingUGCType.k_EUGCMatchingUGCType_All, EUserUGCListSortOrder.k_EUserUGCListSortOrder_SubscriptionDateDesc, SteamManager.Instance.AppId, SteamManager.Instance.AppId, inPaging);
            SteamUGC.SetReturnMetadata(uGCQueryHandle_t, true);
            SteamUGC.SetReturnLongDescription(uGCQueryHandle_t, true);
            this.SetTags(uGCQueryHandle_t, includeTags, excludeTags);
            SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(uGCQueryHandle_t);
            callResult.Set(hAPICall, null);
            return callResult;
        }
        return null;
    }
    private CallResult<SteamUGCQueryCompleted_t> QueryAllUGCRequest(EUGCMatchingUGCType inListType, CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate dispatchDelegate, string[] includeTags, string[] excludeTags, uint inPaging = 1u)
    {
        if (SteamManager.Initialized)
        {
            CallResult<SteamUGCQueryCompleted_t> callResult = CallResult<SteamUGCQueryCompleted_t>.Create(dispatchDelegate);
            UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryAllUGCRequest(EUGCQuery.k_EUGCQuery_RankedByTrend, inListType, SteamManager.Instance.AppId, SteamManager.Instance.AppId, inPaging);
            SteamUGC.SetReturnMetadata(uGCQueryHandle_t, true);
            SteamUGC.SetReturnLongDescription(uGCQueryHandle_t, true);
            this.SetTags(uGCQueryHandle_t, includeTags, excludeTags);
            SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(uGCQueryHandle_t);
            callResult.Set(hAPICall, null);
            return callResult;
        }
        return null;
    }
    private CallResult<SteamUGCQueryCompleted_t> QueryUGCDetailsRequest(PublishedFileId_t[] inPublishedFileIDs, uint inNumberOfPublishedIDs, CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate dispatchDelegate)
    {
        if (SteamManager.Initialized)
        {
            CallResult<SteamUGCQueryCompleted_t> callResult = CallResult<SteamUGCQueryCompleted_t>.Create(dispatchDelegate);
            UGCQueryHandle_t handle = SteamUGC.CreateQueryUGCDetailsRequest(inPublishedFileIDs, inNumberOfPublishedIDs);
            SteamUGC.SetReturnMetadata(handle, true);
            SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(handle);
            callResult.Set(hAPICall, null);
            return callResult;
        }
        return null;
    }

    private void SetTags(UGCQueryHandle_t inHandle, string[] includeTags, string[] excludeTags)
    {
        if (includeTags != null)
        {
            for (int i = 0; i < includeTags.Length; i++)
            {
                SteamUGC.AddRequiredTag(inHandle, includeTags[i]);
            }
        }
        if (excludeTags != null)
        {
            for (int j = 0; j < excludeTags.Length; j++)
            {
                SteamUGC.AddExcludedTag(inHandle, excludeTags[j]);
            }
        }
    }

    public void GetAllUserSubscribedMods(uint inPaging = 1u)
    {
        this._queryAllSubscribedCompleted = this.MakeUserUGCRequest(EUserUGCList.k_EUserUGCList_Subscribed, new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnFetchAllSubscribedMods), null, null, inPaging);
    }
    public void QueryUserSubscribedMods(string[] includeTags, string[] excludeTags, uint inPaging = 1u)
    {
        this._querySubscribedItemsCompleted = this.MakeUserUGCRequest(EUserUGCList.k_EUserUGCList_Subscribed, new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnFetchSubscribedMods), includeTags, excludeTags, inPaging);
    }
    public void GetUserPublishedMods(string[] includeTags, string[] excludeTags, uint inPaging = 1u)
    {
        this._queryPublishedCompleted = this.MakeUserUGCRequest(EUserUGCList.k_EUserUGCList_Published, new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnFetchPublishedMods), includeTags, excludeTags, inPaging);
    }

    public CallResult<SteamUGCQueryCompleted_t> MakeUserUGCRequest(EUserUGCList inUGCListType, CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate inDelegate, string[] includeTags, string[] excludeTags, uint inPaging = 1u)
    {
        CallResult<SteamUGCQueryCompleted_t> callResult = this.QueryUserUGCRequest(inUGCListType, inDelegate, includeTags, excludeTags, inPaging);
        if (callResult == null)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to make UGC request for user, Steam Manager not initialized.", null);
            if (this.OnFetchSubscribedFailure != null)
            {
                this.OnFetchSubscribedFailure("Steam Manager not initialized. Make sure to have steam running and MotorsportManager installed.");
            }
        }
        return callResult;
    }

    public void GetAllWorkshopItems(string[] includeTags, string[] excludeTags, uint inPaging = 1u)
    {
        this._queryAllWorkshopItemsCompleted = this.QueryAllUGCRequest(EUGCMatchingUGCType.k_EUGCMatchingUGCType_All, new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnFetchAllWorkshopItems), includeTags, excludeTags, inPaging);
        if (this._queryAllWorkshopItemsCompleted == null)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to retrieve all steam workshop items UGC for user, Steam Manager not initialized.", null);
            if (this.OnFetchAllWorkshopItemsFailure != null)
            {
                this.OnFetchAllWorkshopItemsFailure("Steam Manager not initialized. Make sure to have steam running and MotorsportManager installed.");
            }
        }
    }

    public void GetWorkshopItemsDetails(PublishedFileId_t[] inPublishedFileIDs, uint inNumberOfPublishedIDs)
    {
        this._queryGetItemsDetailsCompleted = this.QueryUGCDetailsRequest(inPublishedFileIDs, inNumberOfPublishedIDs, new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(this.OnFetchWorkshopItemsDetails));
        if (this._queryGetItemsDetailsCompleted == null)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to retrieve steam workshop items details, Steam Manager not initialized.", null);
            if (this.OnFetchWorkshopItemsDetailsFailure != null)
            {
                this.OnFetchWorkshopItemsDetailsFailure("Steam Manager not initialized. Make sure to have steam running and MotorsportManager installed.");
            }
        }
    }

    private void OnFetchAllSubscribedMods(SteamUGCQueryCompleted_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to retrieve subscribed UGC for user", null);
            if (this.OnFetchSubscribedFailure != null)
            {
                this.OnFetchSubscribedFailure(callback.m_eResult.ToString());
            }
        }
        else
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            this._allSubscribedItemsCount = callback.m_unTotalMatchingResults;
            List<ModSteam> list = this.ProcessSuccessfulQueryResult(callback);
            modManager.AllUserSubscribedMods.AddRange(list);
            if ((ulong)this._allSubscribedItemsCount <= (ulong)((long)modManager.AllUserSubscribedMods.Count))
            {
                this.LoadSubscribedModsInfo();
                if (this.OnFetchSubscribedSuccess != null)
                {
                    this.OnFetchSubscribedSuccess(list, callback.m_unTotalMatchingResults);
                }
            }
            else
            {
                uint inPaging = (uint)Mathf.CeilToInt((float)((long)modManager.AllUserSubscribedMods.Count / (long)((ulong)this._allSubscribedItemsCount)));
                this.GetAllUserSubscribedMods(inPaging);
            }
        }
        SteamUGC.ReleaseQueryUGCRequest(callback.m_handle);
    }

    private void OnFetchSubscribedMods(SteamUGCQueryCompleted_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to retrieve subscribed UGC for user", null);
            if (this.OnFetchSubscribedFailure != null)
            {
                this.OnFetchSubscribedFailure(callback.m_eResult.ToString());
            }
        }
        else
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            this._subscribedItemsCount = callback.m_unTotalMatchingResults;
            List<ModSteam> list = this.ProcessSuccessfulQueryResult(callback);
            modManager.SubscribedWorkshopItems.Clear();
            modManager.SubscribedWorkshopItems.AddRange(list);
            if (this.OnFetchSubscribedSuccess != null)
            {
                this.OnFetchSubscribedSuccess(list, callback.m_unTotalMatchingResults);
            }
        }
        SteamUGC.ReleaseQueryUGCRequest(callback.m_handle);
    }

    private void OnFetchPublishedMods(SteamUGCQueryCompleted_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to retrieve published UGC for user", null);
            if (this.OnFetchPublishedFailure != null)
            {
                this.OnFetchPublishedFailure(callback.m_eResult.ToString());
            }
        }
        else
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            this._publishedItemsCount = callback.m_unTotalMatchingResults;
            List<ModSteam> list = this.ProcessSuccessfulQueryResult(callback);
            modManager.UserPublishedMods.Clear();
            modManager.UserPublishedMods.AddRange(list);
            if (this.OnFetchPublishedSuccess != null)
            {
                this.OnFetchPublishedSuccess(list, callback.m_unTotalMatchingResults);
            }
        }
        SteamUGC.ReleaseQueryUGCRequest(callback.m_handle);
    }


    private void OnFetchWorkshopItemsDetails(SteamUGCQueryCompleted_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to retrieve all steam workshop items UGC for user", null);
            if (this.OnFetchWorkshopItemsDetailsFailure != null)
            {
                this.OnFetchWorkshopItemsDetailsFailure(callback.m_eResult.ToString());
            }
        }
        else
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            List<ModSteam> list = this.ProcessSuccessfulQueryResult(callback);
            modManager.AllUserSubscribedMods.AddRange(list);
            if (this.OnFetchAllWorkshopItemsSuccess != null)
            {
                this.OnFetchAllWorkshopItemsSuccess(list, callback.m_unTotalMatchingResults);
            }
        }
        SteamUGC.ReleaseQueryUGCRequest(callback.m_handle);
    }


    private void OnFetchAllWorkshopItems(SteamUGCQueryCompleted_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.Log("ModdingSystem::SteamModFetcher - Fail to retrieve all steam workshop items UGC for user", null);
            if (this.OnFetchAllWorkshopItemsFailure != null)
            {
                this.OnFetchAllWorkshopItemsFailure(callback.m_eResult.ToString());
            }
        }
        else
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            this._allWorkshopItemsCount = callback.m_unTotalMatchingResults;
            List<ModSteam> list = this.ProcessSuccessfulQueryResult(callback);
            modManager.AllWorkshopItems.Clear();
            modManager.AllWorkshopItems.AddRange(list);
            if (this.OnFetchAllWorkshopItemsSuccess != null)
            {
                this.OnFetchAllWorkshopItemsSuccess(list, callback.m_unTotalMatchingResults);
            }
        }
        SteamUGC.ReleaseQueryUGCRequest(callback.m_handle);
    }


    private List<ModSteam> ProcessSuccessfulQueryResult(SteamUGCQueryCompleted_t callback)
    {
        List<ModSteam> list = new List<ModSteam>();
        uint unNumResultsReturned = callback.m_unNumResultsReturned;
        for (uint num = 0u; num < unNumResultsReturned; num += 1u)
        {
            SteamUGCDetails_t inModDetails = default(SteamUGCDetails_t);
            if (SteamUGC.GetQueryUGCResult(callback.m_handle, num, out inModDetails))
            {
                ModSteam steamMod = new ModSteam(inModDetails);
                steamMod.Init();
                string metadata = null;
                if (SteamUGC.GetQueryUGCMetadata(callback.m_handle, num, out metadata, 5000u))
                {
                    //steamMod.SetMetadata(metadata);
                }
                string previewURL = null;
                uint cchURLSize = 1000000u;
                if (SteamUGC.GetQueryUGCPreviewURL(callback.m_handle, num, out previewURL, cchURLSize))
                {
                    steamMod.SetPreviewURL(previewURL);
                }
                list.Add(steamMod);
            }
        }
        return list;
    }


    public float GetDownloadProgress(ModSteam inSteamMod)
    {
        if (SteamManager.Initialized && inSteamMod.IsDownloading)
        {
            ulong num = 0uL;
            ulong num2 = 0uL;
            if (SteamUGC.GetItemDownloadInfo(inSteamMod.ModDetails.m_nPublishedFileId, out num, out num2))
            {
                if (num2 > 0uL)
                {
                    return  (float)((double)num / num2);
                }
                return 0f;
            }
        }
        return 0f;
    }

    /// <summary>
    /// 下载mod
    /// </summary>
    /// <param name="inSteamMod"></param>
    /// <returns></returns>
    public bool DownloadMod(ModSteam inSteamMod)
    {
        return SteamManager.Initialized && SteamUGC.DownloadItem(inSteamMod.ModDetails.m_nPublishedFileId, true);
    }

    private void LoadSubscribedModsInfo()
    {
        List<ModSteam> allUserSubscribedMods = SteamManager.Instance.ModManager.AllUserSubscribedMods;
        for (int i = 0; i < allUserSubscribedMods.Count; i++)
        {
            allUserSubscribedMods[i].Init();
        }
    }
}
 
