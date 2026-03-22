using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public enum CSMapTilePath
{
    Block,
    Path
}

public enum CSMapTileName
{
    None,
    ASide,
    BSide,
    CTSpawn,
    TSpawn,
}

public enum CSMapTileType
{
    None,
    Cover,
    HotPoint,
    Count
}

[Serializable]
public class CSMapTile {

    public CSMapTilePath _path;
    public CSMapTileName _name;
    public List<CSMapTileType> _types = new List<CSMapTileType>();
    public int _posX;
    public int _posY;
 
    [HideInInspector]
    public List<int> _weapons;

    public Vector2 MapPosition
    {
        get { return new Vector2(_posX, _posY); }
    }

    [NonSerialized]
    public List<Vector2> _visible;

    [NonSerialized]
    public List<Vector2> _hotPoints;


    public void InitVisible(CSMap map)
    {
        _visible = new List<Vector2>();
        _hotPoints = new List<Vector2>();

        if (map._mapTilesSave!=null)
        {
            foreach (var tile in map._mapTilesSave)
            {
                if (map.IsVisible(this.MapPosition, tile.MapPosition))
                {
                    _visible.Add(tile.MapPosition);
                    if (tile._types.Contains(CSMapTileType.HotPoint))
                    {
                        _hotPoints.Add(tile.MapPosition);
                    }
                }
            }
        }
  
    }

    public void AddWeapon(EMWeapon weapon)
    {
        _weapons.Add((int)weapon);
    }
}
