using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Position2Int
{
    public int x;
    public int y;

    public Position2Int(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public Position2Int(Vector2 vec)
    {
        this.x = (int)vec.x;
        this.y = (int)vec.y;
    }

    public static implicit operator Position2Int(Vector2 v)
    {
        return new Position2Int((int)v.x, (int)v.y);
    }

    public Vector2 Vector2
    {
        get
        {
            return new Vector2(x, y);
        }
    }

    public Position2Float Position2Float
    {
        get
        {
            return new Position2Float(x, y);
        }
    }

    public float Distance(Position2Int pos)
    {
        return Vector2.Distance(Vector2, pos.Vector2);
    }

    public float Distance(Position2Float pos)
    {
        return Vector2.Distance(Vector2, pos.Vector2);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public override bool Equals(object obj)
    {
        if (obj == null) return false;

        if (obj.GetType() != typeof(Position2Int))
            return false;

        Position2Int p2i = (Position2Int)obj;

        return this == p2i;
    }

    public static Position2Int operator +(Position2Int a, Position2Int b)
    {
        return new Position2Int((int)(a.x + b.x), (int)(a.y + b.y));
    }
    public static Position2Int operator -(Position2Int a, Position2Int b)
    {
        return new Position2Int((int)(a.x - b.x), (int)(a.y - b.y));
    }
    //public static Position2Int operator *(Position2Int a, float d)
    //{

    //}
    //public static Position2Int operator *(float d, Position2Int a)
    //{

    //}
    //public static Position2Int operator /(Position2Int a, float d)
    //{

    //}
    public static bool operator ==(Position2Int lhs, Position2Int rhs)
    {
        return lhs.x == rhs.x && lhs.y == rhs.y;
    }
    public static bool Equals(Position2Int lhs, Position2Int rhs)
    {
        return lhs.x == rhs.x && lhs.y == rhs.y;
    }
    public static bool operator !=(Position2Int lhs, Position2Int rhs)
    {
        return lhs.x != rhs.x || lhs.y != rhs.y;
    }
}


[Serializable]
public struct Position2Float
{
    public float x;
    public float y;

    public Position2Float(float x, float y)
    {
        this.x = x;
        this.y = y;
    }

    public Vector2 Vector2
    {
        get
        {
            return new Vector2(x, y);
        }
    }

    public Position2Int Position2Int
    {
        get
        {
            return new Position2Int((ushort)x, (ushort)y);
        }
    }

    public static implicit operator Position2Float(Vector2 v)
    {
        return new Position2Float(v.x, v.y);
    }

    public float Distance(Position2Int pos)
    {
        return Vector2.Distance(Vector2, pos.Vector2);
    }

    public float Distance(Position2Float pos)
    {
        return Vector2.Distance(Vector2, pos.Vector2);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public override bool Equals(object obj)
    {
        if (obj == null) return false;

        if (obj.GetType() != typeof(Position2Float))
            return false;

        Position2Float p2f = (Position2Float)obj;

        return this == p2f;
    }

    public static Position2Float operator +(Position2Float a, Position2Float b)
    {
        return new Position2Float(a.x + b.x, a.y + b.y);
    }
    public static Position2Float operator -(Position2Float a, Position2Float b)
    {
        return new Position2Float(a.x - b.x, a.y - b.y);
    }
    public static Position2Float operator *(Position2Float a, float d)
    {
        return new Position2Float(a.x * d, a.y * d);
    }
    public static Position2Float operator *(float d, Position2Float a)
    {
        return new Position2Float(a.x * d, a.y * d);
    }
    public static Position2Float operator /(Position2Float a, float d)
    {
        return new Position2Float(a.x / d, a.y / d);
    }
    public static bool operator ==(Position2Float lhs, Position2Float rhs)
    {
        return lhs.x == rhs.x && lhs.y == rhs.y;
    }
    public static bool Equals(Position2Float lhs, Position2Float rhs)
    {
        return lhs.x == rhs.x && lhs.y == rhs.y;
    }
    public static bool operator !=(Position2Float lhs, Position2Float rhs)
    {
        return lhs.x != rhs.x || lhs.y != rhs.y;
    }
}


[Serializable]
public struct RectPosition2Int
{
    public UInt16 _posX;
    public UInt16 _posY;
    public UInt16 _width;
    public UInt16 _height;

    public RectPosition2Int(UInt16 x, UInt16 y, UInt16 width, UInt16 height)
    {
        _posX = x;
        _posY = y;
        _width = width;
        _height = height;
    }
}