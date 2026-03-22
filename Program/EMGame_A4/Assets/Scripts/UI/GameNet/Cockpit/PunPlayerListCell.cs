using System.Collections;

using UnityEngine;
using UnityEngine.UI;

using Photon.Pun;
using Photon.Realtime;
namespace GameNet
{
    public class PunPlayerListCell : MonoBehaviour
    {
        public Image _teamIcon;
        public RawImage _playerIcon;
        public Text _playerName;
        public Player _player;

        public void Show(Player player)
        {
            this._player = player;
            _playerName.text = player.NickName;
        }
    }
}