using UnityEngine;
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Collections.Generic;

public enum MobaCoreMapTileType
{
    Block,
    Path
}

public enum MobaCoreMapPositionType
{
    Lane,
    Jungle
}

[Serializable]
public class MobaCoreMapTile
{
    public MobaCoreMapTileType _tileType;
    public MobaCoreMapPositionType _positionType;
    public int _side;
    public int _posX;
    public int _posY;

    [NonSerialized]
    public bool[] _visionSide;

    [NonSerialized]
    public List<MobaCoreActor> _actors;

    public void Init()
    {
        _visionSide = new bool[2];
        _actors = new List<MobaCoreActor>();
    }
}

[Serializable]
public class MobaCoreMap
{
    /// <summary>
    /// 地图数据
    /// </summary>
    public string _mapName;
    public int _rowCount = 18;
    public int _columnCount = 18;
    public List<MobaCoreMapTile> _mapTilesSave;

    /// <summary>
    /// 地图数据存放路径
    /// </summary>
    public static string MobaMapDataFilePath
    {
        get
        {
            string dataPath = Application.streamingAssetsPath + "/MobaMapDataFile";
            return dataPath;
        }
    }

    /// <summary>
    /// 地图载入后数据
    /// </summary>
    [NonSerialized]
    public MobaCoreMapTile[,] _mapTiles;
    [NonSerialized]
    public AStarUtils[] _aStarUtils;
    [NonSerialized]
    public Dictionary<MobaCoreLane, Vector2[]> _lanePath;

    /// <summary>
    /// 塔
    /// </summary>
    [NonSerialized]
    public Dictionary<MobaCoreTowerType, MobaCoreTower>[] _towers;
    /// <summary>
    /// 泉水
    /// </summary>
    [NonSerialized]
    public MobaCoreActor[] _fountains;

    /// <summary>
    /// 中立怪物
    /// </summary>
    [NonSerialized]
    public Dictionary<MobaCoreMonsterType, MobaCoreMonster>[] _monsters;

    /// <summary>
    /// 小兵管理器
    /// </summary>
    [NonSerialized]
    public MobaCoreCreepManager _creepManager;

    [NonSerialized]
    public MobaCoreGame _game;

    #region Init

    public void Init(MobaCoreGame mobagame = null)
    {
        _game = mobagame;

        _mapTiles = new MobaCoreMapTile[_columnCount, _rowCount];
        _mapTiles[0, 0] = new MobaCoreMapTile();
        _mapTiles[0, 0]._posX = 0;
        _mapTiles[0, 0]._posY = 0;
        _mapTiles[0, 0]._side = 0;
        _mapTiles[0, 0]._tileType = MobaCoreMapTileType.Path;
        _mapTiles[0, 0].Init();

        _mapTiles[17, 17] = new MobaCoreMapTile();
        _mapTiles[17, 17]._posX = 17;
        _mapTiles[17, 17]._posY = 17;
        _mapTiles[17, 17]._side = 1;
        _mapTiles[17, 17]._tileType = MobaCoreMapTileType.Path;
        _mapTiles[17, 17].Init();


        _fountains = new MobaCoreActor[2];
        _fountains[0] = new MobaCoreActor();
        _fountains[0]._side = 0;
        _fountains[0]._posX = 0;
        _fountains[0]._posY = 0;
        _fountains[1] = new MobaCoreActor();
        _fountains[1]._side = 1;
        _fountains[1]._posX = 17;
        _fountains[1]._posY = 17;


        if (_mapTilesSave != null)
        {
            foreach (var mapTile in _mapTilesSave)
            {
                _mapTiles[mapTile._posX, mapTile._posY] = mapTile;
                _mapTiles[mapTile._posX, mapTile._posY].Init();
            }

            InitPath();
            InitLine();
            InitTower();
            InitMonsters();

            UpdateAStarMap();
        }
    }

    /// <summary>
    /// 初始化寻路
    /// </summary>
    /// <returns></returns>
    void InitPath()
    {
        this._aStarUtils = new AStarUtils[2];

        for (int i = 0; i < 2; i++)
        {
            _aStarUtils[i] = new AStarUtils(this._columnCount, this._rowCount, false);

            for (int y = 0; y < this._rowCount; y++)
            {
                for (int x = 0; x < this._columnCount; x++)
                {
                    MobaCoreMapTile tile = this._mapTiles[x, y];
                    AStarUnit aStarUnit = new AStarUnit();

                    if (tile == null || tile._tileType == MobaCoreMapTileType.Block)
                        aStarUnit.isPassable = false;
                    else aStarUnit.isPassable = true;

                    this._aStarUtils[i].GetNode(x, y).AddUnit(aStarUnit);
                }
            }
        }
    }

    /// <summary>
    /// 初始化线上路径
    /// </summary>
    /// <returns></returns>
    void InitLine()
    {
        _lanePath = new Dictionary<MobaCoreLane, Vector2[]>();

        Vector2[] _topPath = new Vector2[27];
        for (int i = 1; i <= 12; i++)
        {
            _topPath[i - 1] = new Vector2(1, i);
        }

        _topPath[12] = new Vector2(2, 13);
        _topPath[13] = new Vector2(3, 14);
        _topPath[14] = new Vector2(4, 15);
        for (int i = 1; i <= 12; i++)
        {
            _topPath[14 + i] = new Vector2(4 + i, 16);
        }

        Vector2[] _midPath = new Vector2[16];
        for (int i = 1; i <= 16; i++)
        {
            _midPath[i - 1] = new Vector2(i, i);
        }

        Vector2[] _bottomPath = new Vector2[27];
        for (int i = 1; i <= 12; i++)
        {
            _bottomPath[i - 1] = new Vector2(i, 1);
        }

        _bottomPath[12] = new Vector2(13, 2);
        _bottomPath[13] = new Vector2(14, 3);
        _bottomPath[14] = new Vector2(15, 4);
        for (int i = 1; i <= 12; i++)
        {
            _bottomPath[14 + i] = new Vector2(16, 4 + i);
        }

        _lanePath.Add(MobaCoreLane.TopLane, _topPath);
        _lanePath.Add(MobaCoreLane.MidLane, _midPath);
        _lanePath.Add(MobaCoreLane.BotLane, _bottomPath);
    }


    /// <summary>
    /// 初始化塔
    /// </summary>
    /// <returns></returns>
    void InitTower()
    {
        _towers = new Dictionary<MobaCoreTowerType, MobaCoreTower>[2];
        _towers[0] = new Dictionary<MobaCoreTowerType, MobaCoreTower>();
        _towers[1] = new Dictionary<MobaCoreTowerType, MobaCoreTower>();

        foreach (var e in Enum.GetValues(typeof(MobaCoreTowerType)))
        {
            _towers[0].Add((MobaCoreTowerType)e, new MobaCoreTower());
            _towers[0][(MobaCoreTowerType)e].Init(_game, 0, (MobaCoreTowerType)e);
            _towers[1].Add((MobaCoreTowerType)e, new MobaCoreTower());
            _towers[1][(MobaCoreTowerType)e].Init(_game, 1, (MobaCoreTowerType)e);
        }
    }

    /// <summary>
    /// 初始怪物
    /// </summary>
    /// <returns></returns>
    void InitMonsters()
    {
        _creepManager = new MobaCoreCreepManager();
        _creepManager.Init(_game);


        _monsters = new Dictionary<MobaCoreMonsterType, MobaCoreMonster>[2];
        _monsters[0] = new Dictionary<MobaCoreMonsterType, MobaCoreMonster>();
        _monsters[1] = new Dictionary<MobaCoreMonsterType, MobaCoreMonster>();

        foreach (var i in Enum.GetValues(typeof(MobaCoreMonsterType)))
        {
            _monsters[0].Add((MobaCoreMonsterType)i, new MobaCoreMonster());
            _monsters[0][(MobaCoreMonsterType)i].Init(_game, (MobaCoreMonsterType)i, 0, 0);

            _monsters[1].Add((MobaCoreMonsterType)i, new MobaCoreMonster());
            _monsters[1][(MobaCoreMonsterType)i].Init(_game, (MobaCoreMonsterType)i, 1, 0);
        }
    }

    #endregion

    public void Tick(int tickCount)
    {
        foreach (var tile in _mapTiles)
        {
            if (tile != null)
            {
                tile._visionSide[0] = false;
                tile._visionSide[1] = false;
            }
        }

        UpdateVisionLane();
        UpdateVisionAI();
        UpdateVisionJungle();
        UpdateVisionDelayVision();

        _creepManager.Tick(tickCount);

        foreach(var ms in _monsters)
        {
            foreach(var m in ms)
            {
                m.Value.Tick(tickCount);
            }
        }

        foreach (var ts in _towers)
        {
            foreach (var t in ts)
            {
                t.Value.Tick(tickCount);
            }
        }
    }

    public void UpdateAStarMap()
    {
        //河道关键点
        List<Vector2> riverWayUnit = new List<Vector2>() { new Vector2(5, 11), new Vector2(11, 7) };
        //野区关键点
        List<List<List<Vector2>>> jungleWayPoint = new List<List<List<Vector2>>>()
        {
            //Team 0
            new List<List<Vector2>>()
            {
                //OuterTowerTop,
                new List<Vector2>() { new Vector2(3, 10), new Vector2(4, 10)},
                //OuterTowerMid,
                new List<Vector2>() { new Vector2(5, 9), new Vector2(6, 9), new Vector2(9, 6), new Vector2(10, 6) },
                //OuterTowerBot,
                new List<Vector2>() { new Vector2(10, 4), new Vector2(10, 3), new Vector2(10, 2), new Vector2(12, 4)},
                //InnerTowerTop,
                new List<Vector2>() { new Vector2(3, 6), new Vector2(3, 10), new Vector2(4, 10)},
                //InnerTowerMid,
                new List<Vector2>() { new Vector2(4, 7), new Vector2(5, 7), new Vector2(6, 4), new Vector2(7, 4)},
                //InnerTowerBot,
                new List<Vector2>() { new Vector2(5, 3), new Vector2(6, 3), new Vector2(10, 2)},
                //InhibTowerTop,
                new List<Vector2>(),
                //InhibTowerMid,
                new List<Vector2>() { new Vector2(2, 3), new Vector2(2, 4),new Vector2(3, 4),new Vector2(3, 2),new Vector2(4, 2),new Vector2(4, 3)},
                //InhibTowerBot,
                new List<Vector2>()
            },
            //Team 1
            new List<List<Vector2>>()
            {
                //OuterTowerTop,
                new List<Vector2>() { new Vector2(7, 13), new Vector2(6, 13), new Vector2(5, 13)},
                //OuterTowerMid,
                new List<Vector2>() { new Vector2(7, 11), new Vector2(8, 11), new Vector2(9, 11), new Vector2(11, 9), new Vector2(11, 8), new Vector2(12, 9) },
                //OuterTowerBot,
                new List<Vector2>() { new Vector2(14, 8), new Vector2(14, 7)},
                //InnerTowerTop,
                new List<Vector2>() { new Vector2(11, 15), new Vector2(11, 14), new Vector2(7, 15), new Vector2(9, 13)},
                //InnerTowerMid,
                new List<Vector2>() { new Vector2(11, 14), new Vector2(11, 13), new Vector2(11, 12), new Vector2(12, 14), new Vector2(13, 10)},
                //InnerTowerBot,
                new List<Vector2>() { new Vector2(14, 9), new Vector2(15, 9), new Vector2(15, 7), new Vector2(14, 11)},
                //InhibTowerTop,
                new List<Vector2>(),
                //InhibTowerMid,
                new List<Vector2>() { new Vector2(13, 14), new Vector2(13, 15), new Vector2(14, 15),  new Vector2(14, 13), new Vector2(15, 13), new Vector2(15, 14)},
                //InhibTowerBot,
                new List<Vector2>()
            }
        };

        //优势方拥有河道通行权
        if (null != MobaGame.Instance.EventController && MobaGame.Instance.EventController.period != MobaEventController.Period.Early)
        {
            int inferiority = MobaGame.Instance.EventController.inferiority;
            foreach (var item in riverWayUnit)
            {
                _aStarUtils[1 - inferiority].GetNode((int)item.x, (int)item.y).ChangeUnitPassable(true);
                _aStarUtils[inferiority].GetNode((int)item.x, (int)item.y).ChangeUnitPassable(false);
            }
        }
        else
        {
            foreach (var item in riverWayUnit)
            {
                _aStarUtils[0].GetNode((int)item.x, (int)item.y).ChangeUnitPassable(false);
                _aStarUtils[1].GetNode((int)item.x, (int)item.y).ChangeUnitPassable(false);
            }
        }

        //根据线路情况确定可通行范围
        for (int i = 0; i < 2; i++)
        {
            //上路
            MobaCoreTower top = GetLaneFirstLiveTower(i, MobaCoreLane.TopLane);
            if(i == 0)
            {
                for (int j = 12; j > 1; j--)
                {
                    _aStarUtils[1].GetNode(1, j).ChangeUnitPassable(top._towType != MobaCoreTowerType.Nexus ? j >= top.Position.y : true);
                }
            }
            else
            {
                for (int j = 5; j <= 15; j++)
                {
                    _aStarUtils[0].GetNode(j, 16).ChangeUnitPassable(top._towType != MobaCoreTowerType.Nexus ? j <= top.Position.x : true);
                }
            }

            //中路
            MobaCoreTower mid = GetLaneFirstLiveTower(i, MobaCoreLane.MidLane);
            if(i == 0)
            {
                for (int j = 7; j >= 2; j--)
                {
                    _aStarUtils[1].GetNode(j, j).ChangeUnitPassable(mid._towType != MobaCoreTowerType.Nexus ? j >= mid.Position.y : true);
                }
            }
            else
            {
                for (int j = 10; j <= 15; j++)
                {
                    _aStarUtils[0].GetNode(j, j).ChangeUnitPassable(mid._towType != MobaCoreTowerType.Nexus ? j <= mid.Position.x : true);
                }
            }

            //下路
            MobaCoreTower bot = GetLaneFirstLiveTower(i, MobaCoreLane.BotLane);
            if (i == 0)
            {
                for (int j = 12; j > 1; j--)
                {
                    _aStarUtils[1].GetNode(j, 1).ChangeUnitPassable(bot._towType != MobaCoreTowerType.Nexus ? j >= bot.Position.x : true);
                }
            }
            else
            {
                for (int j = 5; j <= 15; j++)
                {
                    _aStarUtils[0].GetNode(16, j).ChangeUnitPassable(bot._towType != MobaCoreTowerType.Nexus ? j <= bot.Position.y : true);
                }
            }

            //野区
            foreach (var tower in _towers[i])
            {
                int towerValue = (int)tower.Key;
                if (towerValue < 6)
                {
                    foreach(var point in jungleWayPoint[i][towerValue])
                    {
                        _aStarUtils[1 - i].GetNode((int)point.x, (int)point.y).ChangeUnitPassable(tower.Value.IsDead());
                    }
                }
            }
        }
    }

    public int GetDestoriedTowerCount(int side)
    {
        int count = -1;
        foreach (var tower in _towers[side])
        {
            if (tower.Value.IsDead())
                count++;
        }
        return count;
    }

    public MobaCoreTower GetDestoriedOuterTower(int side)
    {
        List<MobaCoreTower> towers = new List<MobaCoreTower>();

        foreach (var tower in _towers[side])
        {
            if (tower.Value.IsDead() && (tower.Key == MobaCoreTowerType.OuterTowerBot || tower.Key == MobaCoreTowerType.OuterTowerTop || tower.Key == MobaCoreTowerType.OuterTowerMid))
                towers.Add(tower.Value);
        }

        if (towers.Count > 0)
        {
            foreach (var tower in towers)
            {
                if (tower._lane == MobaCoreLane.MidLane)
                    return tower;
            }

            return towers[0];
        }

        return null;
    }

    public MobaCoreTower GetDestoriedInnerTower(int side)
    {
        List<MobaCoreTower> towers = new List<MobaCoreTower>();

        foreach (var tower in _towers[side])
        {
            if (tower.Value.IsDead() && (tower.Key == MobaCoreTowerType.InnerTowerTop || tower.Key == MobaCoreTowerType.InnerTowerMid || tower.Key == MobaCoreTowerType.InnerTowerBot))
                towers.Add(tower.Value);
        }

        if (towers.Count > 0)
        {
            foreach (var tower in towers)
            {
                if (tower._lane == MobaCoreLane.MidLane)
                    return tower;
            }

            return towers[0];
        }

        return null;
    }

    public MobaCoreTower GetDestoriedInhibTower(int side)
    {
        List<MobaCoreTower> towers = new List<MobaCoreTower>();

        foreach (var tower in _towers[side])
        {
            if (tower.Value.IsDead() && (tower.Key == MobaCoreTowerType.InhibTowerMid || tower.Key == MobaCoreTowerType.InhibTowerBot || tower.Key == MobaCoreTowerType.InhibTowerTop))
                towers.Add(tower.Value);
        }

        if (towers.Count > 0)
        {
            foreach (var tower in towers)
            {
                if (tower._lane == MobaCoreLane.MidLane)
                    return tower;
            }

            return towers[0];
        }

        return null;
    }

    #region Vision

    /// <summary>
    /// 化身自带视野更新
    /// </summary>
    /// <returns></returns>
    void UpdateVisionAI()
    {
        foreach (var team in this._game._teams)
        {
            MobaCorePlayer[] players = team._players;
            foreach (var player in players)
            {
                _mapTiles[player._posX, player._posY]._visionSide[team._side] = true;
            }
        }
    }

    /// <summary>
    /// 野区和河道视野
    /// </summary>
    /// <returns></returns>
    void UpdateVisionJungle()
    {
        foreach(var lane in this._lanePath)
        {
            for(int i=0;i< lane.Value.Length;i++)
            {
                _mapTiles[(int)lane.Value[i].x, (int)lane.Value[i].y]._visionSide[0] = true;

                MobaCoreTower tower = GetTower((int)lane.Value[i].x, (int)lane.Value[i].y);
                if(tower!= null && tower._side == 1 && !tower.IsDead())
                {
                    break;
                }
            }

            for (int i = lane.Value.Length -1; i >=0; i--)
            {
                _mapTiles[(int)lane.Value[i].x, (int)lane.Value[i].y]._visionSide[1] = true;

                MobaCoreTower tower = GetTower((int)lane.Value[i].x, (int)lane.Value[i].y);
                if (tower != null && tower._side == 0 && !tower.IsDead())
                {
                    break;
                }
            }
        }
    }

    /// <summary>
    /// 线上视野
    /// </summary>
    /// <returns></returns>
    void UpdateVisionLane()
    {
          
    }


    /// <summary>
    /// 敌方现身，延迟消失视野
    /// </summary>
    /// <returns></returns>
    void UpdateVisionDelayVision()
    {
        foreach (var team in this._game._teams)
        {
            MobaCorePlayer[] players = team._players;
            foreach (var player in players)
            {
                if (!InVision(player.Position, player._sideD) && player._delayInVision > 0)
                {
                    player._delayInVision--;
                    _mapTiles[player._posX, player._posY]._visionSide[player._sideD] = true;
                }
                else if (InVision(player.Position, player._sideD))
                {
                    player._delayInVision = 3;
                }
            }
        }
    }
    #endregion

    #region Utility


    public static int Distance(MobaCoreActor a, MobaCoreActor b)
    {
        return Distance(a.Position,b.Position);
    }

    public static int Distance(Vector2 a, Vector2 b)
    {
        int dx = Mathf.Abs((int)a.x - (int)b.x);
        int dy = Mathf.Abs((int)a.y - (int)b.y);

        if (dx > dy)
            return dx;
        else return dy;
    }

    //是否在塔下
    public bool IsUnderTower(int side, int posX, int posY)
    {
        List<MobaCoreActor> actors = this._mapTiles[posX, posY]._actors;

        if (actors == null || actors.Count <= 0)
            return false;

        foreach (var a in actors)
        {
            if (a is MobaCoreTower)
            {
                MobaCoreTower t = a as MobaCoreTower;
                if (!t.IsDead() && t._side == side)
                    return true;
            }
        }
        return false;
    }

    //是否在野区
    public bool IsJungleArea(int side, int posX, int posY)
    {
        MobaCoreMapTile tile = this._mapTiles[posX, posX];
        if (tile._side == side)
        {
            if (tile._positionType == MobaCoreMapPositionType.Jungle)
                return true;
        }
        return false;
    }

    /// <summary>
    /// 是否在高地
    /// </summary>
    /// <param name="side"></param>
    /// <param name="pos"></param>
    /// <returns></returns>
    public bool IsOnInhib(int side, Vector2 pos)
    {
        if (side == 0)
            return pos.x <= 3 && pos.y <= 3;
        else
            return pos.x >= 14 && pos.y >= 14;
    }

    /// <summary>
    /// 是否在势力范围（包括河道）
    /// </summary>
    /// <param name="side"></param>
    /// <param name="pos"></param>
    /// <returns></returns>
    public bool IsAtArea(int side, Vector2 pos)
    {
        if (side == 0)
            return pos.x + pos.y <= 19;
        else
            return pos.x + pos.y >= 14;
    }

    public bool InVision(Vector2 pos, int side)
    {
        bool visible = this._mapTiles[(int)pos.x, (int)pos.y]._visionSide[side];
        return visible;
    }

    public List<MobaCorePlayer> GetAroundPlayers(Vector2 pos, int range, int side, List<MobaCorePlayer> limited = null)
    {
        List<MobaCorePlayer> players = new List<MobaCorePlayer>();

        if (null == limited)
        {
            foreach (var p in this._game._teams[side]._players)
            {
                if (p.CurrentHp <= 0)
                    continue;

                int distance = Distance(p.Position, pos);
                if (distance <= range)
                    players.Add(p);
            }
        }
        else
        {
            foreach (var p in limited)
            {
                if (p.CurrentHp <= 0)
                    continue;

                int distance = Distance(p.Position, pos);
                if (distance <= range)
                    players.Add(p);
            }
        }

        return players;
    }

    /// <summary>
    /// 计算mobaplayer周围友军的DPS总和,如果没有敌方英雄 返回0
    /// </summary>
    /// <param name="rangeDis">纳入dps计算的距离范围</param>
    /// <returns></returns>
    public float GetAroundPlayersDPS(Vector2 pos, int range, int side)
    {
        float v = 0;

        foreach (var p in this._game._teams[side]._players)
        {
            if (p.CurrentHp <= 0)
                continue;

            int dis =Distance(pos, p.Position);
            if (dis <= range)
            {
                v += p.GetDPS();
            }
        }

        if (v == 0)
            return 0;

        MobaCoreTower tower =GetTower((int)pos.x, (int)pos.y);
        if (tower != null && tower._side == side && !tower.IsDead())
            v += tower.GetDPS();

        return v;
    }

    public MobaCoreTower GetTower(int px, int py)
    {
        foreach (var ts in _towers)
        {
            foreach (var t in ts)
            {
                if (t.Value._posX == px && t.Value._posY == py)
                    return t.Value;
            }
        }
        return null;
    }

    /// <summary>
    /// 线上最外一座未被摧毁塔
    /// </summary>
    /// <returns></returns>
    public MobaCoreTower GetLaneFirstLiveTower(int sideD, MobaCoreLane laneType)
    {
        MobaCoreTower myTower = this._towers[sideD][MobaCoreTowerType.Nexus];

        if (laneType == MobaCoreLane.TopLane)
        {
            if (!this._towers[sideD][MobaCoreTowerType.OuterTowerTop].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.OuterTowerTop];
            }
            else if (!this._towers[sideD][MobaCoreTowerType.InnerTowerTop].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.InnerTowerTop];
            }
            else if (!this._towers[sideD][MobaCoreTowerType.InhibTowerTop].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.InhibTowerTop];
            }
        }
        else if (laneType == MobaCoreLane.MidLane)
        {
            if (!this._towers[sideD][MobaCoreTowerType.OuterTowerMid].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.OuterTowerMid];
            }
            else if (!this._towers[sideD][MobaCoreTowerType.InnerTowerMid].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.InnerTowerMid];
            }
            else if (!this._towers[sideD][MobaCoreTowerType.InhibTowerMid].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.InhibTowerMid];
            }

        }
        else if (laneType == MobaCoreLane.BotLane)
        {
            if (!this._towers[sideD][MobaCoreTowerType.OuterTowerBot].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.OuterTowerBot];
            }
            else if (!this._towers[sideD][MobaCoreTowerType.InnerTowerBot].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.InnerTowerBot];
            }
            else if (!this._towers[sideD][MobaCoreTowerType.InhibTowerBot].IsDead())
            {
                myTower = this._towers[sideD][MobaCoreTowerType.InhibTowerBot];
            }
        }

        return myTower;
    }


    /// <summary>
    /// 距离目标位置到side的targetPostion distance个距离的点
    /// </summary>
    /// <returns></returns>
    public Vector2 GetSaveDefencePosition(int side, int distance, Vector2 targetPostion, MobaCoreLane lane)
    {
        if (!IsInLane(lane, targetPostion))
            return targetPostion;

        Vector2[] path = this._lanePath[lane];

        int targetIndex = 0;
        int currentIndex = 0;
        for (int i = 0; i < path.Length; i++)
        {
            if (path[i] == targetPostion)
            {
                targetIndex = i;
                break;
            }
        }

        if (side == 0)
            currentIndex = targetIndex - distance;
        else
            currentIndex = targetIndex + distance;

        if (currentIndex < 0)
            currentIndex = 0;

        if (currentIndex >= path.Length)
            currentIndex = path.Length - 1;

        return path[currentIndex];
    }

    /// <summary>
    /// 进攻塔的路线，下一个目标点,为了可以沿着线走
    /// <returns></returns>
    public Vector2 GetNextOffencePosition(Vector2 curretnPos, MobaCoreTower tower)
    {
        if (!IsInLane(tower._lane, curretnPos))
            return tower.Position;

        Vector2[] path = this._lanePath[tower._lane];
        int targetIndex = 0;
        int currentIndex = 0;
        for (int i = 0; i < path.Length; i++)
        {
            if (path[i] == tower.Position)
            {
                targetIndex = i;
            }

            if (path[i] == curretnPos)
            {
                currentIndex = i;
            }
        }

        if (targetIndex > currentIndex)
        {
            currentIndex++;
        }
        else if (targetIndex < currentIndex)
        {
            currentIndex--;
        }
        return path[currentIndex];
    }


    public bool IsInLane(MobaCoreLane lane, Vector2 curretnPos)
    {
        MobaCoreLane currentLane = GetLane(curretnPos);

        if (currentLane == lane)
            return true;

        if (currentLane == MobaCoreLane.Base)
            return true;

        return false;
    }

    public MobaCoreLane GetLane(Vector2 curretnPos)
    {
        MobaCoreLane lane = MobaCoreLane.None;

        if ((curretnPos.x == 1 && curretnPos.y == 1) || (curretnPos.x == 16 && curretnPos.y == 16))
        {
            lane = MobaCoreLane.Base;
            return lane;
        }

        foreach (var path in _lanePath)
        {
            foreach (var pos in path.Value)
            {
                if (pos == curretnPos)
                {
                    lane = path.Key;
                    return lane;
                }
            }
        }

        return lane;
    }

    #endregion

    #region Save Load

    /// <summary>
    /// 载入地图基本数据
    /// </summary>
    /// <returns></returns>
    public static MobaCoreMap LoadMapData(string mapName)
    {
        string dataPath = MobaMapDataFilePath;
        string fileName = "file://" + Path.Combine(dataPath, mapName).Replace('/'
               , Path.DirectorySeparatorChar);

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        MemoryStream fStream = null;
        fStream = new MemoryStream(www.bytes);

        MobaCoreMap map = new MobaCoreMap();
        try
        {
            if (fStream.Length > 0)
            {
                BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
                map = (MobaCoreMap)binFormat.Deserialize(fStream);//反序列化对象
            }

        }
        catch (SerializationException e)
        {
            Debug.LogError("Failed to deserialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }

        return map;
    }


    /// <summary>
    /// 保存地图基本数据，MOBA地图编辑器用
    /// </summary>
    /// <returns></returns>
    public static void SaveMapData(MobaCoreMap map)
    {
        map._mapTilesSave = new List<MobaCoreMapTile>();
        foreach (var mapTile in map._mapTiles)
        {
            if (mapTile != null && mapTile._tileType == MobaCoreMapTileType.Path)
            {
                map._mapTilesSave.Add(mapTile);
            }
        }

        string dataPath = MobaMapDataFilePath;
        if (!Directory.Exists(dataPath))
        {
            //Extension.RecursivelyCreateDirectory(dataPath);
        }

        //使用二进制序列化对象
        string fileName = Path.Combine(dataPath, map._mapName).Replace('/'
                , Path.DirectorySeparatorChar);

        Stream fStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);

        try
        {
            BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
            binFormat.Serialize(fStream, map);

            ////使用二进制反序列化对象 测试
            fStream.Position = 0;//重置流位置
            MobaCoreMap loadMap = (MobaCoreMap)binFormat.Deserialize(fStream);//反序列化对象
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

    #endregion
}