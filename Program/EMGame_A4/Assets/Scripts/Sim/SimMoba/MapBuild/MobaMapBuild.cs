using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

[ExecuteInEditMode]
public class MobaMapBuild : MonoBehaviour  {

    public MobaCoreMap _map;
    public GameObject _cell;
    public MobaMapTileBuild[,] _tiles;


    private AStarUtils aStarUtils;
    private AStarNode beginNode;

    void OnEnable()
    {
        _map = MobaCoreMap.LoadMapData(_map._mapName);
        _map.Init();

        if (_map._mapTiles==null || _map._mapTiles.Length==0)
        {
            _map._mapTiles = new MobaCoreMapTile[_map._columnCount,_map._rowCount];
        }

        if (_tiles == null || _tiles.Length == 0)
            _tiles = new MobaMapTileBuild[_map._columnCount, _map._rowCount];

        Texture2D tex = GetComponent<Image>().sprite.texture;

        aStarUtils = new AStarUtils(_map._columnCount, _map._rowCount);

        for (int y = 0; y < _map._rowCount; y++)
        {
            for (int x = 0; x < _map._columnCount; x++)
            {
                AStarUnit aStarUnit = new AStarUnit();

                int tx = (int)((float)tex.width * ((float)x + 0.5f) / (float)_map._columnCount);
                int ty = (int)((float)tex.height * ((float)y + 0.5f) / (float)_map._rowCount);

                string name = "tile" + x.ToString() + "_" + y.ToString();
                Transform tileObj = this.transform.parent.transform.Find(name);
                if (tileObj != null )
                {
                    _tiles[x, y] = tileObj.gameObject.GetComponent<MobaMapTileBuild>();
                }


                Color color = tex.GetPixel(tx, ty);
                if (color.a == 0 || color.g < 0.1f)
                {
                    if (_tiles[x, y] != null)
                        DestroyImmediate(_tiles[x, y]);

                    aStarUnit.isPassable = false;
                    this.aStarUtils.GetNode(x, y).AddUnit(aStarUnit);
                    continue;
                }

                aStarUnit.isPassable = true;
                this.aStarUtils.GetNode(x, y).AddUnit(aStarUnit);

                if (_tiles[x, y] == null)
                {
                    _tiles[x, y] = GameObject.Instantiate(_cell).gameObject.GetComponent<MobaMapTileBuild>();
                    _tiles[x, y].transform.SetParent(this.transform.parent.transform);
                }

                MobaMapTileBuild tilebuild = _tiles[x, y];
                tilebuild._tileData._tileType = MobaCoreMapTileType.Path;
                tilebuild.transform.SetParent(this.transform.parent.transform);

                tilebuild.gameObject.SetActive(true);
                tilebuild.gameObject.name = "tile" + x.ToString() +"_"+ y.ToString();
                tilebuild.transform.localScale = new Vector3(1f / _map._columnCount, 1f / _map._rowCount, 1);

                float mapwidth = this.GetComponent<RectTransform>().rect.width;
                float mapheight = this.GetComponent<RectTransform>().rect.height;
                float cellWidth = mapwidth / _map._columnCount;
                float cellHeight = mapheight / _map._rowCount;
                float dx = x * cellWidth - mapwidth / 2 + cellWidth / 2;
                float dy = y * cellHeight - mapheight / 2 + cellHeight / 2;
                tilebuild.transform.localPosition = new Vector3(dx, dy, 0);
                tilebuild.transform.localRotation = Quaternion.identity;


                //设置数据
                tilebuild._mapBuild = this;
                tilebuild._tileData._tileType = MobaCoreMapTileType.Path;
                tilebuild._tileData._posX = x;
                tilebuild._tileData._posY = y;

                //读取数据 如果_map有数据
                if (_map._mapTiles[x,y] !=null)
                {
                    tilebuild._tileData = _map._mapTiles[x,y];
                }
            }
        }
    }


    #if UNITY_EDITOR
 
    void OnDisable()
    {
        for (int y = 0; y < _map._rowCount; y++)
        {
            for (int x = 0; x < _map._columnCount; x++)
            {
                if (_tiles[x, y] == null)
                {
                    continue;
                }
                MobaMapTileBuild tilebuild = _tiles[x, y];
                _map._mapTiles[x,y] = tilebuild._tileData;
            }
        }

        MobaCoreMap.SaveMapData(_map);

        for (int y = 0; y < _map._rowCount; y++)
        {
            for (int x = 0; x < _map._columnCount; x++)
            {
                string name = "tile" + x.ToString() + "_" + y.ToString();
           
                Transform tileObj = this.transform.parent.transform.Find(name);
                if (tileObj != null)
                {
                    //DestroyImmediate(tileObj.gameObject);
                }
            }
        }
    }
#endif


    void Update()
    {
        /*  if (Input.GetMouseButtonDown(0))
          {
              Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

              float dist = Camera.main.farClipPlane - Camera.main.nearClipPlane;

              RaycastHit2D raycastHit = Physics2D.Raycast(ray.origin, ray.direction, dist);



              if (raycastHit.collider!=null && raycastHit.collider.gameObject.tag == "MapTile")
              {
                  MobaMapTileBuild tile = raycastHit.collider.gameObject.GetComponent<MobaMapTileBuild>();
                  this.FindPath(tile._tileData._posX, tile._tileData._posY);
              }

          }*/

        if (Input.GetMouseButtonDown(0))
        {
            PointerEventData pointer = new PointerEventData(EventSystem.current);
            pointer.position = Input.mousePosition;

            List<RaycastResult> raycastResults = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, raycastResults);

            if (raycastResults.Count > 0)
            {
                if (raycastResults[0].gameObject.tag == "MapTile")
                {
                    MobaMapTileBuild tile = raycastResults[0].gameObject.GetComponent<MobaMapTileBuild>();
                    this.FindPath(tile._tileData._posX, tile._tileData._posY);
                }
            }
        }

    }

    public void FindPath(int x, int y)
    {
        AStarNode endNode = this.aStarUtils.GetNode(x, y);

        if (this.beginNode == null)
        {
            this.beginNode = endNode;
            return;
        }

    
        foreach (var xxObject in this._tiles)
        {
            if(xxObject!=null)
                xxObject.gameObject.GetComponent<Image>().color = Color.white;
        }

        if (endNode != null && endNode.walkable)
        {
            System.DateTime dateTime = System.DateTime.Now;

            IList<AStarNode> pathList = this.aStarUtils.FindPath(this.beginNode, endNode);

            System.DateTime currentTime = System.DateTime.Now;

            System.TimeSpan timeSpan = currentTime.Subtract(dateTime);

            Debug.Log(timeSpan.Seconds + "秒" + timeSpan.Milliseconds + "毫秒");

            if (pathList != null && pathList.Count > 0)
            {
                foreach (AStarNode nodeItem in pathList)
                {
                    _tiles[nodeItem.nodeX, nodeItem.nodeY].GetComponent<Image>().color = Color.red;
                }
            }
            this.beginNode = endNode;
        }
    }

}
