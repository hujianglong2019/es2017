using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using Photon.Realtime;

namespace GameNet
{
    public class PunRoomList : MonoBehaviourPunCallbacks
    {
        public UIScrollViewLayoutGroup _rooms;
        public List<RoomInfo> _roomInfoList;

        bool OnUpdateRoomItem(int index, GameObject item)
        {
            if (index >= _roomInfoList.Count)
                return false;
            RoomInfo roomInfo = _roomInfoList[index];
            item.name = index.ToString();
            item.GetComponent<PunRoomListCell>().Show(roomInfo);
            return true;
        }

        //public void GetRoomList()
        //{
        //    ResetList();


        //    TypedLobby sqlLobby = new TypedLobby(LobbyNameInputField.text, LobbyType.SqlLobby);

        //    Debug.Log("Cockpit: GetCustomRoomList() matchmaking against '" + LobbyNameInputField.text + "' SqlLobby using query :  " + SqlQueryInputField.text);

        //    PhotonNetwork.GetCustomRoomList(sqlLobby, SqlQueryInputField.text); //"C0 = 'Hello'"

        //    ContentFeedback.text = "looking for Rooms in Lobby '" + LobbyNameInputField.text + "' Matching: '" + SqlQueryInputField.text;
        //}

        //public void ResetRooms()
        //{
        //    PhotonNetwork.GetCustomRoomList()
        //}

        #region Photon Callbacks
        public override void OnRoomListUpdate(List<RoomInfo> roomList)
        {
            _roomInfoList = roomList;
            _rooms.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnUpdateRoomItem), _roomInfoList.Count);
        }
        #endregion
    }
}