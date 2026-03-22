using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

 
public class CSUIPlayerAlility : MonoBehaviour  {

    public Text _nickname;
    public UITeamMemberItemAttribute _attribute;

    public UIMultilayerTag _style;
    public UIMultilayerTag _position;
    public UIStatusProgress _status;

    public Text _rating, _averageDamage, _critRate, _awpHitRate;

    private CSPlayer _player;

    void Update()
    {
        if(null != _player)
        {
            ShowAbility2(_player, false);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show(CSPlayer player, float posY)
    {
        _player = player;
        _nickname.text = player.GetPlayerName();
        ShowAbility2(player);
        _attribute.Show(player._teamMember);

        if (null != _status)
        {
            _status.Show(player._teamMember);
        }

        if (_position != null)
        {
            string gameType = player._teamMember._data.game.ToString().ToLower() + ".";
            string[] ps = new string[player._teamMember._data.position.Length];
            for (int i = 0; i < player._teamMember._data.position.Length; i++)
            {
                ps[i] = gameType + player._teamMember._data.position[i];
            }
            _position.text = ps;


            string[] hint = new string[player._teamMember._data.position.Length];
            for (int i = 0; i < player._teamMember._data.position.Length; i++)
            {
                hint[i] = gameType + player._teamMember._data.position[i] + "Des";
            }

            _position._bShowHint = true;
            _position.hint = hint;
        }

        if (_style != null)
        {
            _style.text = player._teamMember._data.style;
            string[] hint = new string[player._teamMember._data.style.Length];
            for (int i = 0; i < player._teamMember._data.style.Length; i++)
            {
                hint[i] = player._teamMember.GetStyleHint(player._teamMember._data.style[i]);
            }
            _style._bShowHint = true;
            _style.hint = hint;
        }

        /*Vector3 pos = transform.position;
        pos.y = posY;
        transform.position = pos;*/

        gameObject.SetActive(true);
    }

    void ShowAbility2(CSPlayer player, bool refreshAll = true)
    {
        _rating.text = player._playerStatistics.GetRating(player._game).ToString("f2");
        _averageDamage.text = player._playerStatistics.GetAverageDamage(player._game).ToString("f2");
        _critRate.text = (player._playerStatistics.GetCritRate() * 100).ToString("f2") + "%";
        _awpHitRate.text = (player._playerStatistics.GetAWPHitRate() * 100).ToString("f2") + "%";
    }

}
