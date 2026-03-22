using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
 

public class MobaCoreCreepWaveRender : MonoBehaviour
{
    public MobaCoreCreepWave _creepWaveData;

    public Vector3 _nextTargetPos;
    public Vector3 _nextTargetSpeed = Vector3.one;
    public Vector2 _dxy;

    public HPBar _hpBar;

    void Awake()
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            HPBar bar = this.transform.GetChild(i).gameObject.GetComponent<HPBar>();
            if (bar != null)
            {
                _hpBar = bar;
                _hpBar.gameObject.SetActive(false);
                break;
            }
        }
    }

    public void Init(MobaCoreCreepWave wave)
    {
        _creepWaveData = wave;
        _creepWaveData.OnInit = OnDataInit;
        _creepWaveData.OnDamage = OnDamage;
        _creepWaveData.OnDestoryed = OnDestoryed;

        _dxy = new Vector2(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f));
        _nextTargetPos = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_creepWaveData._posX, (int)_creepWaveData._posY, 0);
        Vector3 pos = _nextTargetPos;
        pos.z = this.transform.position.z;
        this.transform.position = pos;
    }

    void OnDataInit()
    {
        _nextTargetPos = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_creepWaveData._posX, (int)_creepWaveData._posY, 0);
        _nextTargetPos.x += _dxy.x;
        _nextTargetPos.y += _dxy.y;
        _nextTargetPos.z = this.transform.position.z;
        this.transform.position = _nextTargetPos;
        this.gameObject.SetActive(true);

        if (_creepWaveData._side == 0)
        {
            Utility.SetActive(this.transform.GetChild(0).gameObject, true);
            Utility.SetActive(this.transform.GetChild(1).gameObject, false);
        }
        else
        {
            Utility.SetActive(this.transform.GetChild(0).gameObject, false);
            Utility.SetActive(this.transform.GetChild(1).gameObject, true);
        }

        if (_hpBar != null)
        {
            if (!_creepWaveData.IsDead() && _creepWaveData.CurrentHp < _creepWaveData.MaxHp())
            {
                _hpBar.SetHPBar(_creepWaveData.CurrentHp / _creepWaveData.MaxHp());
                _hpBar.gameObject.SetActive(true);
            }
            else
            {
                _hpBar.gameObject.SetActive(false);
            }
        }
    }

    void OnDamage(MobaCoreActor actor)
    {
        if (_hpBar != null)
        {
            if (!_creepWaveData.IsDead() && _creepWaveData.CurrentHp < _creepWaveData.MaxHp())
            {
                _hpBar.SetHPBar(_creepWaveData.CurrentHp / _creepWaveData.MaxHp());
                _hpBar.gameObject.SetActive(true);
            }
            else
            {
                _hpBar.gameObject.SetActive(false);
            }
        }
    }

    void OnDestoryed(MobaCoreActor actor)
    {
        this.gameObject.SetActive(false);
    }

    public void Tick(int tickCount)
    {
        //得到下一个点位置，计算移动速度
        _nextTargetPos = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_creepWaveData._posX, (int)_creepWaveData._posY, 0);
        _nextTargetPos.x += _dxy.x;
        _nextTargetPos.y += _dxy.y;
        _nextTargetPos.z = this.transform.position.z;
        Vector3 dis = _nextTargetPos - this.transform.position;

        if (MobaGame.Instance.TickWaitTime > 0)
        {
            _nextTargetSpeed = dis / MobaGame.Instance.TickWaitTime;
        }

        if(_creepWaveData.CurrentHp<=0)
        {
            Utility.SetActive(this.transform.GetChild(0).gameObject, false);
            Utility.SetActive(this.transform.GetChild(1).gameObject, false);
        }
    }

    void Update()
    {
        Vector3 pos = Vector3.MoveTowards(this.transform.position, _nextTargetPos, _nextTargetSpeed.magnitude * Time.deltaTime);
        pos.z = this.transform.position.z;
        this.transform.position = pos;
    }
}
