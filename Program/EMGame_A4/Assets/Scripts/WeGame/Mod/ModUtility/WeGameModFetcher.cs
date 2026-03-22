using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using rail;


public class WeGameModFetcher
{
    public Action<AsyncGetMySubscribedWorksResult> OnFetchSubscribedSuccess;
    public Action<string> OnFetchSubscribedFailure;

    public Action<AsyncQuerySpaceWorksResult> OnFetchMostPopularSuccess;
    public Action<string> OnFetchMostPopularFailure;

    public Action<AsyncQuerySpaceWorksResult> OnFetchMyPublishedSuccess;
    public Action<string> OnFetchMyPublishedFailure;

    public Action<AsyncUpdateMetadataResult> OnUpdateMetadataSuccess;
    public Action<AsyncUpdateMetadataResult> OnUpdateMetadataFailure;


    public WeGameModFetcher()
    {
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult, OnMostPopularCallback);
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceGetMySubscribedWorksResult, OnMySubscribedCallback);
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult, OnMyPublishedCallback);
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceUpdateMetadataResult, OnUpdateMetadataCallback);
    }

    #region MostPopular

    public void GetMostPopular()
    {
        RailSpaceWorkFilter filter = new RailSpaceWorkFilter();
        filter.type = new List<EnumRailSpaceWorkType>();
        filter.type.Add(EnumRailSpaceWorkType.kRailSpaceWorkTypeMod);

        //filter.classes = new List<EnumRailWorkFileClass>();
        //filter.classes.Add(EnumRailWorkFileClass.kRailWorkFileClassPopular);

        RailResult result =  WeGameModManager._userSpaceHelper.AsyncQuerySpaceWorks(filter,0, 6, EnumRailSpaceWorkOrderBy.kRailSpaceWorkOrderBySubscribedCount, new RailQueryWorkFileOptions(), "GetMostPopular");
        if (result == RailResult.kFailure)
        {
            Debug.Log("GetMostPopular - Failed! Wegame returned error: " + result.ToString(), null);
            if (this.OnFetchMostPopularFailure != null)
            {
                this.OnFetchMostPopularFailure(result.ToString());
            }
        }
  }

    private void OnMostPopularCallback(RAILEventID event_id, EventBase resultdata)
    {
        //WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult, OnMostPopularCallback);

        if (event_id != RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult || !(resultdata is AsyncQuerySpaceWorksResult))
            return;

        if (resultdata.user_data != "GetMostPopular")
            return;

        AsyncQuerySpaceWorksResult result = resultdata as AsyncQuerySpaceWorksResult;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("GetMostPopular - Success!");
            WeGameManager.Instance.ModManager._allMostPopular = new List<ModWeGame>();
            for (int i = 0; i < result.spacework_descriptors.Count; i++)
            {
                ModWeGame mod = new ModWeGame(result.spacework_descriptors[i]);
                WeGameManager.Instance.ModManager._allMostPopular.Add(mod);
            }

            if (this.OnFetchMostPopularSuccess != null)
            {
                this.OnFetchMostPopularSuccess(result);
            }
        }
        else
        {
            Debug.Log("GetMostPopular - Failed! Wegame returned error: " + result.result.ToString(), null);
            if (this.OnFetchMostPopularFailure != null)
            {
                this.OnFetchMostPopularFailure(result.result.ToString());
            }
        }
    }

    #endregion

    #region MySubscribed

    public void GetMySubscribed()
    {
        RailResult result = WeGameModManager._userSpaceHelper.AsyncGetMySubscribedWorks(0, 20, EnumRailSpaceWorkType.kRailSpaceWorkTypeMod);
        if (result == RailResult.kFailure)
        {
            Debug.Log("GetMySubscribed - Failed! Wegame returned error: " + result.ToString(), null);
            if (this.OnFetchSubscribedFailure != null)
            {
                this.OnFetchSubscribedFailure(result.ToString());
            }
        }
    }

    private void OnMySubscribedCallback(RAILEventID event_id, EventBase resultdata)
    {
        //WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceGetMySubscribedWorksResult, OnMySubscribedCallback);

        if (event_id != RAILEventID.kRailEventUserSpaceGetMySubscribedWorksResult || !(resultdata is AsyncGetMySubscribedWorksResult))
            return;

        AsyncGetMySubscribedWorksResult result = resultdata as AsyncGetMySubscribedWorksResult;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("GetMySubscribed - Success!");

            WeGameManager.Instance.ModManager._allSubscribed = new List<ModWeGame>();
            for(int i=0;i< result.spacework_descriptors.Count;i++)
            {
                ModWeGame mod = new ModWeGame(result.spacework_descriptors[i]);
                WeGameManager.Instance.ModManager._allSubscribed.Add(mod);
            }

            if (this.OnFetchSubscribedSuccess != null)
            {
                this.OnFetchSubscribedSuccess(result);
            }
        }
        else
        {
            Debug.Log("GetMySubscribed - Failed! Wegame returned error: " + result.result.ToString(), null);
            if (this.OnFetchSubscribedFailure != null)
            {
                this.OnFetchSubscribedFailure(result.result.ToString());
            }
        }
    }

    #endregion

    #region My Published

    public void GetMyPublished()
    {
        RailSpaceWorkFilter filter = new RailSpaceWorkFilter();
        filter.type = new List<EnumRailSpaceWorkType>();
        filter.type.Add(EnumRailSpaceWorkType.kRailSpaceWorkTypeMod);

        IRailPlayer player = rail_api.RailFactory().RailPlayer();
        RailID playerID =  player.GetRailID();
        filter.creator_list = new List<RailID>();
        filter.creator_list.Add(playerID);

        RailResult result = WeGameModManager._userSpaceHelper.AsyncQuerySpaceWorks(filter, 0, 20, EnumRailSpaceWorkOrderBy.kRailSpaceWorkOrderByLastUpdateTime, new RailQueryWorkFileOptions(), "GetMyPublished");
        if (result == RailResult.kFailure)
        {
            Debug.Log("GetMyPublished - Failed! Wegame returned error: " + result.ToString(), null);
            if (this.OnFetchMyPublishedFailure != null)
            {
                this.OnFetchMyPublishedFailure(result.ToString());
            }
        }
    }

    private void OnMyPublishedCallback(RAILEventID event_id, EventBase resultdata)
    {
        //WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult, OnMyPublishedCallback);

        if (event_id != RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult || !(resultdata is AsyncQuerySpaceWorksResult))
            return;

        if (resultdata.user_data != "GetMyPublished")
            return;

        AsyncQuerySpaceWorksResult result = resultdata as AsyncQuerySpaceWorksResult;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("GetMyPublished - Success!");

            WeGameManager.Instance.ModManager._allPublished = new List<ModWeGame>();
            for (int i = 0; i < result.spacework_descriptors.Count; i++)
            {
                ModWeGame mod = new ModWeGame(result.spacework_descriptors[i]);
                WeGameManager.Instance.ModManager._allPublished.Add(mod);
            }

            if (this.OnFetchMyPublishedSuccess != null)
            {
                this.OnFetchMyPublishedSuccess(result);
            }
        }
        else
        {
            Debug.Log("GetMyPublished - Failed! Wegame returned error: " + result.result.ToString(), null);
            if (this.OnFetchMyPublishedFailure != null)
            {
                this.OnFetchMyPublishedFailure(result.result.ToString());
            }
        }
    }

    #endregion

 
    public void UpdateMetadata(SpaceWorkID ID,out IRailSpaceWork workspace)
    {
        workspace = WeGameModManager._userSpaceHelper.OpenSpaceWork(ID);

        if (workspace!=null)
        {
            RailSpaceWorkUpdateOptions options = new RailSpaceWorkUpdateOptions();
            options.check_has_subscribed = true;
            options.with_my_vote = true;
            options.with_vote_detail = true;
            options.with_detail = true;
            workspace.SetUpdateOptions(options);

            RailResult result = workspace.AsyncUpdateMetadata("UpdateMetadata" + ID.id_.ToString());
            if (result == RailResult.kFailure)
            {
                Debug.Log("UpdateMetadata - Failed! Wegame returned error: " + result.ToString(), null);
                if (this.OnFetchMyPublishedFailure != null)
                {
                    AsyncUpdateMetadataResult errorResult = new AsyncUpdateMetadataResult();
                    errorResult.id = ID;
                    errorResult.user_data = "UpdateMetadata" + ID.id_.ToString();
                    errorResult.result = RailResult.kFailure;
                    this.OnUpdateMetadataFailure(errorResult);
                }
            }
        }
    }

    private void OnUpdateMetadataCallback(RAILEventID event_id, EventBase resultdata)
    {
        //WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventUserSpaceUpdateMetadataResult, OnUpdateMetadataCallback);

        if (event_id != RAILEventID.kRailEventUserSpaceUpdateMetadataResult || !(resultdata is AsyncUpdateMetadataResult))
            return;

        AsyncUpdateMetadataResult result = resultdata as AsyncUpdateMetadataResult;

        if (result.result == RailResult.kSuccess)
        {
            DebugManager.Log("UpdateMetadata - Success! ID=" + result.id.id_.ToString());
            if (this.OnUpdateMetadataSuccess != null)
            {
                this.OnUpdateMetadataSuccess(result);
            }
        }
        else
        {
            Debug.Log("UpdateMetadata - Failed! ID=" + result.id.id_.ToString(), null);
            if (this.OnUpdateMetadataFailure != null)
            {
                this.OnUpdateMetadataFailure(result);
            }
        }
    }

}

