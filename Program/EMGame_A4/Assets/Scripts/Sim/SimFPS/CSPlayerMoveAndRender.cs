using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;

public class CSPlayerMoveAndRender : MonoBehaviour  {

    public CSPlayerRender[] _pRender;
    public CSPlayerRender CurPlayerRender{ get; private set; }

    public Vector3 _nextTargetPos;
    public Vector3 _nextTargetSpeed;
    public int _targetPosIndex;
    public Vector2 _targetPosIndexOffset;
    public Vector3 _posOffset;

    public CSPlayer _player;

    public void GameInit(CSPlayer player)
    {
        _player = player;

        for (int i = 0; i < _pRender.Length; i++)
        {
            _pRender[i].gameObject.SetActive(false);
        }
    }

    public void RoundInit()
    {
        for (int i = 0; i < _pRender.Length; i++)
        {
            _pRender[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < _pRender.Length; i++)
        {
            if (i != (int)_player._team._side)
                _pRender[i].gameObject.SetActive(false);
            else
            {
                _pRender[i].Init(_player);
                _pRender[i].gameObject.SetActive(true);
                CurPlayerRender = _pRender[i];
            }
        }

        this.transform.localPosition = _player._game._map.GetMapPosition(_player._position);
    }
     
    public void TickMove()
    {
        CurPlayerRender.TickDirection();

        //now position
        //Vector3 newPos = _player._game._map.GetMapPosition(_player._position);
        //newPos.z = transform.localPosition.z;
       // transform.localPosition = newPos;

        //next target position
       /* int[] posIndexs = new int[9] { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
        foreach (var team in MobaGame.Instance._teams)
        {
            foreach (var p in team._players)
            {
                if (p != this && p._nextPosition == _nextPosition && p.CurrentHp > 0)
                {
                    posIndexs[p._targetPosIndex] = -1;
                }
            }
        }

        if (posIndexs[_targetPosIndex] == -1)
        {
            for (int i = 0; i < posIndexs.Length; i++)
            {
                if (posIndexs[i] != -1)
                {
                    _targetPosIndex = i;
                    _targetPosIndexOffset = new Vector2(UnityEngine.Random.Range(0.8f, 1.2f), UnityEngine.Random.Range(0.8f, 1.2f));
                    break;
                }
            }
        }*/

        //得到下一个点位置，计算移动速度
        _nextTargetPos = _player._game._map.GetMapPosition(_player._position) + _posOffset;
        Vector3 dis = _nextTargetPos - transform.localPosition;
        if (CSGameManager.Instance._roundTickTime > 0)
        {
            _nextTargetSpeed = dis / CSGameManager.Instance._roundTickTime;
        }
    }

    void Update()
    {
        if (this._player!=null && this._player._playerRoundStat != null && this._player._playerRoundStat.CurrentHp > 0 && !this._player.IsCombat())
        {
            Vector3 pos = Vector3.MoveTowards(transform.localPosition, _nextTargetPos, _nextTargetSpeed.magnitude * Time.deltaTime);
            pos.z = transform.localPosition.z;
            transform.localPosition = pos;
        }
    }

    public void UISelected(bool value)
    {
        for (int i = 0; i < _pRender.Length; i++)
        {
            if (i != (int)_player._team._side)
            {
                _pRender[i].gameObject.SetActive(false);
            }
            else
            {
                _pRender[i].gameObject.SetActive(true);
                _pRender[i].UISelected(value);
            }
        }
    }

}
