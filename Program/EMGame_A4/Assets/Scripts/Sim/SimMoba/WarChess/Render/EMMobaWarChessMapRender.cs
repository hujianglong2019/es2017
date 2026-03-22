using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessMapRender : MonoBehaviour
{
    public List<EMMobaWarChessGroundRender> _groundPool;
    public List<Transform> _groundBluePool;
    public List<Transform> _groundYellowPool;
    public List<Transform> _groundRedPool;

    public int _mapWidth,_mapHeight;

    public EMMobaWarChessGroundRender[,] _grounds;

    public EMMobaWarChessBackGroundManager _backGround;

    public void Init(EMMobaWarChessMap map)
    {
        HideAll();

        _mapWidth = map._width;
        _mapHeight = map._height;

        _grounds = new EMMobaWarChessGroundRender[_mapWidth, _mapHeight];

        SetMap(map);

        _groundPool[0].transform.parent.localPosition = new Vector3(- _mapWidth/2  + 0.5f, 0, - _mapHeight / 2 + 0.5f);
    }

    void SetMap(EMMobaWarChessMap map)
    {
        for (int x=0; x<map._width;x++)
        {
            for (int y = 0; y < map._height; y++)
            {
                int xIndex =  x;
                int yIndex =  y;

                if (!map.GetTile(x, y)._isBorder)
                {
                    _grounds[xIndex, yIndex] = GetGround();

                    _grounds[xIndex, yIndex].transform.localPosition = new Vector3(xIndex, -0.5F, yIndex);
                    _grounds[xIndex, yIndex].gameObject.name = xIndex + "_" + yIndex;
                    _grounds[xIndex, yIndex].Show();

                    if (map.GetTile(x, y)._isBlock == true && map.GetTile(x, y)._isObstacle == true)
                        _grounds[xIndex, yIndex].ShowObstacle();

                    _backGround.Hide(_backGround._mapSize/2 - map._width/2 +x, _backGround._mapSize / 2 - map._height / 2 + y);
                }
            }
        }
         
    }

    public void HideActionRange()
    {
        foreach (var item in _groundBluePool)
        {
            Utility.SetActive(item.gameObject, false);
        }

        foreach (var item in _groundYellowPool)
        {
            Utility.SetActive(item.gameObject, false);
        }

        foreach (var item in _groundRedPool)
        {
            Utility.SetActive(item.gameObject, false);
        }

        foreach (var roleRender in EMMobaWarChessManager.Instance._render._activedRoles)
        {
            roleRender.HideCanAttack();
        }
    }

    public void ShowMoveRange(Position2Int center,List<Position2Int> positionsMove,List<Position2Int> positionsCantMove)
    {
        HideActionRange();

        Transform blue = GetGroundBlue();
        blue.position = GetPosition(center.x, center.y) + new Vector3(0, 0.51f, 0f);
        blue.gameObject.SetActive(true);
        blue.gameObject.name = center.x + "_" + center.y;
        blue.gameObject.GetComponent<EMMobaWarChessTileRender>().ShowCenter(true);

        foreach (var position in positionsMove)
        {
            blue = GetGroundBlue();
            blue.position = GetPosition(position.x, position.y) + new Vector3(0,0.51f,0f);
            blue.gameObject.SetActive(true);
            blue.gameObject.name = position.x + "_" + position.y;
            blue.gameObject.GetComponent<EMMobaWarChessTileRender>().ShowWalk();
        }

        foreach (var position in positionsCantMove)
        {
            blue = GetGroundBlue();
            blue.position = GetPosition(position.x, position.y) + new Vector3(0, 0.51f, 0f);
            blue.gameObject.SetActive(true);
            blue.gameObject.name = position.x + "_" + position.y;
            blue.gameObject.GetComponent<EMMobaWarChessTileRender>().ShowCantWalk();
        }
    }

    public void ShowMovePath(List<Vector2> path)
    {
        foreach (var item in _groundBluePool)
        {
            item.gameObject.GetComponent<EMMobaWarChessTileRender>().HideArrow();
        }

        for (int i = 0; i < path.Count; i++)
        {
            Transform blue = FindGroundBlue((int)path[i].x, (int)path[i].y);
            if(null != blue)
                blue.gameObject.GetComponent<EMMobaWarChessTileRender>().ShowArrow(i, path);
        }
    }

    public void ShowSkillRange(Position2Int position, float range, List<EMMobaWarChessRole> enemyInRange)
    {
        HideActionRange();

        //Transform blue = GetGroundBlue();
        //blue.position = GetPosition(position.x, position.y) + new Vector3(0, 0.51f, 0f);
        //blue.gameObject.SetActive(true);
        //blue.gameObject.name = position.x + "_" + position.y;
        //blue.gameObject.GetComponent<EMMobaWarChessTileRender>().ShowCenter();

        Transform red = GetGroundRed();
        red.position = GetPosition(position.x, position.y) + new Vector3(0, 0.51f, 0f);
        red.gameObject.SetActive(true);
        red.gameObject.name = position.x + "_" + position.y;
        //yellow.GetComponentInChildren<SpriteRenderer>().color = new Color(1, 0.21f, 0); //技能可释放区域是红色的
        red.transform.localScale = new Vector3(range, range, range);

        foreach(var enemy in enemyInRange)
        {
            //Transform blue = GetGroundBlue();
            //blue.position = GetPosition(enemy.position.x, enemy.position.y) + new Vector3(0, 0.51f, 0f);
            //blue.gameObject.SetActive(true);
            //blue.gameObject.name = enemy.position.x + "_" + enemy.position.y;
            //blue.gameObject.GetComponent<EMMobaWarChessTileRender>().ShowCenter();

            EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(enemy);
            if(null != roleRender)
                roleRender.ShowCanAttack();
        }

        foreach (var role in EMMobaWarChessManager.Instance._render._activedRoles)
        {
            if(!role._canAttack)
            {
                role.ShowCannotAttack();
            }
        }
    }

    public void ShowSkillAreaRange(Position2Int position, float range)
    {
        Transform yellow = GetGroundYellow();
        yellow.position = GetPosition(position.x, position.y) + new Vector3(0, 0.51f, 0f);
        yellow.gameObject.SetActive(true);
        yellow.gameObject.name = position.x + "_" + position.y;
        //yellow.GetComponentInChildren<SpriteRenderer>().color = new Color(1, 0.85f, 0); //范围技能区域是黄色的
        yellow.transform.localScale = new Vector3(range, range, range);
    }

    public void HideSkillAreaRange()
    {
        foreach (var item in _groundYellowPool)
        {
            if(item.gameObject.activeSelf)
            {
                item.gameObject.SetActive(false);
            }
        }
    }

    public Vector3 GetPosition(int x, int y)
    {
        if (x < 0 || y < 0 || x >= _mapWidth || y >= _mapHeight)
            return new Vector3(-10000, 0, 0);

        return _grounds[x, y].transform.position;
    }

    void HideAll()
    {
        foreach (var item in _groundPool)
        {
            Utility.SetActive(item.gameObject, false);
        }

        foreach (var item in _groundBluePool)
        {
            Utility.SetActive(item.gameObject, false);
        }
    }

    EMMobaWarChessGroundRender GetGround()
    {
        foreach (var item in _groundPool)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        EMMobaWarChessGroundRender newGround = Instantiate(_groundPool[0]);
        Utility.SetParent(newGround.transform, _groundPool[0].transform.parent);
        _groundPool.Add(newGround);
        return newGround;
    }

    Transform GetGroundBlue()
    {
        foreach (var item in _groundBluePool)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        Transform newGround = Instantiate(_groundBluePool[0]);
        Utility.SetParent(newGround, _groundBluePool[0].parent);
        _groundBluePool.Add(newGround);
        return newGround;
    }


    Transform FindGroundBlue(int x,int y)
    {
        foreach (var item in _groundBluePool)
        {
            if (item.gameObject.activeSelf && item.name == x + "_" + y)
                return item;
        }

        return null;
    }


    Transform GetGroundYellow()
    {
        foreach (var item in _groundYellowPool)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        Transform newGround = Instantiate(_groundYellowPool[0]);
        Utility.SetParent(newGround, _groundYellowPool[0].parent);
        _groundYellowPool.Add(newGround);
        return newGround;
    }

    Transform GetGroundRed()
    {
        foreach (var item in _groundRedPool)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        Transform newGround = Instantiate(_groundRedPool[0]);
        Utility.SetParent(newGround, _groundRedPool[0].parent);
        _groundRedPool.Add(newGround);
        return newGround;
    }
}

