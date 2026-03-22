using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UIFpsMapTacticEditorSettingMapPlayer : MonoBehaviour , IPointerDownHandler,IPointerUpHandler,IDragHandler
{
    public Text _name;
    public UIFpsMapTacticEditorSettingMap _map;
    public GameObject _editEffect;
    private int _index;

    private Vector3 pMouse;
    private Vector3 pos;
    private Vector2 startPos;

    public bool _isBomb;
    public bool _isAim;
    public bool _canEdit;
    protected TacticsAction _currentAction;
    public Action OnPositionChanged;

    public CanvasGroup _canvasGroup;
    public Camera _camera;
    public Camera GetCamera()
    {
        if(_camera == null)
            _camera = GetComponentInParent<Canvas>().worldCamera;
        return _camera;
    }

    #region Move On Map
    [NonSerialized]
    public Vector2 _position;
    [NonSerialized]
    public Vector2 _nextPosition;
    [NonSerialized]
    public Vector2 _direction;
    #endregion

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
       
    }

    public void Init(TacticsAction action,int index, UIFpsMapTacticEditorSettingMap uiMap)
    {
        _currentAction = action;
        _name.text = (index+1).ToString();
        _index = index;
        _map = uiMap;
        _isBomb = false;
        _isAim = false;
    }

    public void InitBomb(TacticsAction action, UIFpsMapTacticEditorSettingMap uiMap)
    {
        _currentAction = action;
        _map = uiMap;
        _isBomb = true;
        _isAim = false;

        if(_currentAction!=null)
        {
            if (_currentAction._action == TacticsAction.ActionType.throwFlash)
                GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/fps", "Flashbang");
            else if (_currentAction._action == TacticsAction.ActionType.throwSmoke)
                GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/fps", "SmokeGrenade");
            else
                GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/fps", "HighExplosiveGrenade");
        }

    }

    public void InitAim(TacticsAction action, UIFpsMapTacticEditorSettingMap uiMap)
    {
        _currentAction = action;
        _map = uiMap;
        _isBomb = false;
        _isAim = true;
    }

    public void Selected(bool value)
    {
        if (value)
        {
            this.GetComponent<Image>().color = Color.green;
        }
        else this.GetComponent<Image>().color = Color.white;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!this._canEdit)
            return;

        pMouse = GetCamera().ScreenToViewportPoint(Input.mousePosition);
        pos = transform.GetComponent<RectTransform>().localPosition;
        int tx = (int)((pos.x - _map._cellWidth / 2 + _map._mapwidth / 2) / _map._cellWidth );
        int ty = (int)((pos.y - _map._cellHeight / 2 + _map._mapheight / 2) / _map._cellHeight);
        startPos = new Vector2(tx, ty);

        if (_canvasGroup != null)
            _canvasGroup.alpha = 0.3f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!this._canEdit)
            return;

        int widthUnit = _map._widthUnit;
        int heightUnit = _map._heightUnit;

        for (int y = 0; y < heightUnit; y++)
        {
            for (int x = 0; x < widthUnit; x++)
            {
                if (_map._tiles[x, y] != null)
                {
                    _map._tiles[x, y].ShowSelect(false);
                    _map._tiles[x, y].ShowCantSelect(false);
                }
            }
        }

        pos = transform.GetComponent<RectTransform>().localPosition;
        int tx = (int)((pos.x - _map._cellWidth/2+ _map._mapwidth/2) / _map._cellWidth+0.5f);
        int ty = (int)((pos.y - _map._cellHeight/2 + _map._mapheight/2) / _map._cellHeight + 0.5f);

        if(_map._tiles[tx, ty] !=null && _map._tiles[tx, ty]._mapTileData._path == CSMapTilePath.Path)
        {
            pos.x = tx * _map._cellWidth + _map._cellWidth / 2 - _map._mapwidth / 2;
            pos.y = ty * _map._cellHeight + _map._cellHeight / 2 - _map._mapheight / 2;
            transform.GetComponent<RectTransform>().localPosition = pos;
        }
        else
        {
            pos.x = startPos.x * _map._cellWidth + _map._cellWidth / 2 - _map._mapwidth / 2;
            pos.y = startPos.y * _map._cellHeight + _map._cellHeight / 2 - _map._mapheight / 2;
            transform.GetComponent<RectTransform>().localPosition = pos;
        }


        if (_map._tiles[tx, ty] != null)
        {
            if (_map._tiles[tx, ty]._mapTileData._path == CSMapTilePath.Path)
            {
                if (_isBomb || _isAim)
                {
                    _currentAction._params = new List<float>();
                    _currentAction._params.Add(tx);
                    _currentAction._params.Add(ty);
                }
                else
                {
                    _currentAction._targetPositionX = tx;
                    _currentAction._targetPositionY = ty;
                }
            }
        }

        if (OnPositionChanged != null)
        {
            OnPositionChanged();
        }

        if (_canvasGroup != null)
            _canvasGroup.alpha = 1f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!this._canEdit)
            return;

        Vector3 off = GetCamera().ScreenToViewportPoint(Input.mousePosition) - pMouse;
        off.x = off.x * GetComponentInParent<CanvasScaler>().referenceResolution.x;
        off.y = off.y * GetComponentInParent<CanvasScaler>().referenceResolution.y;
        Vector3 newpos = pos + off;

        if(newpos.x < -_map._container.GetComponent<RectTransform>().rect.width / 2 + _map._cellWidth/2)
        {
            newpos.x = -_map._container.GetComponent<RectTransform>().rect.width / 2 + _map._cellWidth / 2;
        }
        else if (newpos.x > _map._container.GetComponent<RectTransform>().rect.width / 2 - _map._cellWidth / 2)
        {
            newpos.x = _map._container.GetComponent<RectTransform>().rect.width / 2 - _map._cellWidth / 2;
        }

        if (newpos.y < -_map._container.GetComponent<RectTransform>().rect.height / 2 + _map._cellHeight/2)
        {
            newpos.y = -_map._container.GetComponent<RectTransform>().rect.height / 2 + _map._cellHeight / 2;
        }
        else if (newpos.y > _map._container.GetComponent<RectTransform>().rect.height / 2 - _map._cellHeight/2)
        {
            newpos.y = _map._container.GetComponent<RectTransform>().rect.height / 2 - _map._cellHeight/2;
        }

        transform.GetComponent<RectTransform>().localPosition = newpos;


        int tx = (int)((newpos.x - _map._cellWidth / 2 + _map._mapwidth / 2) / _map._cellWidth + 0.5f);
        int ty = (int)((newpos.y - _map._cellHeight / 2 + _map._mapheight / 2) / _map._cellHeight + 0.5f);

        int widthUnit = _map._widthUnit;
        int heightUnit = _map._heightUnit;

        for (int y = 0; y < heightUnit; y++)
        {
            for (int x = 0; x < widthUnit; x++)
            {
                if(_map._tiles[x, y] != null)
                {
                    _map._tiles[x, y].ShowSelect(false);
                    _map._tiles[x, y].ShowCantSelect(false);
                }
            }
        }

        if (_map._tiles[tx, ty] != null)
        {
            if(_map._tiles[tx, ty]._mapTileData._path == CSMapTilePath.Path)
                _map._tiles[tx, ty].ShowSelect(true);
            else
                _map._tiles[tx, ty].ShowCantSelect(true);
        }

        //if (_isBomb || _isAim)
        //{
        //    _currentAction._params = new List<float>();
        //    _currentAction._params.Add(tx);
        //    _currentAction._params.Add(ty);
        //}
        //else
        //{
        //    _currentAction._targetPositionX = tx;
        //    _currentAction._targetPositionY = ty;
        //}

        //if (OnPositionChanged != null)
        //{
        //    OnPositionChanged();
        //}
    }

    public void SetPosition(int x,int y)
    {
        if(_map._tiles[x, y]!=null)
        transform.GetComponent<RectTransform>().localPosition = _map._tiles[x, y].transform.GetComponent<RectTransform>().localPosition;
    }

    public void ShowEditEffect(bool value)
    {
        Utility.SetActive(_editEffect, value);
    }

    public void CanEdit(bool value)
    {
        this._canEdit = value;
    }

    void Update()
    {
        if(_currentAction!=null && _currentAction._action == TacticsAction.ActionType.aim)
        {
            if(_currentAction._params!=null && _currentAction._params.Count>=2)
            {
                Vector2 target = new Vector2(_currentAction._params[0], _currentAction._params[1]);
                Vector2 currentPosition = _currentAction._targetPosition;

                Vector2 from = new Vector2(0, 1);
                Vector2 to = target - currentPosition;

                if(to.x > 0)
                    this.transform.localEulerAngles =new Vector3(0,0,-Vector2.Angle(from, to));
                else this.transform.localEulerAngles = new Vector3(0, 0, Vector2.Angle(from, to));
            }
        }
        else if (_currentAction != null && _currentAction._action == TacticsAction.ActionType.none)
        {
            //指向下一个目标
        }
    }

}
