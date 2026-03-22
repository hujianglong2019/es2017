using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;

public class UIFpsMapTacticEditorMapPlayer : MonoBehaviour  {

    public UIFpsMapTacticEditorMap _map;
    public UIFpsMapTacticEditorSettingMap _settingMap;
    public UIFpsMapTacticEditorMapPlayerRender[] _pRender;
    public UIFpsMapTacticEditorMapPlayerRender CurPlayerRender { get; private set; }


    public Vector2 _position;
    public Vector2 _nextPosition;
    public Vector2 _targetPosition;
    public Vector2 _direction;

    public Vector3 _nextTargetPos;
    public Vector3 _nextTargetSpeed;
    public Vector3 _posOffset;

    public CSTeamSide _teamSide;
    public int _playerIndex;
    public List<TacticsAction> _actions;

    //tactic
    public int _actionIndex = 0;
    public TacticsAction _currentAction;
    public int _currentActionTime;
    public bool _isOnPosition = true;
    protected IList<AStarNode> _path;

    private RectTransform _rectTransform;

    void Awake()
    {
        _rectTransform = this.GetComponent<RectTransform>();
    }

    public void Init(int index, CSTeamSide side, List<TacticsAction> actions)
    {
        _teamSide = side;
        _playerIndex = index;
        _actions = actions;

        _actionIndex = 0;
        _currentActionTime = 0;
        _currentAction = null;

        if (_map != null)
            _position = _map._cfgFpsMap.mapData.GetRandomSpawnTile(side, null).MapPosition;

        if (_settingMap != null)
            _position = _settingMap._cfgFpsMap.mapData.GetRandomSpawnTile(side, null).MapPosition;

        _nextPosition = _position;
        _targetPosition = _position;

        for (int i = 0; i < _pRender.Length; i++)
        {
            _pRender[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < _pRender.Length; i++)
        {
            _pRender[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < _pRender.Length; i++)
        {
            if (i != (int)_teamSide)
            {
                _pRender[i].gameObject.SetActive(false);
            }
            else
            {
                _pRender[i].Init(this);
                _pRender[i].gameObject.SetActive(true);
                CurPlayerRender = _pRender[i];
            }
        }

        if(_map!=null)
        {
            this._rectTransform.anchoredPosition = _map.GetMapPosition(_position);
            _nextTargetPos = _map.GetMapPosition(_position);
        }
           
        if (_settingMap!=null)
        {
            this._rectTransform.anchoredPosition = _settingMap.GetMapPosition(_position);
            _nextTargetPos = _settingMap.GetMapPosition(_position);
        }
    }

    public bool TickMove()
    {

        if (_actionIndex > _actions.Count)
            return false;

        TickTactic();
        Move();

        CurPlayerRender.TickDirection();

        //得到下一个点位置，计算移动速度
        if (_map != null)
            _nextTargetPos = _map.GetMapPosition(_position);

        if (_settingMap != null)
            _nextTargetPos = _settingMap.GetMapPosition(_position);

        _nextTargetPos += _posOffset;

        Vector3 dis = _nextTargetPos - this._rectTransform.anchoredPosition3D;
        if (UIFpsMapTacticEditorMap._roundTickTime > 0)
        {
            _nextTargetSpeed = dis / (UIFpsMapTacticEditorMap._roundTickTime/ UIFpsMapTacticEditorMap._roundTickSpeed);
        }

        return true;
    }

    void Update()
    {
        Vector3 pos = Vector3.MoveTowards(this._rectTransform.anchoredPosition, _nextTargetPos, _nextTargetSpeed.magnitude * Time.deltaTime);
        this._rectTransform.anchoredPosition = pos;
    }

    void TickTactic()
    {
        if (_position == _targetPosition)
            _isOnPosition = true;
        else _isOnPosition = false;

        //only on the poistion will do the waittime or actions.
        if (!_isOnPosition)
            return;


        //1.到位置后立即执行 投掷闪烟弹
        if (_currentAction != null && _currentActionTime == 0)
        {
            if (_currentAction._action == TacticsAction.ActionType.throwFlash)
            {
                //投掷闪光弹
                if (_settingMap != null)
                {
                    _settingMap.ThrowBombFlash(new  Vector2( _currentAction._params[0], _currentAction._params[1]));
                }
           }

            if (_currentAction._action == TacticsAction.ActionType.throwGrenade)
            {
                //投掷手雷
                if (_settingMap != null)
                {
                    _settingMap.ThrowBombGrenade(new Vector2(_currentAction._params[0], _currentAction._params[1]));
                }
            }

            if (_currentAction._action == TacticsAction.ActionType.throwSmoke)
            {
                //投掷烟雾弹
                if (_settingMap != null)
                {
                    _settingMap.ThrowBombSmoke(new Vector2(_currentAction._params[0], _currentAction._params[1]));
                }
            }
        }

        _currentActionTime++;

        //2当前无战术行为，或者行为结束
        if (_currentAction == null || (_currentAction != null && _currentActionTime > _currentAction._waitTickTime))
        {
            _currentActionTime = 0;

            if (_currentAction != null && _currentAction._action == TacticsAction.ActionType.aim)
            {
                _direction = new Vector2(_currentAction._params[0], _currentAction._params[1]) - _position;
            }

            //战术执行结束
            if (_actionIndex >= _actions.Count)
            {
                _actionIndex++;
                return;
            }

            //执行下一个战术行为
            _currentAction = _actions[_actionIndex];
            if (_currentAction != null)
                _targetPosition = _currentAction._targetPosition;

            _actionIndex++;

        }
        //hold in the position do the action
        else if (_currentAction != null && _currentActionTime <= _currentAction._waitTickTime)
        {
            if (_currentAction._action == TacticsAction.ActionType.aim)
            {
                _direction = new Vector2(_currentAction._params[0], _currentAction._params[1]) - _position;
            }
        }
    }

    void Move()
    {
        if (_position == _targetPosition)
        {
            return ;
        }

        _position = _nextPosition;

        BuildPath();

        if (_nextPosition != _position)
            _direction = _nextPosition - _position;

    }

    bool BuildPath()
    {
        if(_map != null)
        {
            AStarNode startNode = _map._cfgFpsMap.mapData._aStarUtils.GetNode((int)_position.x, (int)_position.y);
            AStarNode endNode = _map._cfgFpsMap.mapData._aStarUtils.GetNode((int)_targetPosition.x, (int)_targetPosition.y);
            _path = _map._cfgFpsMap.mapData._aStarUtils.FindPath(startNode, endNode);
        }
 
        if (_settingMap != null)
        {
            AStarNode startNode = _settingMap._cfgFpsMap.mapData._aStarUtils.GetNode((int)_position.x, (int)_position.y);
            AStarNode endNode = _settingMap._cfgFpsMap.mapData._aStarUtils.GetNode((int)_targetPosition.x, (int)_targetPosition.y);
            _path = _settingMap._cfgFpsMap.mapData._aStarUtils.FindPath(startNode, endNode);
        }
 

        if (_path == null)
        {
            Debug.LogError("路径不可达：" + _position.ToString("0F") + "====>" + _targetPosition.ToString("0F"));
            return false;
        }

        if (_path.Count <= 2)
        {
            _nextPosition = _targetPosition;
        }
        else
        {
            _nextPosition = new Vector2(_path[_path.Count - 2].nodeX, _path[_path.Count - 2].nodeY);
        }

        return true;
    }

}
