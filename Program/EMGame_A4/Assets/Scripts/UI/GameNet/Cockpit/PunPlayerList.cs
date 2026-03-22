using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using Photon.Realtime;

namespace GameNet
{
    public class PunPlayerList : MonoBehaviourPunCallbacks
    {
        public UIScrollViewLayoutGroup _players;
        public List<Player> _playersList;

        bool OnUpdatePlayerItem(int index, GameObject item)
        {
            if (index >= _playersList.Count)
                return false;
            Player player = _playersList[index];
            item.name = index.ToString();
            item.GetComponent<PunPlayerListCell>().Show(player);
            return true;
        }

        public void ResetPlayerList()
        {
            _playersList = new List<Player>();
            foreach (var p in PhotonNetwork.CurrentRoom.Players)
            {
                _playersList.Add(p.Value);
            }
            _players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnUpdatePlayerItem), _playersList.Count);
        }

        #region Photon Callbacks

        public override void OnJoinedRoom()
        {
#if UNITY_EDITOR
            Debug.Log("PunPlayerList:OnJoinedRoom()");
#endif
            ResetPlayerList();
        }

        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
#if UNITY_EDITOR
            Debug.Log("PunPlayerList:OnPlayerEnteredRoom()");
#endif
            ResetPlayerList();
        }

        public override void OnPlayerLeftRoom(Player otherPlayer)
        {
#if UNITY_EDITOR
            Debug.Log("PunPlayerList:OnPlayerLeftRoom()");
#endif
            ResetPlayerList();
        }

        #endregion
    }
}