using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

[ExecuteInEditMode]
public class CSMapBuild : MonoBehaviour//, IPointerDownHandler, IPointerUpHandler
{
    public Image _mapImage;
    public CSMapTileBuild _cell;
    public RectTransform _container;

    private CSMapTileBuild[,] _tiles;
    public UIFpsMapEditorMapBuild _UIFpsMapBuild;
    private UIFpsMapEditorSelect.CfgFpsMap _cfgFpsMap;
    private CSMapTile _lastPoint;
    private CSMapTile _currentPoint;
    public AStarUtils _aStarUtils;

    void OnClickTile(CSMapTile csmapTile)
    {
        if (!_UIFpsMapBuild._setting.activeSelf)
            _UIFpsMapBuild.ShowSetting(csmapTile);
    }

    void OnClickTileRight(CSMapTile csmapTile)
    {
        _lastPoint = _currentPoint;
        _currentPoint = csmapTile;

        if(_lastPoint!=null && _currentPoint!=null)
        {
            this._aStarUtils = new AStarUtils(this._cfgFpsMap.xUnit, this._cfgFpsMap.yUnit);

            for (int y = 0; y < this._cfgFpsMap.yUnit; y++)
                for (int x = 0; x < this._cfgFpsMap.xUnit; x++)
                {
                    CSMapTileBuild tile = this._tiles[x, y];
                    AStarUnit aStarUnit = new AStarUnit();

                    if (tile == null || tile._mapTileData._path == CSMapTilePath.Block)
                        aStarUnit.isPassable = false;
                    else aStarUnit.isPassable = true;

                    this._aStarUtils.GetNode(x, y).AddUnit(aStarUnit);
                }

            IList<AStarNode> paths = BuildPath(new Vector2(_lastPoint._posX, _lastPoint._posY), new Vector2(_currentPoint._posX, _currentPoint._posY));

            foreach (var t in this._tiles)
            {
                t._pathFindShow = false;
            }

            if (paths!=null)
            {
                foreach(var p in paths)
                {
                    this._tiles[p.nodeX, p.nodeY]._pathFindShow = true;
                }
            }
        }
    }

    public IList<AStarNode> BuildPath(Vector2 start, Vector2 end)
    {
        AStarNode startNode = this._aStarUtils.GetNode((int)start.x, (int)start.y);
        AStarNode endNode = this._aStarUtils.GetNode((int)end.x, (int)end.y);
        IList<AStarNode> path = this._aStarUtils.FindPath(startNode, endNode);

        if (path == null)
        {
            Debug.Log("路径不可达：" + start.ToString("0F") + "====>" + end.ToString("0F"));
        }

        return path;
    }

    void OnPointerEnterTile(CSMapTile csmapTile)
    {
        if(!_UIFpsMapBuild._setting.activeSelf)
            _UIFpsMapBuild.ShowInfo(csmapTile);
    }

    public void Init(UIFpsMapEditorSelect.CfgFpsMap cfgFpsMap, UIFpsMapEditorMapBuild UIFpsMapBuild)
    {
        if (_container == null)
        {
            return;
        }

        for (int x = 0; x < _container.transform.childCount; x++)
        {
            //Destroy(_container.transform.GetChild(x).gameObject);
            Utility.SetActive(_container.transform.GetChild(x).gameObject, false);
        }

        _UIFpsMapBuild = UIFpsMapBuild;
        _cfgFpsMap = cfgFpsMap;

        string dataPath = GameConst.GameFpsMapDataEditFilePath;
        string path = Path.Combine(dataPath, _cfgFpsMap.mapImageName).Replace('/'
               , Path.DirectorySeparatorChar);
        string fileName = "file://" + path;

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }
        if (null != www.texture && www.error == null)
        {
            Sprite sp = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width - 1, www.texture.height - 1), Vector2.zero);
            _mapImage.sprite = sp;
        }

        if (_cfgFpsMap.mapData._mapTiles == null || _cfgFpsMap.mapData._mapTiles.Length == 0)
        {
            _cfgFpsMap.mapData._mapTiles = new CSMapTile[_cfgFpsMap.mapData._xUnit, _cfgFpsMap.mapData._yUnit];
        }

        this._tiles = new CSMapTileBuild[_cfgFpsMap.mapData._xUnit, _cfgFpsMap.mapData._yUnit];

        float totalWidth = _container.sizeDelta.x;
        float totalHeight = _container.sizeDelta.y;

        int widthUnit = _cfgFpsMap.mapData._xUnit;
        int heightUnit = _cfgFpsMap.mapData._yUnit;

        for (int y = 0; y < heightUnit; y++)
        {
            for (int x = 0; x < widthUnit; x++)
            {
                CSMapTileBuild cell = null;
                if (y * widthUnit + x < _container.transform.childCount)
                {
                    cell = _container.transform.GetChild(y * widthUnit + x).GetComponent<CSMapTileBuild>();
                }

                if (cell == null)
                    cell = GameObject.Instantiate(_cell);

                cell.name = x.ToString() + "_" + y.ToString();
                cell.transform.SetParent(this._container.transform);
                cell.transform.localPosition = Vector3.zero;
                cell.transform.localScale = Vector3.one;
                cell.GetComponent<RectTransform>().sizeDelta = new Vector2(totalWidth / widthUnit, totalHeight / heightUnit);


                cell.GetComponent<RectTransform>().anchoredPosition = new Vector2(x * totalWidth / widthUnit - totalWidth / 2 + totalWidth / widthUnit / 2, y * totalHeight / heightUnit - totalHeight / 2 + totalHeight / heightUnit / 2);

                cell.Init(this, x, y);
                cell.OnActionClick = OnClickTile;
                cell.OnActionClickRight = OnClickTileRight;
                cell.OnActionPointerEnter = OnPointerEnterTile;
                cell.gameObject.SetActive(true);

                this._tiles[x, y] = cell;

                //读取数据 如果_map有数据
                if (_cfgFpsMap.mapData._mapTiles[x, y] != null)
                {
                    this._tiles[x, y]._mapTileData = _cfgFpsMap.mapData._mapTiles[x, y];
                }

                this._tiles[x, y]._mapTileData.InitVisible(_cfgFpsMap.mapData);
            }
        }
    }

    public CSMap Save()
    {
        for (int y = 0; y < _cfgFpsMap.mapData._yUnit; y++)
        {
            for (int x = 0; x < _cfgFpsMap.mapData._xUnit; x++)
            {
                if (_tiles[x, y] == null)
                {
                    continue;
                }
                CSMapTileBuild tilebuild = _tiles[x, y];
                _cfgFpsMap.mapData._mapTiles[x, y] = tilebuild._mapTileData;
            }
        }

        _cfgFpsMap.mapData.Save();

        return _cfgFpsMap.mapData;
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (_UIFpsMapBuild == null)
                return;

            _UIFpsMapBuild._isBrushing = false;
            if (_UIFpsMapBuild._isBrush)
            {
                _UIFpsMapBuild._isBrushing = true;
            }
        }

        if (Input.GetButtonUp("Fire1"))
        {
            if (_UIFpsMapBuild == null)
                return;

            _UIFpsMapBuild._isBrushing = false;
        }
    }

    //public void OnPointerDown(PointerEventData eventData)
    //{
    //    if (_UIFpsMapBuild == null)
    //        return;

    //    _UIFpsMapBuild._isBrushing = false;
    //    if (_UIFpsMapBuild._isBrush)
    //    {
    //        _UIFpsMapBuild._isBrushing = true;
    //    }
    //}

    //public void OnPointerUp(PointerEventData eventData)
    //{
    //    if (_UIFpsMapBuild == null)
    //        return;

    //    _UIFpsMapBuild._isBrushing = false;
    //}

}
