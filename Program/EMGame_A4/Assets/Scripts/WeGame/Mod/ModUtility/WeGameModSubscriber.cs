using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using rail;


public class WeGameModSubscriber
{
    public Action<AsyncSubscribeSpaceWorksResult> OnSuccess;
    public Action<AsyncSubscribeSpaceWorksResult> OnFailure;

    public WeGameModSubscriber()
    {
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceSubscribeResult, OnSubscribeCallback);
    }

    /// <summary>
    /// 订阅物品
    /// </summary>
    /// <param name="ID"></param>
    public void Subscribe(SpaceWorkID ID, bool subscribe)
    {
        List<SpaceWorkID> IDS = new List<SpaceWorkID>();
        IDS.Add(ID);
        RailResult result = WeGameModManager._userSpaceHelper.AsyncSubscribeSpaceWorks(IDS, subscribe, "Subscribe" + ID.id_.ToString());
        if(result == RailResult.kFailure)
        {
            Debug.Log("Subscribe - Failed! Wegame returned error: " + result.ToString(), null);
            if (this.OnFailure != null)
            {
                AsyncSubscribeSpaceWorksResult R = new AsyncSubscribeSpaceWorksResult();
                R.user_data = "Subscribe" + ID.id_.ToString();
                R.result = RailResult.kFailure;
                this.OnFailure(R);
            }
        }
    }

    /// <summary>
    ///  订阅 回调
    /// </summary>
    /// <param name="event_id"></param>
    /// <param name="resultdata"></param>
    private void OnSubscribeCallback(RAILEventID event_id, EventBase resultdata)
    {
        if (event_id != RAILEventID.kRailEventUserSpaceSubscribeResult || !(resultdata is AsyncSubscribeSpaceWorksResult))
            return;

        AsyncSubscribeSpaceWorksResult result = resultdata as AsyncSubscribeSpaceWorksResult;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("Subscribe - Success!");
            if (this.OnSuccess != null)
            {
                this.OnSuccess(result);
            }
        }
        else
        {
            Debug.Log("Subscribe - Failed! Wegame returned error: " + result.result.ToString(), null);
            if (this.OnFailure != null)
            {
                this.OnFailure(result);
            }
        }
    }
}

