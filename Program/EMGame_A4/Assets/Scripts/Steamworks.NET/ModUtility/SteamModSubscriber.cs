using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

 
public class SteamModSubscriber
{
    public Action OnSubscribeItemAction;
    public Action OnUnsubscribeItemAction;
    public Action OnInstalledItemAction;

    private Callback<RemoteStoragePublishedFileSubscribed_t> _itemSubscribed;
    private Callback<RemoteStoragePublishedFileUnsubscribed_t> _itemUnsubscribed;
    private Callback<ItemInstalled_t> _itemInstalled;

    [NonSerialized]
    private ModSteam _subscribingModCache;


    public SteamModSubscriber()
    {
        if (SteamManager.Initialized)
        {
            this._itemSubscribed = Callback<RemoteStoragePublishedFileSubscribed_t>.Create(new Callback<RemoteStoragePublishedFileSubscribed_t>.DispatchDelegate(this.OnSubscribeItem));
            this._itemUnsubscribed = Callback<RemoteStoragePublishedFileUnsubscribed_t>.Create(new Callback<RemoteStoragePublishedFileUnsubscribed_t>.DispatchDelegate(this.OnUnsubscribeItem));
            this._itemInstalled = Callback<ItemInstalled_t>.Create(new Callback<ItemInstalled_t>.DispatchDelegate(this.OnItemInstalled));
        }
    }

    /// <summary>
    /// 订阅物品
    /// </summary>
    /// <param name="inModToSubscribe"></param>
    public void SubscribeItem(ModSteam inModToSubscribe)
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::SubscribeItem - trying to subscribe item when Steam is not Initialized!", null);
            return;
        }
        this._subscribingModCache = inModToSubscribe;
        SteamUGC.SubscribeItem(inModToSubscribe.ModDetails.m_nPublishedFileId);
    }

    /// <summary>
    /// 取消订阅 物品
    /// </summary>
    /// <param name="inModToUnsubscribe"></param>
    public void UnsubscribeItem(ModSteam inModToUnsubscribe)
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::UnsubscribeItem - trying to unsubscribe item when Steam is not Initialized!", null);
            return;
        }
        SteamUGC.UnsubscribeItem(inModToUnsubscribe.ModDetails.m_nPublishedFileId);
    }


    /// <summary>
    /// 订阅成功 回调函数
    /// </summary>
    /// <param name="publishedFileSubscription"></param>
    private void OnSubscribeItem(RemoteStoragePublishedFileSubscribed_t publishedFileSubscription)
    {
        if (publishedFileSubscription.m_nAppID == SteamManager.Instance.AppId)
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            if (!modManager.IsModAlreadyInList(modManager.AllUserSubscribedMods, publishedFileSubscription.m_nPublishedFileId))
            {
                if (this._subscribingModCache != null && this._subscribingModCache.ModDetails.m_nPublishedFileId == publishedFileSubscription.m_nPublishedFileId)
                {
                    modManager.AllUserSubscribedMods.Add(this._subscribingModCache);
                    this._subscribingModCache.Init();
                    this._subscribingModCache = null;
                }
                else
                {
                    PublishedFileId_t[] inPublishedFileIDs = new PublishedFileId_t[]
                    {
                            publishedFileSubscription.m_nPublishedFileId
                    };
                    modManager.ModFetcher.GetWorkshopItemsDetails(inPublishedFileIDs, 1u);
                }
            }
            if (this.OnSubscribeItemAction != null)
            {
                this.OnSubscribeItemAction();
            }
        }
    }

    /// <summary>
    /// 取消订阅 回调函数
    /// </summary>
    /// <param name="publishedFileUnsubscribed"></param>
    private void OnUnsubscribeItem(RemoteStoragePublishedFileUnsubscribed_t publishedFileUnsubscribed)
    {
        if (publishedFileUnsubscribed.m_nAppID == SteamManager.Instance.AppId)
        {
            this.RemoveUnsubscribedItem(publishedFileUnsubscribed.m_nPublishedFileId);
            if (this.OnUnsubscribeItemAction != null)
            {
                this.OnUnsubscribeItemAction();
            }
        }
    }

    /// <summary>
    /// 成功安装 回调函数
    /// </summary>
    /// <param name="itemInstalled"></param>
    private void OnItemInstalled(ItemInstalled_t itemInstalled)
    {
        if (itemInstalled.m_unAppID == SteamManager.Instance.AppId)
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            if (modManager.IsModAlreadyInList(modManager.AllUserSubscribedMods, itemInstalled.m_nPublishedFileId))
            {
                ModSteam subscribedMod = modManager.GetSubscribedMod(itemInstalled.m_nPublishedFileId.m_PublishedFileId);
                subscribedMod.Init();
            }
            if (this.OnInstalledItemAction != null)
            {
                this.OnInstalledItemAction();
            }
        }
    }

    /// <summary>
    /// 删除取消订阅的物品
    /// </summary>
    /// <param name="inSteamModID"></param>
    public void RemoveUnsubscribedItem(PublishedFileId_t inSteamModID)
    {
        ModManager modManager = SteamManager.Instance.ModManager;
        for (int i = 0; i < modManager.AllUserSubscribedMods.Count; i++)
        {
            if (modManager.AllUserSubscribedMods[i].ModDetails.m_nPublishedFileId == inSteamModID)
            {
                modManager.AllUserSubscribedMods.RemoveAt(i);
                break;
            }
        }
    }
}
 
