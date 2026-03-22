// Copyright (C) 2020, Entropy Game Global Limited.
// All rights reserved.

#if !DISABLERAILAPI
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public delegate void RailEventCallBackFunction(rail.RAILEventID event_id,
        global::System.IntPtr data);
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void RailWarningMessageCallbackFunction(int level, string msg);
public delegate void RailEventCallBackHandler(rail.RAILEventID event_id, rail.EventBase data);
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void RailCaptureVoiceCallback(rail.EnumRailVoiceCaptureFormat fmt,
        bool is_last_package,
        global::System.IntPtr encoded_buffer,
        uint encoded_length);

// Define MonoPInvokeCallbackAttribute for IL2CPP compile mode in Unity.
internal class MonoPInvokeCallbackAttribute : Attribute {
    public MonoPInvokeCallbackAttribute(Type type) { }
}

namespace rail {
public class RailCallBackHelper {
    private static volatile RailCallBackHelper instance_;
    static readonly object locker_ = new object();
    static Dictionary<RAILEventID, RailEventCallBackHandler> eventHandlers_ =
        new Dictionary<RAILEventID, RailEventCallBackHandler>();
    static RailEventCallBackFunction delegate_ =
        new RailEventCallBackFunction(RailCallBackHelper.OnRailCallBack);

    private RailCallBackHelper() {}

    public static RailCallBackHelper Instance {
        get {
            if (instance_ == null) {
                lock(locker_) {
                    if (instance_ == null) {
                        instance_ = new RailCallBackHelper();
                    }
                }
            }
            return instance_;
        }
    }

    public void RegisterCallback(RAILEventID event_id, RailEventCallBackHandler handler) {
        lock(locker_) {
            if (eventHandlers_.ContainsKey(event_id)) {
                eventHandlers_[event_id] += handler;
            } else {
                eventHandlers_.Add(event_id, handler);
                RAIL_API_PINVOKE.CSharpRailRegisterEvent((int)event_id, delegate_);
            }
        }
    }

    public void UnregisterCallback(RAILEventID event_id, RailEventCallBackHandler handler) {
        lock(locker_) {
            if (eventHandlers_.ContainsKey(event_id)) {
                eventHandlers_[event_id] -= handler;
                if (eventHandlers_[event_id] == null) {
                    RAIL_API_PINVOKE.CSharpRailUnRegisterEvent((int)event_id, delegate_);
                    eventHandlers_.Remove(event_id);
                }
            }
        }
    }

    public void UnregisterCallback(RAILEventID event_id) {
        lock(locker_) {
            RAIL_API_PINVOKE.CSharpRailUnRegisterEvent((int)event_id, delegate_);
            if (eventHandlers_[event_id] != null) {
                eventHandlers_.Remove(event_id);
            }
        }
    }

    public void UnregisterAllCallback() {
        lock(locker_) {
            RAIL_API_PINVOKE.CSharpRailUnRegisterAllEvent();
            eventHandlers_.Clear();
        }
    }

    [MonoPInvokeCallback(typeof(RailEventCallBackFunction))]
    static public void OnRailCallBack(RAILEventID event_id, global::System.IntPtr data) {
        RailEventCallBackHandler handler = eventHandlers_[event_id];
        if (handler != null) {
            switch(event_id) {
            default:
                break;
            case RAILEventID.kRailPlatformNotifyEventJoinGameByGameServer: {
                RailPlatformNotifyEventJoinGameByGameServer result = new
                RailPlatformNotifyEventJoinGameByGameServer();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerGetMetadataResult: {
                GetGameServerMetadataResult result = new GetGameServerMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventNetworkCreateSessionFailed: {
                CreateSessionFailed result = new CreateSessionFailed();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerRemoveFavoriteGameServer: {
                AsyncRemoveFavoriteGameServerResult result = new
                AsyncRemoveFavoriteGameServerResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGameCoinPurchaseCoinsResult: {
                RailInGameCoinPurchaseCoinsResponse result = new
                RailInGameCoinPurchaseCoinsResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventNetworkCreateRawSessionFailed: {
                NetworkCreateRawSessionFailed result = new NetworkCreateRawSessionFailed();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersInviteJoinGameResult: {
                RailUsersInviteJoinGameResult result = new RailUsersInviteJoinGameResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserReloadResult: {
                ReloadBrowserResult result = new ReloadBrowserResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerGetSessionTicket: {
                AsyncAcquireGameServerSessionTicketResponse result = new
                AsyncAcquireGameServerSessionTicketResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserStateChanged: {
                BrowserRenderStateChanged result = new BrowserRenderStateChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceRemoveSpaceWorkResult: {
                AsyncRemoveSpaceWorkResult result = new AsyncRemoveSpaceWorkResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventScreenshotTakeScreenshotRequest: {
                ScreenshotRequestInfo result = new ScreenshotRequestInfo();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventSessionTicketAuthSessionTicket: {
                StartSessionWithPlayerResponse result = new StartSessionWithPlayerResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStatsPlayerStatsStored: {
                PlayerStatsStored result = new PlayerStatsStored();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGamePurchaseAllProductsInfoReceived: {
                RailInGamePurchaseRequestAllProductsResponse result = new
                RailInGamePurchaseRequestAllProductsResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAppQuerySubscribeWishPlayStateResult: {
                QuerySubscribeWishPlayStateResult result = new
                QuerySubscribeWishPlayStateResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventSessionTicketGetSessionTicket: {
                AcquireSessionTicketResponse result = new AcquireSessionTicketResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerAddFavoriteGameServer: {
                AsyncAddFavoriteGameServerResult result = new
                AsyncAddFavoriteGameServerResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelAddUsersResult: {
                VoiceChannelAddUsersResult result = new VoiceChannelAddUsersResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventScreenshotPublishScreenshotFinished: {
                PublishScreenshotResult result = new PublishScreenshotResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventQueryPlayerBannedStatus: {
                QueryPlayerBannedStatus result = new QueryPlayerBannedStatus();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsSplitToFinished: {
                SplitAssetsToFinished result = new SplitAssetsToFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserCreateResult: {
                CreateBrowserResult result = new CreateBrowserResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsSetMetadataResult: {
                RailFriendsSetMetadataResult result = new RailFriendsSetMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageAsyncDeleteStreamFileResult: {
                AsyncDeleteStreamFileResult result = new AsyncDeleteStreamFileResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersGetUsersInfo: {
                RailUsersInfoData result = new RailUsersInfoData();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerPlayerListResult: {
                GetGameServerPlayerListResult result = new GetGameServerPlayerListResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcRefundChanged: {
                DlcRefundChanged result = new DlcRefundChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventIMEHelperTextInputCompositionStateChanged: {
                RailIMEHelperTextInputCompositionState result = new
                RailIMEHelperTextInputCompositionState();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsAssetsChanged: {
                RailAssetsChanged result = new RailAssetsChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsUpdateAssetPropertyFinished: {
                UpdateAssetsPropertyFinished result = new UpdateAssetsPropertyFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceSyncResult: {
                SyncSpaceWorkResult result = new SyncSpaceWorkResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcQueryIsOwnedDlcsResult: {
                QueryIsOwnedDlcsResult result = new QueryIsOwnedDlcsResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomNotifyRoomDataReceived: {
                RoomDataReceived result = new RoomDataReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomNotifyRoomGameServerChanged: {
                NotifyRoomGameServerChange result = new NotifyRoomGameServerChange();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventLeaderboardEntryReceived: {
                LeaderboardEntryReceived result = new LeaderboardEntryReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsFriendsListChanged: {
                RailFriendsListChanged result = new RailFriendsListChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsClearMetadataResult: {
                RailFriendsClearMetadataResult result = new RailFriendsClearMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomGetAllDataResult: {
                GetAllRoomDataResult result = new GetAllRoomDataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventSmallObjectServiceDownloadResult: {
                RailSmallObjectDownloadResult result = new RailSmallObjectDownloadResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomClearRoomMetadataResult: {
                ClearRoomMetadataResult result = new ClearRoomMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceDownloadResult: {
                UserSpaceDownloadResult result = new UserSpaceDownloadResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventHttpSessionResponseResult: {
                RailHttpSessionResponse result = new RailHttpSessionResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcUninstallFinished: {
                DlcUninstallFinished result = new DlcUninstallFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventSystemStateChanged: {
                RailSystemStateChanged result = new RailSystemStateChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUtilsGetImageDataResult: {
                RailGetImageDataResult result = new RailGetImageDataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGroupChatOpenGroupChatResult: {
                RailOpenGroupChatResult result = new RailOpenGroupChatResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageShareToSpaceWorkResult: {
                ShareStorageToSpaceWorkResult result = new ShareStorageToSpaceWorkResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceGetMySubscribedWorksResult: {
                AsyncGetMySubscribedWorksResult result = new AsyncGetMySubscribedWorksResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersShowChatWindowWithFriendResult: {
                RailShowChatWindowWithFriendResult result = new
                RailShowChatWindowWithFriendResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserTitleChanged: {
                BrowserRenderTitleChanged result = new BrowserRenderTitleChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageAsyncReadStreamFileResult: {
                AsyncReadStreamFileResult result = new AsyncReadStreamFileResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomSetNewRoomOwnerResult: {
                SetNewRoomOwnerResult result = new SetNewRoomOwnerResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomGetRoomListResult: {
                GetRoomListResult result = new GetRoomListResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomSetRoomTagResult: {
                SetRoomTagResult result = new SetRoomTagResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventPlayerAntiAddictionGameOnlineTimeChanged: {
                RailAntiAddictionGameOnlineTimeChanged result = new
                RailAntiAddictionGameOnlineTimeChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelDataCaptured: {
                VoiceDataCapturedEvent result = new VoiceDataCapturedEvent();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomOpenRoomResult: {
                OpenRoomResult result = new OpenRoomResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGameStorePurchasePayWindowClosed: {
                RailInGameStorePurchasePayWindowClosed result = new
                RailInGameStorePurchasePayWindowClosed();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventLeaderboardUploaded: {
                LeaderboardUploaded result = new LeaderboardUploaded();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGroupChatQueryGroupsInfoResult: {
                RailQueryGroupsInfoResult result = new RailQueryGroupsInfoResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelLeaveResult: {
                LeaveVoiceChannelResult result = new LeaveVoiceChannelResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventPlayerGetAuthenticateURL: {
                GetAuthenticateURLResult result = new GetAuthenticateURLResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomGetRoomMembersResult: {
                GetRoomMembersResult result = new GetRoomMembersResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsCompleteConsumeFinished: {
                CompleteConsumeAssetsFinished result = new CompleteConsumeAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStatsPlayerStatsReceived: {
                PlayerStatsReceived result = new PlayerStatsReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelPushToTalkKeyChangedEvent: {
                VoiceChannelPushToTalkKeyChangedEvent result = new
                VoiceChannelPushToTalkKeyChangedEvent();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsGetMetadataResult: {
                RailFriendsGetMetadataResult result = new RailFriendsGetMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomGetMemberMetadataResult: {
                GetMemberMetadataResult result = new GetMemberMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceRateSpaceWorkResult: {
                AsyncRateSpaceWorkResult result = new AsyncRateSpaceWorkResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsCompleteConsumeByExchangeAssetsToFinished: {
                CompleteConsumeByExchangeAssetsToFinished result = new
                CompleteConsumeByExchangeAssetsToFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersRespondInvitation: {
                RailUsersRespondInvitation result = new RailUsersRespondInvitation();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceSearchSpaceWorkResult: {
                AsyncSearchSpaceWorksResult result = new AsyncSearchSpaceWorksResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStatsGlobalStatsReceived: {
                GlobalStatsRequestReceived result = new GlobalStatsRequestReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsExchangeAssetsToFinished: {
                ExchangeAssetsToFinished result = new ExchangeAssetsToFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceVoteSpaceWorkResult: {
                AsyncVoteSpaceWorkResult result = new AsyncVoteSpaceWorkResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStatsNumOfPlayerReceived: {
                NumberOfPlayerReceived result = new NumberOfPlayerReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelUsersSpeakingStateChangedEvent: {
                VoiceChannelUsersSpeakingStateChangedEvent result = new
                VoiceChannelUsersSpeakingStateChangedEvent();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsGetInviteCommandLine: {
                RailFriendsGetInviteCommandLine result = new RailFriendsGetInviteCommandLine();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserNavigeteResult: {
                BrowserRenderNavigateResult result = new BrowserRenderNavigateResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcOwnershipChanged: {
                DlcOwnershipChanged result = new DlcOwnershipChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageQueryQuotaResult: {
                AsyncQueryQuotaResult result = new AsyncQueryQuotaResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomCreated: {
                CreateRoomResult result = new CreateRoomResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomLeaveRoomResult: {
                LeaveRoomResult result = new LeaveRoomResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAchievementPlayerAchievementReceived: {
                PlayerAchievementReceived result = new PlayerAchievementReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserJavascriptEvent: {
                JavascriptEventResult result = new JavascriptEventResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerListResult: {
                GetGameServerListResult result = new GetGameServerListResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsStartConsumeFinished: {
                StartConsumeAssetsFinished result = new StartConsumeAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGamePurchaseFinishOrderResult: {
                RailInGamePurchaseFinishOrderResponse result = new
                RailInGamePurchaseFinishOrderResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelJoinedResult: {
                JoinVoiceChannelResult result = new JoinVoiceChannelResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventPlayerGetPlayerMetadataResult: {
                RailGetPlayerMetadataResult result = new RailGetPlayerMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsUpdateConsumeFinished: {
                UpdateConsumeAssetsFinished result = new UpdateConsumeAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceUpdateMetadataResult: {
                AsyncUpdateMetadataResult result = new AsyncUpdateMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsOnlineStateChanged: {
                RailFriendsOnlineStateChanged result = new RailFriendsOnlineStateChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersInviteUsersResult: {
                RailUsersInviteUsersResult result = new RailUsersInviteUsersResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceDownloadProgress: {
                UserSpaceDownloadProgress result = new UserSpaceDownloadProgress();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerSetMetadataResult: {
                SetGameServerMetadataResult result = new SetGameServerMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventTextInputShowTextInputWindowResult: {
                RailTextInputResult result = new RailTextInputResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomNotifyMetadataChanged: {
                NotifyMetadataChange result = new NotifyMetadataChange();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventIMEHelperTextInputSelectedResult: {
                RailIMEHelperTextInputSelectedResult result = new
                RailIMEHelperTextInputSelectedResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventNetworkCreateRawSessionRequest: {
                NetworkCreateRawSessionRequest result = new NetworkCreateRawSessionRequest();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomSetMemberMetadataResult: {
                SetMemberMetadataResult result = new SetMemberMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGameStorePurchasePayWindowDisplayed: {
                RailInGameStorePurchasePayWindowDisplayed result = new
                RailInGameStorePurchasePayWindowDisplayed();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersShowUserHomepageWindowResult: {
                RailShowUserHomepageWindowResult result = new
                RailShowUserHomepageWindowResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomSetRoomMaxMemberResult: {
                SetRoomMaxMemberResult result = new SetRoomMaxMemberResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGameCoinRequestCoinInfoResult: {
                RailInGameCoinRequestCoinInfoResponse result = new
                RailInGameCoinRequestCoinInfoResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGamePurchasePurchaseProductsToAssetsResult: {
                RailInGamePurchasePurchaseProductsToAssetsResponse result = new
                RailInGamePurchasePurchaseProductsToAssetsResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventShowFloatingNotifyWindow: {
                ShowNotifyWindow result = new ShowNotifyWindow();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomGetRoomMetadataResult: {
                GetRoomMetadataResult result = new GetRoomMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventScreenshotTakeScreenshotFinished: {
                TakeScreenshotResult result = new TakeScreenshotResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcCheckAllDlcsStateReadyResult: {
                CheckAllDlcsStateReadyResult result = new CheckAllDlcsStateReadyResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGameStorePurchasePaymentResult: {
                RailInGameStorePurchaseResult result = new RailInGameStorePurchaseResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerRegisterToServerListResult: {
                GameServerRegisterToServerListResult result = new
                GameServerRegisterToServerListResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsQueryPlayedWithFriendsTimeResult: {
                RailFriendsQueryPlayedWithFriendsTimeResult result = new
                RailFriendsQueryPlayedWithFriendsTimeResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerAuthSessionTicket: {
                GameServerStartSessionWithPlayerResponse result = new
                GameServerStartSessionWithPlayerResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomJoinRoomResult: {
                JoinRoomResult result = new JoinRoomResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomNotifyMemberkicked: {
                NotifyRoomMemberKicked result = new NotifyRoomMemberKicked();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsMergeFinished: {
                MergeAssetsFinished result = new MergeAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomGetRoomTagResult: {
                GetRoomTagResult result = new GetRoomTagResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsAddFriendResult: {
                RailFriendsAddFriendResult result = new RailFriendsAddFriendResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelMemberChangedEvent: {
                VoiceChannelMemeberChangedEvent result = new VoiceChannelMemeberChangedEvent();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageAsyncListStreamFileResult: {
                AsyncListFileResult result = new AsyncListFileResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsGetFriendPlayedGamesResult: {
                RailFriendsQueryFriendPlayedGamesResult result = new
                RailFriendsQueryFriendPlayedGamesResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGamePurchaseAllPurchasableProductsInfoReceived: {
                RailInGamePurchaseRequestAllPurchasableProductsResponse result = new
                RailInGamePurchaseRequestAllPurchasableProductsResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsExchangeAssetsFinished: {
                ExchangeAssetsFinished result = new ExchangeAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserPaint: {
                BrowserNeedsPaintRequest result = new BrowserNeedsPaintRequest();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomNotifyRoomDestroyed: {
                NotifyRoomDestroy result = new NotifyRoomDestroy();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceGetMyFavoritesWorksResult: {
                AsyncGetMyFavoritesWorksResult result = new AsyncGetMyFavoritesWorksResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageAsyncWriteFileResult: {
                AsyncWriteFileResult result = new AsyncWriteFileResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsDirectConsumeFinished: {
                DirectConsumeAssetsFinished result = new DirectConsumeAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelCreateResult: {
                CreateVoiceChannelResult result = new CreateVoiceChannelResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelSpeakingUsersChangedEvent: {
                VoiceChannelSpeakingUsersChangedEvent result = new
                VoiceChannelSpeakingUsersChangedEvent();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceModifyFavoritesWorksResult: {
                AsyncModifyFavoritesWorksResult result = new AsyncModifyFavoritesWorksResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersGetUserLimitsResult: {
                RailUsersGetUserLimitsResult result = new RailUsersGetUserLimitsResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailPlatformNotifyEventJoinGameByRoom: {
                RailPlatformNotifyEventJoinGameByRoom result = new
                RailPlatformNotifyEventJoinGameByRoom();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventPlayerGetGamePurchaseKey: {
                PlayerGetGamePurchaseKeyResult result = new PlayerGetGamePurchaseKeyResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventZoneServerSwitchPlayerSelectedZoneResult: {
                RailSwitchPlayerSelectedZoneResult result = new
                RailSwitchPlayerSelectedZoneResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageAsyncReadFileResult: {
                AsyncReadFileResult result = new AsyncReadFileResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserDamageRectPaint: {
                BrowserDamageRectNeedsPaintRequest result = new
                BrowserDamageRectNeedsPaintRequest();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcInstallStartResult: {
                DlcInstallStartResult result = new DlcInstallStartResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersCancelInviteResult: {
                RailUsersCancelInviteResult result = new RailUsersCancelInviteResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFinalize: {
                RailFinalize result = new RailFinalize();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomKickOffMemberResult: {
                KickOffMemberResult result = new KickOffMemberResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventShowFloatingWindow: {
                ShowFloatingWindowResult result = new ShowFloatingWindowResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomNotifyRoomOwnerChanged: {
                NotifyRoomOwnerChange result = new NotifyRoomOwnerChange();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageAsyncRenameStreamFileResult: {
                AsyncRenameStreamFileResult result = new AsyncRenameStreamFileResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelInviteEvent: {
                VoiceChannelInviteEvent result = new VoiceChannelInviteEvent();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsReportPlayedWithUserListResult: {
                RailFriendsReportPlayedWithUserListResult result = new
                RailFriendsReportPlayedWithUserListResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventStorageAsyncWriteStreamFileResult: {
                AsyncWriteStreamFileResult result = new AsyncWriteStreamFileResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAchievementGlobalAchievementReceived: {
                GlobalAchievementReceived result = new GlobalAchievementReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult: {
                AsyncQuerySpaceWorksResult result = new AsyncQuerySpaceWorksResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersGetInviteDetailResult: {
                RailUsersGetInviteDetailResult result = new RailUsersGetInviteDetailResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcInstallStart: {
                DlcInstallStart result = new DlcInstallStart();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerCreated: {
                CreateGameServerResult result = new CreateGameServerResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUtilsGameSettingMetadataChanged: {
                RailGameSettingMetadataChanged result = new RailGameSettingMetadataChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventSmallObjectServiceQueryObjectStateResult: {
                RailSmallObjectStateQueryResult result = new RailSmallObjectStateQueryResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventVoiceChannelRemoveUsersResult: {
                VoiceChannelRemoveUsersResult result = new VoiceChannelRemoveUsersResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAchievementPlayerAchievementStored: {
                PlayerAchievementStored result = new PlayerAchievementStored();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsQueryPlayedWithFriendsGamesResult: {
                RailFriendsQueryPlayedWithFriendsGamesResult result = new
                RailFriendsQueryPlayedWithFriendsGamesResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsSplitFinished: {
                SplitAssetsFinished result = new SplitAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventLeaderboardReceived: {
                LeaderboardReceived result = new LeaderboardReceived();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserTryNavigateNewPageRequest: {
                BrowserTryNavigateNewPageRequest result = new
                BrowserTryNavigateNewPageRequest();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomGetUserRoomListResult: {
                GetUserRoomListResult result = new GetUserRoomListResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsMetadataChanged: {
                RailFriendsMetadataChanged result = new RailFriendsMetadataChanged();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventLeaderboardAttachSpaceWork: {
                LeaderboardAttachSpaceWork result = new LeaderboardAttachSpaceWork();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventLeaderboardAsyncCreated: {
                LeaderboardCreated result = new LeaderboardCreated();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventFriendsQueryPlayedWithFriendsListResult: {
                RailFriendsQueryPlayedWithFriendsListResult result = new
                RailFriendsQueryPlayedWithFriendsListResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUsersNotifyInviter: {
                RailUsersNotifyInviter result = new RailUsersNotifyInviter();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcInstallProgress: {
                DlcInstallProgress result = new DlcInstallProgress();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailPlatformNotifyEventJoinGameByUser: {
                RailPlatformNotifyEventJoinGameByUser result = new
                RailPlatformNotifyEventJoinGameByUser();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventDlcInstallFinished: {
                DlcInstallFinished result = new DlcInstallFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventNetworkCreateSessionRequest: {
                CreateSessionRequest result = new CreateSessionRequest();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventBrowserCloseResult: {
                CloseBrowserResult result = new CloseBrowserResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomSetRoomMetadataResult: {
                SetRoomMetadataResult result = new SetRoomMetadataResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventGameServerFavoriteGameServers: {
                AsyncGetFavoriteGameServersResult result = new
                AsyncGetFavoriteGameServersResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventPlayerGetEncryptedGameTicketResult: {
                RailGetEncryptedGameTicketResult result = new
                RailGetEncryptedGameTicketResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventInGamePurchasePurchaseProductsResult: {
                RailInGamePurchasePurchaseProductsResponse result = new
                RailInGamePurchasePurchaseProductsResponse();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomNotifyMemberChanged: {
                NotifyRoomMemberChange result = new NotifyRoomMemberChange();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventUserSpaceSubscribeResult: {
                AsyncSubscribeSpaceWorksResult result = new AsyncSubscribeSpaceWorksResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsMergeToFinished: {
                MergeAssetsToFinished result = new MergeAssetsToFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventRoomSetRoomTypeResult: {
                SetRoomTypeResult result = new SetRoomTypeResult();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            case RAILEventID.kRailEventAssetsRequestAllAssetsFinished: {
                RequestAllAssetsFinished result = new RequestAllAssetsFinished();
                RailConverter.Cpp2Csharp(data, result);
                handler.Invoke(event_id, result);
                break;
            }
            }
        }
    }
}
}
#endif // !DISABLERAILAPI
