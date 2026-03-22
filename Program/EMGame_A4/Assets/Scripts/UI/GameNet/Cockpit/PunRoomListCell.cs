using System.Collections;

using UnityEngine;
using UnityEngine.UI;

using Photon.Pun;
using Photon.Realtime;

namespace GameNet
{
    public class PunRoomListCell : MonoBehaviour
    {
        public Text _roomName;
        public Button _btnJoinRoom;

        public RoomInfo _roomInfo;

        void Awake()
        {
            _btnJoinRoom.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickJoinRoom);
        }

        public void Show(RoomInfo info)
        {
            this._roomInfo = info;
            _roomName.text = info.Name;
        }

        void OnClickJoinRoom()
        {

        }

    }
}