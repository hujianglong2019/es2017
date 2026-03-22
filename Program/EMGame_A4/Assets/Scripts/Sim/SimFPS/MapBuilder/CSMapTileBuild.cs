using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;


public class CSMapTileBuild : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public CSMapTile _mapTileData;
    public UnityAction<CSMapTile> OnActionClick;
    public UnityAction<CSMapTile> OnActionClickRight;
    public UnityAction<CSMapTile> OnActionPointerEnter;

    public bool _bPointerEnterHandler;
    public bool _bPointerExitHandler;
    public bool _bPointerClickHandler;

    private CSMapBuild _mapBuild;

    public GameObject _select;
    public GameObject _cantSelect;
    public GameObject _pathFind;
    public GameObject _path;
    public GameObject _block;
    public GameObject _tileName;
    public GameObject _cover;
    public GameObject _hotPoint;
    public GameObject _Asite;
    public GameObject _Bsite;
    public GameObject _CTspawn;
    public GameObject _Tspawn;

    public bool _pathFindShow;

    private bool _selectShow;
    private bool _cantSelectShow;
    private bool _pathShow;
    private bool _blockShow;
    private bool _tileNameShow;
    private bool _coverShow;
    private bool _hotPointShow;

    private bool _AsiteShow;
    private bool _BsiteShow;
    private bool _CTspawnShow;
    private bool _TspawnShow;

    public UIFpsMapEditorMapBuild _mapBuildEditor;
    public UIFpsMapTacticEditorSettingMap _mapSetting;

    public void Init(CSMapBuild build, int x, int y)
    {
        _mapBuild = build;
        _selectShow = false;
        _cantSelectShow = false;
        _mapTileData = new CSMapTile();
        _mapTileData._posX = x;
        _mapTileData._posY = y;
    }

    void HideAll()
    {
        _pathShow = false;
        _blockShow = false;
        _tileNameShow = false;
        _coverShow = false;
        _hotPointShow = false;
        _AsiteShow = false;
        _BsiteShow = false;
        _CTspawnShow = false;
        _TspawnShow = false;
    }

    public void ShowSelect(bool value)
    {
        HideAll();
        _selectShow = value;
        SetVisible();
    }

    public void ShowCantSelect(bool value)
    {
        HideAll();
        _cantSelectShow = value;
        SetVisible();
    }

    void SetVisible()
    {
        if(_mapBuildEditor!=null)
        {
            Utility.SetActive(_pathFind, _pathFindShow && _mapBuildEditor._showVisible.isOn);

            Utility.SetActive(_select, _selectShow );
            Utility.SetActive(_cantSelect, _cantSelectShow);
            Utility.SetActive(_path, _pathShow && _mapBuildEditor._showPath.isOn);
            Utility.SetActive(_block, _blockShow && _mapBuildEditor._showBlock.isOn);
            Utility.SetActive(_tileName, _tileNameShow);
            Utility.SetActive(_cover, _coverShow && _mapBuildEditor._showCover.isOn);
            Utility.SetActive(_hotPoint, _hotPointShow && _mapBuildEditor._showHotPoint.isOn);

            Utility.SetActive(_Asite, _AsiteShow && _mapBuildEditor._showASite.isOn);
            Utility.SetActive(_Bsite, _BsiteShow && _mapBuildEditor._showBSite.isOn);
            Utility.SetActive(_CTspawn, _CTspawnShow && _mapBuildEditor._showCTSpawn.isOn);
            Utility.SetActive(_Tspawn, _TspawnShow && _mapBuildEditor._showTSpawn.isOn);
        }
        else if(_mapSetting!=null)
        {
            Utility.SetActive(_select, _selectShow);
            Utility.SetActive(_cantSelect, _cantSelectShow);
            Utility.SetActive(_path, _pathShow && _mapSetting._pathBrush);
            Utility.SetActive(_block, _blockShow && _mapSetting._blockBrush);
            Utility.SetActive(_tileName, _tileNameShow);
            Utility.SetActive(_cover, _coverShow && _mapSetting._coverBrush);
            Utility.SetActive(_hotPoint, _hotPointShow && _mapSetting._hotpointBrush);

            Utility.SetActive(_Asite, _AsiteShow && _mapSetting._AsiteBrush);
            Utility.SetActive(_Bsite, _BsiteShow && _mapSetting._BsiteBrush);
            Utility.SetActive(_CTspawn, _CTspawnShow && _mapSetting._CTSpawnBrush);
            Utility.SetActive(_Tspawn, _TspawnShow && _mapSetting._TSpawnBrush);
        }
        else
        {
            Utility.SetActive(_select, _selectShow);
            Utility.SetActive(_cantSelect, _cantSelectShow);
            Utility.SetActive(_path, _pathShow);
            Utility.SetActive(_block, _blockShow);
            Utility.SetActive(_tileName, _tileNameShow);
            Utility.SetActive(_cover, _coverShow);
            Utility.SetActive(_hotPoint, _hotPointShow);

            Utility.SetActive(_Asite, _AsiteShow);
            Utility.SetActive(_Bsite, _BsiteShow);
            Utility.SetActive(_CTspawn, _CTspawnShow);
            Utility.SetActive(_Tspawn, _TspawnShow);
        }
     
    }

    void Update()
    {
        HideAll();

        if (_mapTileData._path == CSMapTilePath.Path)
        {
            _pathShow = true;
        }
        else if (_mapTileData._path == CSMapTilePath.Block)
        {
            _blockShow = true;
        }

        if(_mapTileData._name == CSMapTileName.ASide)
        {
            _AsiteShow = true;
        }
        else if (_mapTileData._name == CSMapTileName.BSide)
        {
            _BsiteShow = true;
        }
        else if (_mapTileData._name == CSMapTileName.CTSpawn)
        {
            _CTspawnShow = true;
        }
        else if (_mapTileData._name == CSMapTileName.TSpawn)
        {
            _TspawnShow = true;
        }

        foreach (var type in _mapTileData._types)
        {
            if (type == CSMapTileType.Cover)
                _coverShow = true;
            else if (type == CSMapTileType.HotPoint)
                _hotPointShow = true;
        }

        SetVisible();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!_bPointerEnterHandler)
            return;

        HideAll();
        _selectShow = true;
        SetVisible();
        if (OnActionPointerEnter != null)
            OnActionPointerEnter(_mapTileData);

        if (_mapBuild == null)
            return;

        if (_mapBuild._UIFpsMapBuild._isBrushing)
        {
            if (_mapBuild._UIFpsMapBuild._pathBrush)
            {
                _mapTileData._path = CSMapTilePath.Path;
            }
            else if (_mapBuild._UIFpsMapBuild._blockBrush)
            {
                _mapTileData._path = CSMapTilePath.Block;
            }
            else if (_mapBuild._UIFpsMapBuild._coverBrush)
            {
                if (!_mapTileData._types.Contains(CSMapTileType.Cover))
                    _mapTileData._types.Add(CSMapTileType.Cover);
            }
            else if (_mapBuild._UIFpsMapBuild._hotpointBrush)
            {
                if (!_mapTileData._types.Contains(CSMapTileType.HotPoint))
                    _mapTileData._types.Add(CSMapTileType.HotPoint);
            }
            else if (_mapBuild._UIFpsMapBuild._AsiteBrush)
            {
                _mapTileData._name = CSMapTileName.ASide;
            }
            else if (_mapBuild._UIFpsMapBuild._BsiteBrush)
            {
                _mapTileData._name = CSMapTileName.BSide;
            }
            else if (_mapBuild._UIFpsMapBuild._CTSpawnBrush)
            {
                _mapTileData._name = CSMapTileName.CTSpawn;
            }
            else if (_mapBuild._UIFpsMapBuild._TSpawnBrush)
            {
                _mapTileData._name = CSMapTileName.TSpawn;
            }

        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!_bPointerExitHandler)
            return;

        HideAll();
        _selectShow = false;
        SetVisible();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_bPointerClickHandler)
            return;

        if ( eventData.button == PointerEventData.InputButton.Left)
        {
            if (_mapBuild == null)
                return;

            if (_mapBuild._UIFpsMapBuild._isBrush)
            {
                if (_mapBuild._UIFpsMapBuild._pathBrush)
                {
                    _mapTileData._path = CSMapTilePath.Path;
                }
                else if (_mapBuild._UIFpsMapBuild._blockBrush)
                {
                    _mapTileData._path = CSMapTilePath.Block;
                }
                else if (_mapBuild._UIFpsMapBuild._coverBrush)
                {
                    if (!_mapTileData._types.Contains(CSMapTileType.Cover))
                        _mapTileData._types.Add(CSMapTileType.Cover);
                }
                else if (_mapBuild._UIFpsMapBuild._hotpointBrush)
                {
                    if (!_mapTileData._types.Contains(CSMapTileType.HotPoint))
                        _mapTileData._types.Add(CSMapTileType.HotPoint);
                }
                else if (_mapBuild._UIFpsMapBuild._AsiteBrush)
                {
                    _mapTileData._name = CSMapTileName.ASide;
                }
                else if (_mapBuild._UIFpsMapBuild._BsiteBrush)
                {
                    _mapTileData._name = CSMapTileName.BSide;
                }
                else if (_mapBuild._UIFpsMapBuild._CTSpawnBrush)
                {
                    _mapTileData._name = CSMapTileName.CTSpawn;
                }
                else if (_mapBuild._UIFpsMapBuild._TSpawnBrush)
                {
                    _mapTileData._name = CSMapTileName.TSpawn;
                }
            }
            else
            {
                if (OnActionClick != null)
                    OnActionClick(_mapTileData);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (_mapBuild == null)
                return;

            if (OnActionClick != null)
                OnActionClickRight(_mapTileData);
        }

    }
}
