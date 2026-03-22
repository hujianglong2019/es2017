using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GameNet 
{
    public class MobaGamePun : MonoBehaviourPunCallbacks
    {
        public string userID;
        public string nickName;
        public int myTeamIndex;
        public MobaGame _mobaGame;

        public override void OnEnable()
        {
            base.OnEnable();
        }

        private void Start()
        {
            Connect();
        }

        #region Photon

        public void Connect()
        {
            //UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            PhotonNetwork.AuthValues = new AuthenticationValues();
            PhotonNetwork.AuthValues.UserId = this.userID;
            PhotonNetwork.NickName = this.nickName;
            PhotonNetwork.ConnectUsingSettings();
        }

        public void DisConnect()
        {
            //UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            PhotonNetwork.Disconnect();
        }

        [PunRPC]
        public void StartGame()
        {
            _mobaGame.StartGame_Test(_mobaGame._mobaGameData, myTeamIndex);

            Hashtable playerProp = new Hashtable();
            playerProp["MobaGame_PlayerTeamIndex"] = this.myTeamIndex;
            PhotonNetwork.LocalPlayer.SetCustomProperties(playerProp);
        }

        #endregion

        #region Photon Callbacks

        public override void OnConnected()
        {
#if UNITY_EDITOR
            Debug.Log("MobaGamePun:OnConnected()");
#endif
            //UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }

        public override void OnDisconnected(DisconnectCause cause)
        {
#if UNITY_EDITOR
            Debug.Log("MobaGamePun:OnDisconnected(" + cause + ")");
#endif
            //UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }

        public override void OnConnectedToMaster()
        {
#if UNITY_EDITOR
            Debug.Log("MobaGamePun:OnConnectedToMaster()");
#endif
            PhotonNetwork.JoinRandomRoom();
        }

        public override void OnJoinRandomFailed(short returnCode, string message)
        {
#if UNITY_EDITOR
            Debug.Log("MobaGamePun:OnJoinRandomFailed() and CreateRoom");
#endif
            PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 8 });
        }

		public override void OnJoinedRoom()
        {
#if UNITY_EDITOR
            Debug.Log("MobaGamePun:OnJoinedRoom()");
#endif

            if (PhotonNetwork.CurrentRoom.Players.Count == 2)
            {
                this.photonView.RPC("StartGame", RpcTarget.All);
            }
        }

        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
#if UNITY_EDITOR
            Debug.Log("MobaGamePun:OnPlayerEnteredRoom()");
#endif
        }

        public override void OnPlayerLeftRoom(Player otherPlayer)
        {
#if UNITY_EDITOR
            Debug.Log("MobaGamePun:OnPlayerLeftRoom()");
#endif
        }

        public override void OnPlayerPropertiesUpdate(Player target, Hashtable changedProps)
        {
            if (changedProps.ContainsKey("MobaTickCount"))
            {
                Debug.Log("MobaTickCount : " + changedProps["MobaTickCount"]);
            }
            else if (_mobaGame.GetCoreGame()!=null)
            {
                string MobaGame_EventID = "MobaGame_EventID" + _mobaGame.GetCoreGame()._tickCount.ToString();
                if(changedProps.ContainsKey(MobaGame_EventID))
                {
                    int[] choosed = changedProps[MobaGame_EventID] as int[];
                    _mobaGame.EventController.HandleEvent(choosed);
                }
            }
        }

        #endregion
    }
}
