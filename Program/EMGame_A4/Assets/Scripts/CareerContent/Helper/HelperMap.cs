using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelperMap : MonoBehaviour
{
    public HelperMapItem _mapTile;

    public float rh = 0.766f;
    public float rv = 0.665f;

    int width = 12;
    int height = 7;

    protected CfgChampionDistribution _distrubution;
    protected CfgChampionObstacle _obstacle;

    protected HelperMapItem[,] _map;

    void Init(int w,int h)
    {
        width = w;
        height = h;
        _map = new HelperMapItem[width, height];
        float startX = 3; // _mapTile.transform.position.x;
        float startY = 1; // _mapTile.transform.position.y;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                _map[i, j] = Instantiate(_mapTile);
                Utility.SetParent(_map[i, j].transform, transform);

                float x = 0, y = 0;

                x = startX + i;//startX + 1.5f * i * rh;
                y = startY + j;// startY - (2 * j + (i % 2 == 0 ? 0 : 1)) * rv;


                _map[i, j].transform.position = new Vector3(x, y, 0);
                _map[i, j].gameObject.SetActive(true);
            }
        }
    }

    public void Init(CfgChampionDistribution distrubution)
    {
        _distrubution = distrubution;
        Init(_distrubution._mapWidth, _distrubution._mapHeight);
    }
	
    public void Init(CfgChampionObstacle obstacle)
    {
        _obstacle = obstacle;
        Init(obstacle._mapWidth, obstacle._mapHeight);

        foreach (var item in _map)
        {
            item._text.text = "";
        }
    }

    public void UpdateDistribution()
    {
        for (int i = 0; i < _map.GetLength(0); i++)
        {
            for (int j = 0; j < _map.GetLength(1); j++)
            {
                bool done = false;

                for (int k = 0; k < _distrubution._team1.Count; k++)
                {
                    if (_distrubution._team1[k]._position.x == i && _distrubution._team1[k]._position.y == j)
                    {
                        _map[i, j]._sprite.color = Color.blue;
                        _map[i, j]._text.text = k.ToString();
                        done = true;
                        break;
                    }
                }

                for (int k = 0; k < _distrubution._team2.Count; k ++)
                {
                    if (_distrubution._team2[k]._position.x == i && _distrubution._team2[k]._position.y == j)
                    {
                        _map[i, j]._sprite.color = Color.red;
                        _map[i, j]._text.text = k.ToString();
                        done = true;
                        break;
                    }
                }

                if (done)
                    continue;
                else
                {
                    _map[i, j]._sprite.color = Color.white;
                    _map[i, j]._text.text = "";
                }
            }
        }
    }

    public void UpdateObstacle()
    {
        for (int i = 0; i < _map.GetLength(0); i++)
        {
            for (int j = 0; j < _map.GetLength(1); j++)
            {
                bool done = false;
                foreach (var item in _obstacle._obstacles)
                {
                    foreach(var p in item._positions)
                    {
                        if (p.x == i && p.y == j)
                        {
                            _map[i, j]._sprite.color = Color.yellow;
                            done = true;
                            break;
                        }
                    }
                }

                if (done)
                    continue;
                else
                {
                    _map[i, j]._sprite.color = Color.white;
                }
            }
        }
    }
}
