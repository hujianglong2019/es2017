using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessActionMove : EMMobaWarChessAction
{
    public Position2Int _target;

    private EMMobaWarChessRoleRender _roleRender;
    private Vector3 _position;
    protected List<Vector3> _path;
    private int _cost;
    private float _speed = 4;
    private float _progress;

    private float _waitTime;

    public EMMobaWarChessActionMove(EMMobaWarChessRole role) : base(role)
    {
        _role = role;
    }

    public override void OnStart()
    {
        base.OnStart();

        _path = new List<Vector3>();
        List<EMMobaWarChessTile> tiles = EMMobaWarChessManager.Instance.FindPathBySide(_role._x, _role._y, _target.x, _target.y, _role._player._side);
        _cost = tiles.Count - 1;
        for (int i = tiles.Count - 2; i >= 0; i--)
        {
            _path.Add(EMMobaWarChessManager.Instance._render._mapRender.GetPosition(tiles[i]._x, tiles[i]._y));
        }

        _roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(_role);
        _position = EMMobaWarChessManager.Instance._render._mapRender.GetPosition(_role._x, _role._y);

        _progress = 0;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_Battle_Move, false, 0);

        if (_role.IsAuto)
        {
            _waitTime = 0.5f;
            List<Position2Int> moveRange = EMMobaWarChessManager.Instance.GetMoveRange(_role._x, _role._y, _role._moveStep, _role._player._side);
            List<Position2Int> cantMoveRange = EMMobaWarChessManager.Instance.GetMoveRangeCantMove(_role._x, _role._y, _role._moveStep);
            EMMobaWarChessManager.Instance._render._mapRender.ShowMoveRange(_role.position, moveRange, cantMoveRange);

            List<Vector2> path = new List<Vector2>();
            for (int i= tiles.Count - 1; i >=0 ;i--)
            {
                path.Add(new Vector2(tiles[i]._x, tiles[i]._y));
            }
            EMMobaWarChessManager.Instance._render._mapRender.ShowMovePath(path);
        }
    }

    public override bool OnExecute()
    {
        if (_role.IsAuto && _waitTime > 0)
        {
            _waitTime -= Time.deltaTime;
            return false;
        }

        if (_path.Count == 0)
            return true;

        _progress += _speed * Time.deltaTime;
        Vector3 position = Vector3.Lerp(_position, _path[0], _progress);
        if(null != _roleRender)
            _roleRender.transform.position = position;
        if (position == _path[0])
        {
            _position = _path[0];
            _path.RemoveAt(0);
            _progress = 0;
        }

        return false;
    }

    public override void OnEnd()
    {
        _role.FinishMove(_cost, _target.x, _target.y);
        if (null != _roleRender)
            _roleRender.Spwan(_target.x, _target.y);
        else
        {
            _roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(_role);
            if (null != _roleRender)
                _roleRender.Spwan(_target.x, _target.y);
        }
        _role.EndMoving();
    }
}
