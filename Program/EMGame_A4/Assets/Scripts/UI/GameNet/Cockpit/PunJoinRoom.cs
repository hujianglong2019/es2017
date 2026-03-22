using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;

namespace GameNet
{
    public class PunJoinRoom : MonoBehaviourPunCallbacks
    {
        public Button _btnLeaveRoom, _btnStartGame;
        public PunPlayerList _players;


        [Header("Room Options")]
        public int MaxPlayers = 4;
        public int PlayerTtl = 0;
        public int EmptyRoomTtl = 0;
        public string Plugins = "";
        public bool PublishUserId = true;
        public bool IsVisible = true;
        public bool IsOpen = true;
        //public bool CheckUserOnJoin = false;
        public bool CleanupCacheOnLeave = true;
        public bool DeleteNullProperties = false;

        void Awake()
        {
            _btnLeaveRoom.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickLeaveRoom);
            _btnStartGame.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickStartGame);
        }

        void OnClickLeaveRoom()
        {
            LeaveRoom();
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameNetJoinRoom, UIManager.CanvasType.normal);
        }

        void OnClickStartGame()
        {

        }

        public void Open(params object[] argument)
        {
            OnJoinedRoom();
            _players.ResetPlayerList();
        }

        #region Photon

        RoomOptions GetRoomOptions()
        {
            RoomOptions _roomOptions = new RoomOptions();

            _roomOptions.MaxPlayers = (byte)this.MaxPlayers;

            _roomOptions.IsOpen = this.IsOpen;

            _roomOptions.IsVisible = this.IsVisible;

            _roomOptions.EmptyRoomTtl = this.EmptyRoomTtl;

            _roomOptions.PlayerTtl = this.PlayerTtl;

            _roomOptions.PublishUserId = this.PublishUserId;

            _roomOptions.CleanupCacheOnLeave = this.CleanupCacheOnLeave;
            _roomOptions.DeleteNullProperties = this.DeleteNullProperties;

            _roomOptions.CustomRoomProperties = new ExitGames.Client.Photon.Hashtable() { { "C0", "Hello" } };
            _roomOptions.CustomRoomPropertiesForLobby = new string[] { "C0" };


            return _roomOptions;
        }

        public void CreateRoom()
        {
            this.CreateRoom("");
        }

        public void CreateRoom(string roomName, string lobbyName = "myLobby", LobbyType lobbyType = LobbyType.SqlLobby, string[] expectedUsers = null)
        {
#if UNITY_EDITOR
            Debug.Log("PunJoinRoom:CreateRoom roomName:" + roomName + " lobbyName:" + lobbyName + " lobbyType:" + lobbyType + " expectedUsers:" + (expectedUsers == null ? "null" : expectedUsers.ToStringFull()));
#endif
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);

            RoomOptions _roomOptions = this.GetRoomOptions();

#if UNITY_EDITOR
            Debug.Log("PunJoinRoom:Room options  <" + _roomOptions + ">");
#endif

            TypedLobby sqlLobby = new TypedLobby(lobbyName, lobbyType);
            bool _result = PhotonNetwork.CreateRoom(roomName, _roomOptions, sqlLobby, expectedUsers);
#if UNITY_EDITOR
            Debug.Log("PunJoinRoom:CreateRoom() -> " + _result);
#endif

        }

        public void LeaveRoom()
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            PhotonNetwork.LeaveRoom();
        }

        #endregion


        #region Photon Callbacks

        public override void OnCreateRoomFailed(short returnCode, string message)
        {
#if UNITY_EDITOR
            Debug.Log("PunJoinRoom:OnCreateRoomFailed(" + returnCode + "," + message + ")");
#endif
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameNetJoinRoom, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.GameNetCockpit, UIManager.CanvasType.normal);
        }

        public override void OnJoinedRoom()
        {
#if UNITY_EDITOR
            Debug.Log("PunJoinRoom:OnJoinedRoom()");
#endif
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }

        public override void OnLeftRoom()
        {
#if UNITY_EDITOR
            Debug.Log("PunJoinRoom:OnLeftRoom()");
#endif
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }
        #endregion
    }
}
