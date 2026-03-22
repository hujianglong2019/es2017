using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using BehaviorDesigner.Runtime;


public class MobaCoreTeamRender : MonoBehaviour
{
    public MobaCorePlayerRender _playerRender;
    public MobaCorePlayerRender[] _playerRenders;
    /// <summary>
    /// 所在Game
    /// </summary>
    private MobaCoreGame _game;

    public int _side;

    void Awake()
    {
        _playerRenders = new MobaCorePlayerRender[5];
        Utility.SetActive(_playerRender.gameObject, false);

        for (int i = 0; i < 5; i++)
        {
            if (_playerRenders[i] != null)
            {
                _playerRenders[i].gameObject.SetActive(false);
                Destroy(_playerRenders[i]);
            }

            MobaCorePlayerRender p = GameObject.Instantiate(_playerRender);
            p.transform.SetParent(this.transform);
            p.transform.localPosition = _playerRender.transform.localPosition;
            p.transform.localScale = Vector3.one;
            p.name = "p" + (i + 1).ToString();
            _playerRenders[i] = p;
        }
    }

    public void Init(MobaCoreGame game,int side)
    {
        this._side = side;
        this._game = game;

        for (int i = 0; i < _playerRenders.Length; i++)
        {
            _playerRenders[i].Init(game._teams[side]._players[i]);
            Utility.SetActive(_playerRenders[i].gameObject, true);
        }
    }

    public void Tick(int tickCount)
    {
        for (int i = 0; i < _playerRenders.Length; i++)
        {
            _playerRenders[i].TickMove();
        }
    }
}
