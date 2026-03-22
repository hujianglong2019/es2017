using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessMap
{
    protected EMMobaWarChessTile[,] _tiles;

    public int _width, _height;

    protected List<EMMobaWarChessTile> openList, closeList;

    public EMMobaWarChessMap(CfgChampionObstacle cfg)
    {
        _width = cfg._mapWidth;
        _height = cfg._mapHeight;
        _tiles = new EMMobaWarChessTile[_width, _height];
        for (int i = 0; i < _width; i++)
        {
            for (int j = 0; j < _height; j++)
            {
                _tiles[i, j] = new EMMobaWarChessTile(i, j);
            }
        }

        SetObstacle(cfg);
    }

    void SetObstacle(CfgChampionObstacle obstacle)
    {
        //1.固定障碍物 边界
        foreach(var o in obstacle._obstacles)
        {
            if(o._randomPlace == false)
            {
                foreach(var p in o._positions)
                {
                    GetTile(p.x, p.y)._isBlock = true;
                    GetTile(p.x, p.y)._isObstacle = true;
                }
            }

            if (o._isBorder == true)
            {
                foreach (var p in o._positions)
                {
                    GetTile(p.x, p.y)._isBlock = true;
                    GetTile(p.x, p.y)._isBorder = true;
                }
            }
        }

        //2.随机障碍物
        foreach (var o in obstacle._obstacles)
        {
            if (o._randomPlace == true)
            {
                int count = Utility.Random(EMMobaWarChessManager.Instance._random, o._randomPlaceCountMin, o._randomPlaceCountMax+1);

                Rect rectZreo = GetRectToZreo(o._positions);
     
                Rect rect = GetRect(o._positions);
                for (int i=0;i<count;i++)
                {
                    List<Position2Int> canPlaced = GetCanPlaced(rectZreo);
                    if (canPlaced.Count <= 0)
                        break;
                    int index = Utility.Random(EMMobaWarChessManager.Instance._random, 0, canPlaced.Count);
                    Position2Int startPos = canPlaced[index];
                    foreach (var p in o._positions)
                    {
                        GetTile(p.x-(int)rect.xMin + startPos.x + 1, p.y - (int)rect.yMin + startPos.y + 1)._isBlock = true;
                        GetTile(p.x - (int)rect.xMin + startPos.x + 1, p.y - (int)rect.yMin + startPos.y + 1)._isObstacle = true;
                    }
                    canPlaced.RemoveAt(index);
                }
            }
        }

        //3.水平翻转
        if (obstacle._canFlipHorizontal)
        {
            int b = Utility.Random(EMMobaWarChessManager.Instance._random, 0, 2);
            if (b == 1)
            {
                List<Position2Int> p = new List<Position2Int>();
                for(int x=0;x<_width;x++)
                {
                    for (int y = 0; y < _height; y++)
                    {
                        if (GetTile(x, y)._isBlock == true)
                        {
                            p.Add(new Position2Int(x, y));
                        }
                    }
                }

                foreach(var pitem in p)
                {
                    GetTile(pitem.x, pitem.y)._isBlock = false;
                    GetTile(pitem.x, pitem.y)._isObstacle = false;
                    GetTile(_width -1 - pitem.x, pitem.y)._isBlock = true;
                    GetTile(_width - 1 - pitem.x, pitem.y)._isObstacle = true;
                }
            }
        }
    }


    List<Position2Int> GetCanPlaced(Rect target)
    {
        List<Position2Int> canPlaced = new List<Position2Int>();
        for(int x= 0;x< this._width;x++)
        {
            if (x + target.width > this._width)
                continue;

            for (int y = 0; y < this._height; y++)
            {
                if (y + target.height > this._height)
                    continue;

                if(IsEmpty(x,y, (int)target.width, (int)target.height))
                {
                    canPlaced.Add(new Position2Int(x,y));
                }
            }
        }
        return canPlaced;
    }

    bool IsEmpty(int x,int y,int w,int h)
    {
        for (int startX = x; startX < x + w; startX++)
            for (int startY = y; startY < y + h; startY++)
            {
                if (GetTile(startX, startY).CannotPass == true)
                {
                    return false;
                }
            }

        return true;
    }

    Rect GetRectToZreo(List<Position2Int> positions)
    {
        int minX = int.MaxValue;
        int minY = int.MaxValue;
        int maxX = int.MinValue;
        int maxY = int.MinValue;

        foreach(var p in positions)
        {
            if (minX > p.x)
                minX = p.x;

            if (minY > p.y)
                minY = p.y;

            if (maxX < p.x)
                maxX = p.x;

            if (maxY < p.y)
                maxY = p.y;
        }

        return new Rect(0, 0, maxX - minX + 2, maxY - minY + 2);
    }

    Rect GetRect(List<Position2Int> positions)
    {
        int minX = int.MaxValue;
        int minY = int.MaxValue;
        int maxX = int.MinValue;
        int maxY = int.MinValue;

        foreach (var p in positions)
        {
            if (minX > p.x)
                minX = p.x;

            if (minY > p.y)
                minY = p.y;

            if (maxX < p.x)
                maxX = p.x;

            if (maxY < p.y)
                maxY = p.y;
        }

        return new Rect(minX, minY, maxX - minX , maxY - minY);
    }

    //获取指定tile
    public EMMobaWarChessTile GetTile(int x, int y)
    {
        if (x >= 0 && y >= 0 && x < _tiles.GetLength(0) && y < _tiles.GetLength(1))
        {
            return _tiles[x, y];
        }

        return null;
    }

    //获取指定位置上方tile
    public EMMobaWarChessTile GetTileUp(int x, int y)
    {
        return GetTile(x, y + 1);
    }

    //获取指定位置下方tile
    public EMMobaWarChessTile GetTileDown(int x, int y)
    {
        return GetTile(x, y - 1);
    }

    //获取指定位置左方tile
    public EMMobaWarChessTile GetTileLeft(int x, int y)
    {
        return GetTile(x - 1, y);
    }

    //获取指定位置右方tile
    public EMMobaWarChessTile GetTileRight(int x, int y)
    {
        return GetTile(x + 1, y);
    }

    ////获取指定位置左上方tile
    //public EMMobaWarChessTile GetTileUpLeft(int x, int y)
    //{
    //    if (x % 2 == 1)
    //        return GetTile(x - 1, y);
    //    else
    //        return GetTile(x - 1, y - 1);
    //}

    ////获取指定位置左下方tile
    //public EMMobaWarChessTile GetTileDownLeft(int x, int y)
    //{
    //    if (x % 2 == 1)
    //        return GetTile(x - 1, y + 1);
    //    else
    //        return GetTile(x - 1, y);
    //}

    ////获取指定位置右上方tile
    //public EMMobaWarChessTile GetTileUpRight(int x, int y)
    //{
    //    if (x % 2 == 1)
    //        return GetTile(x + 1, y);
    //    else
    //        return GetTile(x + 1, y - 1);
    //}

    ////获取指定位置右下方tile
    //public EMMobaWarChessTile GetTileDownRight(int x, int y)
    //{
    //    if (x % 2 == 1)
    //        return GetTile(x + 1, y + 1);
    //    else
    //        return GetTile(x + 1, y);
    //}

    public List<EMMobaWarChessTile> GetNeighborList(int x, int y)
    {
        List<EMMobaWarChessTile> neighbors = new List<EMMobaWarChessTile>();

        EMMobaWarChessTile right = GetTileRight(x, y);
        if (null != right)
            neighbors.Add(right);

        EMMobaWarChessTile left = GetTileLeft(x, y);
        if (null != left)
            neighbors.Add(left);

        EMMobaWarChessTile up = GetTileUp(x, y);
        if (null != up)
            neighbors.Add(up);

        EMMobaWarChessTile down = GetTileDown(x, y);
        if (null != down)
            neighbors.Add(down);

        //EMMobaWarChessTile upLeft = GetTileUpLeft(x, y);
        //if (null != upLeft)
        //    neighbors.Add(upLeft);
        //EMMobaWarChessTile downLeft = GetTileDownLeft(x, y);
        //if (null != downLeft)
        //    neighbors.Add(downLeft);
        //EMMobaWarChessTile upRight = GetTileUpRight(x, y);
        //if (null != upRight)
        //    neighbors.Add(upRight);
        //EMMobaWarChessTile downRight = GetTileDownRight(x, y);
        //if (null != downRight)
        //    neighbors.Add(downRight);

        return neighbors;
    }

    public float ComputeHValue(EMMobaWarChessTile from, EMMobaWarChessTile to)
    {
        int srcCX = from._x * 10;
        int srcCY = -from._y * 10;
        if (from._x % 2 != 0)
        {
            srcCY -= 5;
        }
        int desCX = to._x * 10;
        int desCY = -to._y * 10;
        if (to._x % 2 != 0)
        {
            desCY -= 5;
        }
        int _x = Mathf.Abs(srcCX - desCX);
        int _y = Mathf.Abs(srcCY - desCY);

        return (int)Mathf.Sqrt(_x * _x + _y * _y);
    }

    EMMobaWarChessTile FindMinFinOpen()
    {
        //先找最小值		
        float minF=int.MaxValue;
        for (int i = 0; i < openList.Count; i++)
        {
            if (openList[i]._f < minF)
            {
                minF =openList[i]._f;
            }
        }
        for (int i = 0; i < openList.Count; i++)
        {
            if (openList[i]._f == minF)
            {
                return (openList[i]);
            }
        }
        return null;
    }

    bool MakeOne(List<EMMobaWarChessTile> pathC, EMMobaWarChessTile curC, EMMobaWarChessTile desC)
    {
        closeList.Add(curC);
        openList.Remove(curC);
        List<EMMobaWarChessTile> nearListC = GetNeighborList(curC._x, curC._y);
        foreach (var coordinate in nearListC)
        {
            if (coordinate != null && !coordinate.CannotPass && !closeList.Contains(coordinate))
            {
                float tempG = curC._g + coordinate._cost;
                if (tempG < coordinate._g || coordinate._father == null)
                {
                    coordinate._father = curC;
                    coordinate._g = tempG;
                    coordinate._h = ComputeHValue(coordinate, desC);
                    coordinate._f = coordinate._g + coordinate._h;
                }
                if (!openList.Contains(coordinate))
                {
                    openList.Add(coordinate);
                }
                if (coordinate._x == desC._x && coordinate._y == desC._y)
                {
                    //找到目的地		
                    coordinate.AddToPath(pathC);
                    return true;
                }
            }
        }
        return false;
    }

    public List<EMMobaWarChessTile> FindPath(int fromX, int fromY, int toX, int toY)
    {
        //if(fromX < 0 || fromX >= _tiles.GetLength(1) || fromY < 0 || fromY >= _tiles.GetLength(0) || toX < 0 || toX >= _tiles.GetLength(1) || toY < 0 || toY >= _tiles.GetLength(0))
        //{
        //    Debug.Log("起点或者终点有误");
        //    return null;
        //}

        EMMobaWarChessTile from = GetTile(fromX, fromY);
        EMMobaWarChessTile to = GetTile(toX, toY);

        if(from == null || to == null)
        {
            return new List<EMMobaWarChessTile>();
        }

        foreach (var item in _tiles)
        {
            item.Reset();
        }

        bool toBlock = to._isBlock;

        from._isBlock = to._isBlock = false;

        openList = new List<EMMobaWarChessTile>();
        closeList = new List<EMMobaWarChessTile>();

        List<EMMobaWarChessTile> route = new List<EMMobaWarChessTile>();

        bool isFind = MakeOne(route, from, to);
        int count = 0;
        while (isFind == false && openList.Count > 0)
        {
            count++;
            EMMobaWarChessTile minF = FindMinFinOpen();
            if (minF!=null)
            {
                isFind =MakeOne(route, minF, GetTile(toX, toY));
            }
        }

        from._isBlock = true;
        to._isBlock = toBlock;

        if (route.Count > 0 && to.CannotPass)
            route.RemoveAt(0);

        return route;
    }

}