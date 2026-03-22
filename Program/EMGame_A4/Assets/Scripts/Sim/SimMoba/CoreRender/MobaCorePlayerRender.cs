using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using BehaviorDesigner.Runtime;


public class MobaCorePlayerRender : MonoBehaviour
{
    public SpriteRenderer _imgPositionName;

    public GameObject _bg;
    public SpriteRenderer _hero;
    public GameObject _dead;
    public HPBar _hpBar;

    public GameObject _selected;
    public GameObject _consumeEffect;
    public GameObject _gProtected;
    public GameObject _gLimit;
    public GameObject _protected;
    public GameObject _limit;
    public GameObject _suppress;
    public Animator _backEffect;
    public GameObject _levelUp;

    //move
    [HideInInspector]
    public Vector2 _position;
    [HideInInspector]
    public Vector2 _nextPosition;

    public List<Vector2> _moveTargetPosition;

    protected Vector3 _nextTargetPos;

    protected Vector3 _nextTargetSpeed;

    public int _targetPosIndex;
    public Vector2 _targetPosIndexOffset;

    protected LineRenderer _lineRender;
    protected MobaCorePlayer _player;

    void Awake()
    {
        _lineRender = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (_player.CurrentHp > 0)
        {
            Vector3 pos = Vector3.MoveTowards(this.transform.position, _nextTargetPos, _nextTargetSpeed.magnitude * Time.deltaTime);
            pos.z = this.transform.position.z;
            this.transform.position = pos;
        }

        if (_player.bCombat)
        {
            UISelected(true);
        }
        else
        {
            UISelected(false);
        }

        if (_player.IsConsume())
        {
            _consumeEffect.gameObject.SetActive(true);
        }
        else
        {
            _consumeEffect.gameObject.SetActive(false);
        }

        //if (_protected != null)
        //{
        //    if (_player._protectTimes > 0)
        //    {
        //        _protected.SetActive(true);
        //    }
        //    else _protected.SetActive(false);
        //}

        ////限制效果
        //if (_player.limitPlayers != null && _player.limitPlayers.Count > 0)
        //{
        //    _limit.SetActive(true);
        //}
        //else
        //{
        //    _limit.SetActive(false);
        //}



#if UNITY_EDITOR
        if (_player.CurrentTask != null)
        {
            if (_player.CurrentTask._taskData._target != null)
            {
                if (GameManager.Exists && !GameManager.Instance._debugMode)
                    return;

                _lineRender.SetPosition(0, this.transform.position);
                _lineRender.SetPosition(1, MobaGame.Instance._gameRender._mapRender.GetMapPosition((int)_player.CurrentTask._taskData._target.Position.x, (int)_player.CurrentTask._taskData._target.Position.y));
            }
        }
#endif
    }

    public void Init(MobaCorePlayer player)
    {
        _player = player;
        _player.OnLevelUp = LevelUpEffect;
        _player.OnDamage = OnDamage;
        _player.OnDestoryed = OnDestoryed;
        _player.OnRespawn = OnRespawn;
        _player.OnBackbase = BackbaseEffcet;
        _hero.sprite = _player.ChessMode ? player._mobaPlayerChampionNew._champion._simImage : ResourceManager.GetherosHeadDataTexture("HerosData", _player._mobaPlayerChampion._champion.simImage,new Vector2(0.5f,0.5f));

        _imgPositionName.sprite = ResourceManager.FindSprite("UI/moba", _player._playerPosition.ToString().ToLower());
        ResetPosition();
    }

    void OnRespawn()
    {
        _hpBar.SetHPBar(_player.CurrentHp / _player.MaxHp());
        _dead.SetActive(false);
        _bg.SetActive(true);
        ResetPosition();
    }

    void OnDamage(MobaCoreActor beAttacker)
    {
        _hpBar.SetHPBar(_player.CurrentHp / _player.MaxHp());

        if (_player.CurrentHp > 0)
        {
            _dead.SetActive(false);
            _bg.SetActive(true);
        }
    }

    void OnDestoryed(MobaCoreActor beAttacker)
    {
        _dead.SetActive(true);
        _bg.SetActive(false);
        _hpBar.gameObject.SetActive(false);
    }

    public void ResetPosition()
    {
        this._position = new Vector2(_player._posX, _player._posY);
        this._nextPosition = this._position;

        _targetPosIndex = 4;
        _targetPosIndexOffset = new Vector2(UnityEngine.Random.Range(0.9f, 1.1f), UnityEngine.Random.Range(0.9f, 1.1f));

        Vector3 targetPos = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_nextPosition.x, (int)_nextPosition.y, _targetPosIndex + _player._side * 6  , _targetPosIndexOffset.x, _targetPosIndexOffset.y);
        targetPos.z = this.transform.position.z;
        this.transform.position = targetPos;
    }

    public void TickMove()
    {
        this._position = this._player._move._position;
        this._nextPosition = this._player._move._position;

        //next target position
        int[] posIndexs = new int[6] { 0, 1, 2, 3, 4, 5 };
        if(_player._side == 1)
            posIndexs = new int[6] { 6, 7, 8, 9, 10, 11 };

        foreach (var p in MobaGame.Instance._gameRender._teamRender[_player._side]._playerRenders)
        {
            if (p != this && p._nextPosition == this._nextPosition && p._player.CurrentHp > 0)
            {
                posIndexs[p._targetPosIndex] = -1;
            }
        }
     
        if (posIndexs[_targetPosIndex] == -1)
        {
            float minDis = float.MaxValue;
            _targetPosIndex = 4;
            _targetPosIndexOffset = new Vector2(UnityEngine.Random.Range(0.5f, 1.5f), UnityEngine.Random.Range(0.5f, 1.5f));

            Vector3 zeroPosition = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_nextPosition.x, (int)_nextPosition.y, 0, 1f, 1f);

            for (int i = 0; i < posIndexs.Length; i++)
            {
                if (posIndexs[i] != -1)
                {
                    Vector3 tp = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_nextPosition.x, (int)_nextPosition.y, i + _player._side * 6, 1f, 1f);
                    float d = Vector3.Distance(zeroPosition, tp);
                    if (minDis > d)
                    {
                        minDis = d;
                        _targetPosIndex =i;
                    }
                }
            }
        }

        //如果在基地位置不分离
        if (this._player.Position == this._player._game._map._fountains[this._player._side].Position)
        {
            _targetPosIndex = 4;
            _targetPosIndexOffset = new Vector2(1f, 1f);
        }

        //得到下一个点位置，计算移动速度
        _nextTargetPos = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_nextPosition.x, (int)_nextPosition.y, _targetPosIndex + _player._side * 6, _targetPosIndexOffset.x, _targetPosIndexOffset.y);
        _nextTargetPos.z = this.transform.position.z;
        Vector3 dis = _nextTargetPos - this.transform.position;
        if (MobaGame.Instance.TickWaitTime > 0)
        {
            _nextTargetSpeed = dis / MobaGame.Instance.TickWaitTime;
        }

        //如果在原地就可以做一些移动效�??
        if (_player._move.IsOnPosition()|| !_player._move._bMove)
        {
            _nextTargetPos = MobaGame.Instance._gameRender._mapRender.GetMapTargetPosition((int)_nextPosition.x, (int)_nextPosition.y, _targetPosIndex + _player._side * 6, _targetPosIndexOffset.x, _targetPosIndexOffset.y);
            _nextTargetPos.x += UnityEngine.Random.Range(-1f, 1f);
            _nextTargetPos.y += UnityEngine.Random.Range(-1f, 1f);
            _nextTargetPos.z = this.transform.position.z;

            dis = _nextTargetPos - this.transform.position;
            if (MobaGame.Instance.TickWaitTime > 0)
            {
                _nextTargetSpeed = dis / MobaGame.Instance.TickWaitTime;
                _nextTargetSpeed *= UnityEngine.Random.Range(0.5f, 1f);
            }
        }
    }

    public void UISelected(bool value)
    {
        if (value)
            _selected.SetActive(true);
        else _selected.SetActive(false);
    }

    public void MissEffect()
    {
        MobaUIMain.Instance.ShowMissTextEffect(this.transform.position, "miss");
    }

    public void ProtectEffect()
    {
        if (this._gProtected != null)
        {
            _gProtected.gameObject.SetActive(false);
            _gProtected.gameObject.SetActive(true);
        }
    }

    public void LimitEffect()
    {
        if (this._gLimit != null)
        {
            _gLimit.gameObject.SetActive(false);
            _gLimit.gameObject.SetActive(true);
        }
    }

    //public void DelayEffect()
    //{
    //    if (_player._delayLevelTick > 0)
    //        _suppress.SetActive(true);
    //    else _suppress.SetActive(false);
    //}

    public void BackbaseEffcet()
    {
        if (_backEffect != null)
        {
           _backEffect.gameObject.SetActive(false);
           _backEffect.gameObject.SetActive(true);
        }
    }

    public void LevelUpEffect()
    {
        if (_levelUp != null)
        {
            _levelUp.gameObject.SetActive(false);
            _levelUp.gameObject.SetActive(true);
        }
    }

    public Vector2 position;
    [ContextMenu("Test")]
    void Test()
    {
        _player._move.TargetPosition = position;
    }
}
