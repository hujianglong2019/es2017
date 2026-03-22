using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using Photon.Pun;
using Photon.Realtime;

namespace GameNet
{
    public class PunCockpit : MonoBehaviourPunCallbacks
    {
        public Button _btnClose, _btnCreateRoom;
        public PunRoomList _rooms;



        [Header("Photon Settings")]
        /// <summary>
        /// The game version override. This is one way to let the user define the gameversion, and set it properly right after we call connect to override the server settings
        /// Check ConnectAndJoinRandom.cs for another example of gameversion overriding
        /// </summary>
        public string GameVersionOverride = String.Empty;


        public string UserId { get; set; }
        public string NickName { get; set; }

        void Awake()
        {
            _btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickClose);
            _btnCreateRoom.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCreateRoom);
        }

        void OnClickClose()
        {
            DisConnect();
        }

        void OnClickCreateRoom()
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameNetCockpit, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.GameNetJoinRoom, UIManager.CanvasType.normal);
        }

        #region Photon


        public void Connect()
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);

            PhotonNetwork.AuthValues = new AuthenticationValues();
            PhotonNetwork.AuthValues.UserId = this.UserId;
            PhotonNetwork.NickName = this.NickName;

            PhotonNetwork.ConnectUsingSettings();
            if (GameVersionOverride != string.Empty)
            {
                PhotonNetwork.GameVersion = GameVersionOverride;
            }
        }

        public void DisConnect()
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            PhotonNetwork.Disconnect();
        }

        #endregion

        #region Photon Callbacks

        public override void OnConnected()
        {
#if UNITY_EDITOR
            Debug.Log("PunCockpit:OnConnected()");
#endif
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }

        public override void OnDisconnected(DisconnectCause cause)
        {
#if UNITY_EDITOR
            Debug.Log("PunCockpit:OnDisconnected(" + cause + ")");
#endif
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameNetCockpit, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginMode, UIManager.CanvasType.normal);
        }

        public override void OnConnectedToMaster()
        {
            DebugManager.Log("PunCockpit:OnConnectedToMaster()");

            PhotonNetwork.JoinRandomRoom();
        }


        /// <summary>
        /// Called when a JoinRandom() call failed. The parameter provides ErrorCode and message.
        /// </summary>
        /// <remarks>
        /// Most likely all rooms are full or no rooms are available. <br/>
        /// </remarks>
        public override void OnJoinRandomFailed(short returnCode, string message)
        {
            DebugManager.Log("PunCockpit:OnJoinRandomFailed() and CreateRoom");
            PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 8 });
        }


        /// <summary>
		/// Called when entering a room (by creating or joining it). Called on all clients (including the Master Client).
		/// </summary>
		/// <remarks>
		/// This method is commonly used to instantiate player characters.
		/// If a match has to be started "actively", you can call an [PunRPC](@ref PhotonView.RPC) triggered by a user's button-press or a timer.
		///
		/// When this is called, you can usually already access the existing players in the room via PhotonNetwork.PlayerList.
		/// Also, all custom properties should be already available as Room.customProperties. Check Room..PlayerCount to find out if
		/// enough players are in the room to start playing.
		/// </remarks>
		public override void OnJoinedRoom()
        {
            DebugManager.Log("PunCockpit:OnJoinedRooms()");

          UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameNetCockpit, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.GameNetJoinRoom, UIManager.CanvasType.normal);
        }

        #endregion

        public void Open(params object[] argument)
        {
            if(SteamManager.Initialized)
            {
                this.UserId = SteamManager.Instance._userId.ToString();
                this.NickName = SteamManager.Instance._userName.ToString();
            } 

            Connect();
        }
    }
}



