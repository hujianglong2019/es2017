using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EMMobaWarChessTowerRender : MonoBehaviour
{
    public Transform _towerTrans;
    public Transform _towerShadow;
    public SpriteRenderer _towerRange;
    public Transform _bullet;

    //public SphereCollider _towerCollider;

    protected EMMobaWarChessTower _tower;
    protected Position2Int _position;

    public void Init(EMMobaWarChessTower tower, MobaEvent mobaEvent)
    {
        _tower = tower;
        _tower._render = this;

        //_towerCollider.center = _towerTrans.localPosition;
        //_towerCollider.radius = _tower._attackRange;

        _position = new Position2Int(mobaEvent._team == 0 ? EMMobaWarChessManager.Instance._map._width - 3 : 2, 0);

        switch (mobaEvent._lane)
        {
            case MobaCoreLane.TopLane:
                _position.y = EMMobaWarChessManager.Instance._map._height - 3;
                break;
            case MobaCoreLane.BotLane:
                _position.y = 1;
                break;
            default:
                _position.y = EMMobaWarChessManager.Instance._map._height / 2;
                break;
        }
        

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                EMMobaWarChessTile tile = EMMobaWarChessManager.Instance._map.GetTile(_position.x + i, _position.y + j);
                tile._isObstacle = false;
                tile._isTower = true;
            }
        }

        List<Position2Int> area = new List<Position2Int>();
        //塔的攻击范围
        for (int i = Mathf.CeilToInt(_position.x + 0.5f - tower._attackRange); i <= Mathf.FloorToInt(_position.x + 0.5f + tower._attackRange); i++)
        {
            for (int j = Mathf.CeilToInt(_position.y + 0.5f - tower._attackRange); j < Mathf.FloorToInt(_position.y + 0.5f + tower._attackRange); j++)
            {
                if(Vector2.Distance(new Vector2(i, j), new Vector2(_position.x + 0.5f, _position.y + 0.5f)) <= _tower._attackRange)
                {
                    area.Add(new Position2Int(i, j));
                }
            }
        }

        _tower.SetArea(area);

        _towerRange.size = new Vector2(tower._attackRange * 2, tower._attackRange * 2);

        _bullet.localPosition = new Vector3(0, 2.37f, 0);
        _bullet.gameObject.SetActive(false);

        gameObject.SetActive(true);
    }

    public void Show(bool show)
    {
        if(show)
        {
            transform.position = EMMobaWarChessManager.Instance._render._mapRender.GetPosition(_position.x, _position.y);
            gameObject.SetActive(true);

            _towerTrans.localPosition = new Vector3(0.5f, 0.51f, 0.5f);
            _towerTrans.DOLocalMoveY(0.7f, 2).SetLoops(-1, LoopType.Yoyo);
            _towerShadow.localScale = new Vector3(0.75f, 0.75f, 1);
            _towerShadow.DOScale(new Vector3(0.7f, 0.7f, 1), 2).SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public float FireAndWait(EMMobaWarChessRole role)
    {
        EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(role);
        if (null == roleRender)
            return 0;

        Vector3 target = roleRender._effectPoint.transform.position;

        DOTween.Kill(_bullet);
        _bullet.SetParent(_towerTrans);
        _bullet.localPosition = new Vector3(0, 2.37f, 0);
        _bullet.SetParent(transform);
        _bullet.gameObject.SetActive(true);
        _bullet.DOMove(target, 0.5f).SetDelay(0.5f).OnComplete(()=> { _bullet.gameObject.SetActive(false);});

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_Battle_TowerAttack, false, 0);

        return 1;
    }

    void OnDisable()
    {
        DOTween.Kill(_bullet);
        DOTween.Kill(_towerTrans);
        DOTween.Kill(_towerShadow);
    }

    void Update()
    {
        if (null != _tower)
        {
            CheckTargetIn();
            CheckTargetOut();
        }
    }

    void CheckTargetIn()
    {
        if (_tower.targetIndex >= 0)
            return;

        float minDis = float.MaxValue;
        foreach (var r in EMMobaWarChessManager.Instance._render._activedRoles)
        {
            if (r._roleData._player._sideD == _tower._team && !r._roleData._player.IsDead())
            {
                float dis = Vector3.Distance(_towerTrans.position, r._hero.position);
                if (dis < minDis)
                {
                    minDis = dis;
                    if (dis <= _tower._attackRange)
                    {
                        _tower.targetIndex = (int)r._roleData._player._playerPosition;
                    }
                }
            }
        }
    }

    void CheckTargetOut()
    {
        if (_tower.targetIndex < 0)
            return;

        foreach (var role in EMMobaWarChessManager.Instance._roles)
        {
            if(role._player._sideD == _tower._team && _tower.targetIndex == (int)role._player._playerPosition)
            {
                if(role._player.IsDead())
                {
                    _tower.targetIndex = -1;
                    CheckTargetIn();
                    return;
                }
            }
        }

        foreach (var r in EMMobaWarChessManager.Instance._render._activedRoles)
        {
            if (r._roleData._player._sideD == _tower._team && _tower.targetIndex == (int)r._roleData._player._playerPosition && !r._roleData._player.IsDead())
            {
                if (Vector3.Distance(_towerTrans.position, r._hero.position) > _tower._attackRange)
                {
                    _tower.targetIndex = -1;
                    CheckTargetIn();
                    return;
                }
            }
        }
    }
}

