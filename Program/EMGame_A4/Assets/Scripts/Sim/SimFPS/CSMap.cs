using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

[Serializable]
public class CSMap {

    public int _id;
    public string _mapName = "";
    public int _xUnit = 40;
    public int _yUnit = 40;
    public List<CSMapTile> _mapTilesSave = new List<CSMapTile>();
    public List<CSTeamTactic> _ctTactics = new List<CSTeamTactic>();
    public List<CSTeamTactic> _tTactics = new List<CSTeamTactic>();


    [NonSerialized]
    public CSMapTile[,] _mapTiles;
    [NonSerialized]
    public AStarUtils _aStarUtils;

    public CSMap()
    {

    }

    public CSMap(int x,int y)
    {
        _xUnit = x;
        _yUnit = y;
    }

    public void TicksMap()
    {
        //bool initVisible = false;
        //foreach (var mapTile in _mapTilesSave)
        //{
        //    if(mapTile.EndSmoke())
        //    {
        //        initVisible = true;
        //    }
        //}

        //if(initVisible)
        //{
        //    VisibleInit();
        //}
    }

    public void Save()
    {
        _mapTilesSave = new List<CSMapTile>();
        foreach(var mapTile in _mapTiles)
        {
            if(mapTile!=null && mapTile._path == CSMapTilePath.Path)
            {
                _mapTilesSave.Add(mapTile);
            }
        }
    }

    public void Init()
    {
        _mapTiles = new CSMapTile[_xUnit,_yUnit];

        //_tTactics = LoatTacticData("dust2", "t");
        //_ctTactics = LoatTacticData("dust2", "ct");

        if (_mapTilesSave!=null)
        {
            foreach (var mapTile in _mapTilesSave)
            {
                _mapTiles[mapTile._posX , mapTile._posY] = mapTile;
                _mapTiles[mapTile._posX, mapTile._posY]._weapons = new List<int>();
            }

            InitPath();
            VisibleInit();
        }
    }


    public static List<CSTeamTactic> LoatTacticData(string mapName, string tacticType)
    {

        string dataPath = GameConst.GameFpsMapDataFilePath;

        string fileName = "file://" + Path.Combine(dataPath, mapName + "_tactics" + "_" + tacticType).Replace('/'
               , Path.DirectorySeparatorChar);

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        MemoryStream fStream = null;
        fStream = new MemoryStream(www.bytes);

        List<CSTeamTactic> tactics = new List<CSTeamTactic>();
        try
        {
            if (fStream.Length > 0)
            {
                BinaryFormatter binFormat = new BinaryFormatter();//鍒涘缓浜岃繘鍒跺簭鍒楀寲鍣�
                tactics = (List<CSTeamTactic>)binFormat.Deserialize(fStream);//鍙嶅簭鍒楀寲瀵硅薄
            }

        }
        catch (SerializationException e)
        {
            Utility.LogError("Failed to deserialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }

        return tactics;
    }

    public void VisibleInit()
    {
        foreach (var mapTile in _mapTilesSave)
        {
            mapTile.InitVisible(this);
        }
    }

    public void RoundInit()
    {
        foreach (var mapTile in _mapTiles)
        {
            if (null != mapTile && mapTile._weapons.Count > 0)
            {
                mapTile._weapons.Clear();
            }
        }
    }

    void InitPath()
    {
        this._aStarUtils = new AStarUtils(this._xUnit, this._yUnit);

        for(int y=0;y<this._yUnit; y++)
            for(int x=0;x<this._xUnit; x++)
            {
                CSMapTile tile = this._mapTiles[x,y];
                AStarUnit aStarUnit = new AStarUnit();

                if (tile == null || tile._path == CSMapTilePath.Block)
                    aStarUnit.isPassable = false;
                else aStarUnit.isPassable = true;

                this._aStarUtils.GetNode(x, y).AddUnit(aStarUnit);
            }

    }


    public Vector3 GetMapPosition(Vector2 mapPos)
    {
        return new Vector3((mapPos.x-_xUnit/2)/ ((float)_xUnit/40), (mapPos.y - _yUnit / 2) / ((float)_yUnit / 40), 0);
    }

    public List<CSMapTile> GetMapTile(CSMapTile nowPosition, CSMapTileType type)
    {
        List<CSMapTile> all = _mapTilesSave.Where(n =>n._types.Contains(type)).ToList<CSMapTile>();

        if(all==null)
        {
            all = new List<CSMapTile>();
        }

        for(int i= all.Count-1;i>=0;i--)
        {
            if (!CanSee(nowPosition.MapPosition, all[i].MapPosition))
                all.RemoveAt(i);
        }
        return all;
    }

    public List<CSMapTile> GetMapTile(CSMapTileName name)
    {
        return _mapTilesSave.Where(n => n._name == name).ToList<CSMapTile>();
    }

    public List<CSMapTile> GetMapTile(CSMapTileType type)
    {
        return _mapTilesSave.Where(n => n._types.Contains(type)).ToList<CSMapTile>();
    }

    public CSMapTile GetRandomSpawnTile(CSTeamSide side,System.Random random)
    {
        if(side == CSTeamSide.CT)
        {
            List<CSMapTile> tiles = GetMapTile(CSMapTileName.CTSpawn);

            if (tiles.Count == 0)
                return null;

            if(random==null)
                return tiles[UnityEngine.Random.Range(0, tiles.Count)];
            else
                return tiles[Utility.Random(random,0, tiles.Count)];
        }
        else
        {
            List<CSMapTile> tiles = GetMapTile(CSMapTileName.TSpawn);
            if (tiles.Count == 0)
                return null;

            if (random == null)
                return tiles[UnityEngine.Random.Range(0, tiles.Count)];
            else
                return tiles[Utility.Random(random, 0, tiles.Count)];
        }

    }

    public CSTeamTactic GetTactic(int id, int side)
    {
        if (side == 0)
        {
            for (int i = 0; i < _ctTactics.Count; i++)
            {
                if (_ctTactics[i]._id == id)
                    return _ctTactics[i];
            }
        }
        else
        {
            for (int i = 0; i < _tTactics.Count; i++)
            {
                if (_tTactics[i]._id == id)
                    return _tTactics[i];
            }
        }

        return null;
    }

    public CSTeamTactic GetTactic(int id)
    {
        for (int i = 0; i < _ctTactics.Count; i++)
        {
            if (_ctTactics[i]._id == id)
                return _ctTactics[i];
        }
  
        for (int i = 0; i < _tTactics.Count; i++)
        {
            if (_tTactics[i]._id == id)
                return _tTactics[i];
        }

        return null;
    }

    public bool CanSee(Vector2 p1,Vector2 p2)
    {
        CSMapTile tile = _mapTiles[(int)p1.x, (int)p1.y];

        if (null == tile) return false;

        for (int i = 0; i < tile._visible.Count; i++)
        {
            if ((int)p2.x == (int)tile._visible[i].x && (int)p2.y == (int)tile._visible[i].y)
            {
                return true;
            }
        }
        return false;
    }


    public static void SaveMapData(CSMap map , string dataPath, string mapName)
    {
        string fileName = Path.Combine(dataPath, mapName).Replace('/'
          , Path.DirectorySeparatorChar);

        Stream fStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);

        try
        {
            BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
            binFormat.Serialize(fStream, map);

            ////使用二进制反序列化对象 测试
            fStream.Position = 0;//重置流位置
            CSMap loadMap = (CSMap)binFormat.Deserialize(fStream);//反序列化对象
            fStream.Position = 0;//重置流位置
        }
        catch (SerializationException e)
        {
            Console.WriteLine("Failed to serialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }
    }

    public static CSMap LoadMapData(string dataPath, string mapName)
    {
        string fileName = "file://" + Path.Combine(dataPath, mapName).Replace('/'
               , Path.DirectorySeparatorChar);

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        MemoryStream fStream = null;
        fStream = new MemoryStream(www.bytes);

        CSMap map = new CSMap();
        try
        {
            if (fStream.Length > 0)
            {
                BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
                map = (CSMap)binFormat.Deserialize(fStream);//反序列化对象
            }

        }
        catch (SerializationException e)
        {
            Utility.LogError("Failed to deserialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }

        return map;
    }

    public IList<AStarNode> BuildPath(Vector2 start, Vector2 end)
    {
        AStarNode startNode = this._aStarUtils.GetNode((int)start.x, (int)start.y);
        AStarNode endNode = this._aStarUtils.GetNode((int)end.x, (int)end.y);
        IList<AStarNode> path = this._aStarUtils.FindPath(startNode, endNode);

        if (path == null)
        {
            Debug.LogError("路径不可达：" + start.ToString("0F") + "====>" + end.ToString("0F"));
        }

        return path;
    }

    public bool IsVisible(Vector2 start,Vector2 end)
    {
        if (start.x < 0 || start.x >= _xUnit)
            return false;
        if(end.x <0 | end.x >= _xUnit)
            return false;
        if (start.y < 0 || start.y >= _yUnit)
            return false;
        if (end.y < 0 | end.y >= _yUnit)
            return false;



        int indexX = (int)start.x;
        int indexY = (int)start.y;

        if (_mapTiles[indexX, indexY] == null || _mapTiles[indexX, indexY]._path == CSMapTilePath.Block)
            return false;

        indexX = (int)end.x;
        indexY = (int)end.y;

        if (_mapTiles[indexX, indexY] == null || _mapTiles[indexX, indexY]._path == CSMapTilePath.Block)
            return false;

        List<Vector2> paths = supercover_line(start, end);
        foreach (var p in paths)
        {
            indexX = (int)p.x;
            indexY = (int)p.y;

            if (_mapTiles[indexX, indexY] == null || _mapTiles[indexX, indexY]._path == CSMapTilePath.Block) //|| _mapTiles[indexX, indexY]._smoking)
                return false;
        }
        return true;
    }

    public List<Vector2> GetPath(Vector2 start,Vector2 end)
    {
        List<Vector2> path = new List<Vector2>();

        int startX = start.x <= end.x ? (int)start.x : (int)end.x;
        int endX = start.x > end.x ? (int)start.x : (int)end.x;
        int startY = start.y <= end.y ? (int)start.y : (int)end.y;
        int endY = start.y > end.y ? (int)start.y : (int)end.y;

        for (int x= startX; x<= endX;x++)
        {
            for (int y = startY; y <= endY; y++)
            {
                path.Add(new Vector2(x, y));
            }
        }
         
        return path;
    }

    List<Vector2> supercover_line(Vector2 p0, Vector2 p1)
    {
        float dx = p1.x - p0.x, dy = p1.y - p0.y;
        float nx = Math.Abs(dx), ny = Math.Abs(dy);
        float sign_x = dx > 0 ? 1 : -1, sign_y = dy > 0 ? 1 : -1;

        Vector2 p = new Vector2(p0.x, p0.y);
        List<Vector2> points = new List<Vector2>();
        points.Add(p0);

        for (int ix = 0, iy = 0; ix < nx || iy < ny;)
        {
            if ((0.5 + ix) / nx == (0.5 + iy) / ny)
            {
                // next step is diagonal
                p.x += sign_x;
                p.y += sign_y;
                ix++;
                iy++;
            }
            else if ((0.5 + ix) / nx < (0.5 + iy) / ny)
            {
                // next step is horizontal
                p.x += sign_x;
                ix++;
            }
            else
            {
                // next step is vertical
                p.y += sign_y;
                iy++;
            }
            points.Add(new Vector2(p.x, p.y));
        }
        return points;
    }

    /// <summary>
    /// 地图数据是否有效
    /// </summary>
    /// <returns></returns>
    public bool IsAviable()
    {
        if (GetRandomSpawnTile(CSTeamSide.CT, null) == null)
            return false;

        if (GetRandomSpawnTile(CSTeamSide.T, null) == null)
            return false;

        if (GetMapTile(CSMapTileName.ASide).Count == 0 && GetMapTile(CSMapTileName.BSide).Count == 0)
            return false;


        List<CSMapTile> sideCoverA = GetMapTile(GetMapTile(CSMapTileName.ASide)[0], CSMapTileType.Cover);
        if (sideCoverA.Count == 0)
            return false;

        List<CSMapTile> sideCoverB = GetMapTile(GetMapTile(CSMapTileName.BSide)[0], CSMapTileType.Cover);
        if (sideCoverB.Count == 0)
            return false;

        return true;
    }
}
