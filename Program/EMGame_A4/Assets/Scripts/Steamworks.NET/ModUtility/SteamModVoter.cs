using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

 
public class SteamModVoter
{
    public Action<ulong, bool> OnVoteSuccessful;
    public Action<ulong, bool, bool, bool> OnGetVoteSuccessful;
    private CallResult<SetUserItemVoteResult_t> _setUserItemVote;
    private CallResult<GetUserItemVoteResult_t> _getUserItemVote;


    /// <summary>
    /// Vote Mod
    /// </summary>
    /// <param name="inSteamMod"></param>
    /// <param name="inThumbsUp"></param>
    public void VoteMod(ModSteam inSteamMod, bool inThumbsUp)
    {
        if (SteamManager.Initialized)
        {
            this._setUserItemVote = CallResult<SetUserItemVoteResult_t>.Create(null);
            SteamAPICall_t hAPICall = SteamUGC.SetUserItemVote(inSteamMod.ModDetails.m_nPublishedFileId, inThumbsUp);
            this._setUserItemVote.Set(hAPICall, new CallResult<SetUserItemVoteResult_t>.APIDispatchDelegate(this.OnSetUserItemVote));
        }
        else
        {
            Debug.LogWarning("SteamModVoter::SetUserVote - Failed to vote for mod", null);
        }
    }

    /// <summary>
    /// 获取投票 信息
    /// </summary>
    /// <param name="inSteamMod"></param>
    public void GetModVote(ModSteam inSteamMod)
    {
        if (SteamManager.Initialized)
        {
            this._getUserItemVote = CallResult<GetUserItemVoteResult_t>.Create(new CallResult<GetUserItemVoteResult_t>.APIDispatchDelegate(this.OnGetUserItemVote));
            SteamAPICall_t userItemVote = SteamUGC.GetUserItemVote(inSteamMod.ModDetails.m_nPublishedFileId);
            this._getUserItemVote.Set(userItemVote, new CallResult<GetUserItemVoteResult_t>.APIDispatchDelegate(this.OnGetUserItemVote));
        }
        else
        {
            Debug.LogWarning("SteamModVoter::GetUserVote - Failed to get vote for mod", null);
        }
    }

    /// <summary>
    /// Vote Mod 回调
    /// </summary>
    /// <param name="callback"></param>
    /// <param name="IOFailure"></param>
    private void OnSetUserItemVote(SetUserItemVoteResult_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.LogWarning("SteamModVoter::SetUserVote - Failed to vote for mod", null);
        }
        else
        {
            if (this.OnVoteSuccessful != null)
            {
                this.OnVoteSuccessful(callback.m_nPublishedFileId.m_PublishedFileId, callback.m_bVoteUp);
            }
        }
    }


    /// <summary>
    ///  获取投票信息 回调
    /// </summary>
    /// <param name="callback"></param>
    /// <param name="IOFailure"></param>
    private void OnGetUserItemVote(GetUserItemVoteResult_t callback, bool IOFailure)
    {
        if (callback.m_eResult != EResult.k_EResultOK || IOFailure)
        {
            Debug.LogWarning("SteamModVoter::GetUserVote - Failed to get vote for mod", null);
        }
        else
        {
            if (this.OnGetVoteSuccessful != null)
            {
                this.OnGetVoteSuccessful(callback.m_nPublishedFileId.m_PublishedFileId, callback.m_bVotedDown, callback.m_bVotedUp, callback.m_bVoteSkipped);
            }
        }
    }
}
 
