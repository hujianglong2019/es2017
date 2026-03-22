using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using rail;

public class WeGameModVoter
{
    public Action<AsyncVoteSpaceWorkResult> OnSuccess;
    public Action<string> OnFailure;

    public  WeGameModVoter()
    {
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventUserSpaceVoteSpaceWorkResult, OnVoteCallback);
    }

    /// <summary>
    /// Vote Mod
    /// </summary>
    /// <param name="inSteamMod"></param>
    /// <param name="inThumbsUp"></param>
    public void Vote(SpaceWorkID ID, EnumRailSpaceWorkVoteValue vlaue)
    {
        if (WeGameManager.Initialized)
        {
            RailResult result = WeGameModManager._userSpaceHelper.AsyncVoteSpaceWork(ID, vlaue, "");
            if(result == RailResult.kFailure)
            {
                if (this.OnFailure != null)
                {
                    this.OnFailure(result.ToString());
                }
            }
        }
    }

    /// <summary>
    /// VOTE »Øµ÷
    /// </summary>
    /// <param name="event_id"></param>
    /// <param name="resultdata"></param>
    private void OnVoteCallback(RAILEventID event_id, EventBase resultdata)
    {
        if (event_id != RAILEventID.kRailEventUserSpaceVoteSpaceWorkResult || !(resultdata is AsyncVoteSpaceWorkResult))
            return;

        AsyncVoteSpaceWorkResult result = resultdata as AsyncVoteSpaceWorkResult;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("Vote - Success!");
            if (this.OnSuccess != null)
            {
                this.OnSuccess(result);
            }
        }
        else
        {
            Debug.Log("Vote - Failed! Wegame returned error: " + result.result.ToString(), null);
            if (this.OnFailure != null)
            {
                this.OnFailure(result.result.ToString());
            }
        }
    }

}

