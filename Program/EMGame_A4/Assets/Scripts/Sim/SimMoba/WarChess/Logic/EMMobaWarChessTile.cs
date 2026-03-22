using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessTile
{
    public int _x;
    public int _y;
    public bool _isBlock;
    public bool _isObstacle;
    public bool _isBorder;
    public bool _isTower;
    public float _cost;
    public float _f;
    public float _g;
    public float _h;
    public EMMobaWarChessTile _father;

    public bool CannotPass
    {
        get
        {
            return _isBlock || _isObstacle || _isTower;
        }
    }

    public Position2Int position
    {
        get
        {
            return new Position2Int(_x, _y);
        }
    }

    public EMMobaWarChessTile(int x, int y)
    {
        _x = x;
        _y = y;
    }

    public void Reset()
    {
        _f = 0;
        _h = 0;
        _g = 0;
        _father = null;
    }  

    public void AddToPath(List<EMMobaWarChessTile> path)
    {
        path.Add(this);
        if(null != _father)
        {
            _father.AddToPath(path);
        }
    }
}
