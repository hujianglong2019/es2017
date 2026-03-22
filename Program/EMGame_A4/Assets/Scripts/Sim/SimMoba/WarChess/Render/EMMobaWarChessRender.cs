using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class EMMobaWarChessRender : MonoBehaviour
{
    public Camera _gameCamera;
    public Camera _uiCamera;
    public EMMobaWarChessUI _ui;

    public List<EMMobaWarChessRoleRender> _rolePool;

    public EMMobaWarChessMapRender _mapRender;

    public EMMobaWarChessTowerRender _towerRender
    {
        get
        {
            if (EMMobaWarChessManager.Instance.MobaEvent == null)
                return _towerBlueRender;

            if (EMMobaWarChessManager.Instance.MobaEvent._team == 0)
                return _towerRedRender;
            else
                return _towerBlueRender;
        }
    }
    public EMMobaWarChessTowerRender _towerBlueRender, _towerRedRender;

    public EMMobaWarChessSafeAreaRender _safeAreaRender;

    [HideInInspector]
    public List<EMMobaWarChessRoleRender> _activedRoles;

    public EMMobaWarChessRoleRender currentRole
    {
        get
        {
            return GetRoleByData(EMMobaWarChessManager.Instance._currentPlayer);
        }
    }

    public EMMobaWarChessBackGroundManager _groundRender;
    public EMMobaWarChessBorder _border;

    public void Init(List<EMMobaWarChessRole> roles, EMMobaWarChessTower tower, int width, int height, EMMobaWarChessMap map)
    {
        _mapRender.Init(map);

        _safeAreaRender.Show();

        HideRole();

        _activedRoles = new List<EMMobaWarChessRoleRender>();
        for (int i = 0; i < roles.Count; i++)
        {
            EMMobaWarChessRoleRender role = GetRole();
            role.gameObject.SetActive(true);
            role.Spwan(roles[i]._x, roles[i]._y);
            _activedRoles.Add(role);
            role.Show(roles[i]);
        }

        _ui.Init(roles, tower);

        _groundRender.Show();
        _border.Show();

        _towerBlueRender.gameObject.SetActive(false);
        _towerRedRender.gameObject.SetActive(false);
    }

    public void ShowBlurEffect(bool enable)
    {
        BlurOptimized blurEffect = _gameCamera.GetComponent<BlurOptimized>();
        if(blurEffect!=null)
            blurEffect.enabled = enable;

        blurEffect = _uiCamera.GetComponent<BlurOptimized>();
        if (blurEffect != null)
            blurEffect.enabled = enable;
    }

    //public void Move(int x, int y)
    //{
    //    EMMobaWarChessRoleRender role = currentRole;
    //    if (null != role)
    //    {
    //        role.Move(x, y);
    //    }
    //}

    public void Destory(EMMobaWarChessRoleRender role)
    {
        if (null == role)
            return;

        role.Destory();
        _activedRoles.Remove(role);
    }

    public EMMobaWarChessRoleRender GetRoleByPosition(int x, int y)
    {
        foreach (var item in _activedRoles)
        {
            if (item.x == x && item.y == y)
                return item;
        }
        return null;
    }

    public List<EMMobaWarChessRoleRender> GetRolesInArea(Vector3 position, float range)
    {
        List<EMMobaWarChessRoleRender> roles = new List<EMMobaWarChessRoleRender>();
        foreach (var role in _activedRoles)
        {
            if(!role._roleData._player.IsDead())
            {
                if(Vector3.Distance(role.transform.position, position) <= range)
                {
                    roles.Add(role);
                }
            }
        }

        return roles;
    }

    public EMMobaWarChessRoleRender GetRoleByData(EMMobaWarChessRole role)
    {
        foreach (var item in _activedRoles)
        {
            if (item._roleData != null && item._roleData._player._side == role._player._side && item._roleData._player._playerPosition == role._player._playerPosition)
                return item;
        }

        return null;
    }

    void HideRole()
    {
        foreach (var item in _rolePool)
        {
            Utility.SetActive(item.gameObject, false);
        }
    }

    EMMobaWarChessRoleRender GetRole()
    {
        foreach (var item in _rolePool)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        EMMobaWarChessRoleRender role = Instantiate(_rolePool[0]);
        Utility.SetParent(role.transform, _rolePool[0].transform.parent);
        _rolePool.Add(role);
        return role;
    }

    protected EMMobaWarChessTileRender _lastTile;
    protected EMMobaWarChessRoleRender _lastRole;
    private void Update()
    {
        if (EMMobaWarChessManager.Instance.UIPause)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = _gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                GameObject gameObj = hitInfo.collider.gameObject;
                if (gameObj.tag == "moba_warchess_hero")
                {
                    gameObj.transform.GetComponentInParent<EMMobaWarChessRoleRender>().MouseDown();
                }
                else if (gameObj.tag == "moba_warchess_tile")
                {
                    if(EMMobaWarChessManager.Instance._currentPlayer!=null && EMMobaWarChessManager.Instance._currentPlayer.IsPlayer)
                    {
                        gameObj.transform.GetComponentInParent<EMMobaWarChessTileRender>().OnClickMove();
                    }
                }
            }
        }
        else if(Input.GetMouseButtonDown(1))
        {
            Ray ray = _gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                GameObject gameObj = hitInfo.collider.gameObject;
                if (gameObj.tag == "moba_warchess_hero")
                {
                    EMMobaWarChessRoleRender roleRender = gameObj.transform.GetComponentInParent<EMMobaWarChessRoleRender>();
                    if (null != roleRender)
                    {
                        _ui.ShowPlayerDetail(roleRender._roleData);
                    }

                }
            }
        }
        else
        {
            Ray ray = _gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                GameObject gameObj = hitInfo.collider.gameObject;
                if (gameObj.tag == "moba_warchess_tile")
                {
                    if (EMMobaWarChessManager.Instance._currentPlayer != null && EMMobaWarChessManager.Instance._currentPlayer.IsPlayer && EMMobaWarChessManager.Instance._currentPlayer._state == EMMobaWarChessRole.State.Operating)
                    {
                        if (null != _lastTile)
                        {
                            _lastTile.MouseExit();
                            _lastTile = null;
                        }

                        EMMobaWarChessTileRender tile = gameObj.transform.GetComponentInParent<EMMobaWarChessTileRender>();
                        tile.MouseEnter();
                        _lastTile = tile;
                    }

                    if (null != _lastRole)
                    {
                        _lastRole.MouseExit();
                        _lastRole = null;
                    }
                }
                else if (gameObj.tag == "moba_warchess_hero")
                {
                    EMMobaWarChessRoleRender roleCurrent = gameObj.transform.GetComponentInParent<EMMobaWarChessRoleRender>();

                    if (roleCurrent != _lastRole)
                    {
                        if (null != _lastRole)
                        {
                            _lastRole.MouseExit();
                            _lastRole = null;
                        }

                        _lastRole = roleCurrent;
                        roleCurrent.MouseEnter();
                    }
                }
                else
                {
                    if(null != _lastTile)
                    {
                        _lastTile.MouseExit();
                        _lastTile = null;
                    }

                    if (null != _lastRole)
                    {
                        _lastRole.MouseExit();
                        _lastRole = null;
                    }
                }
            }
            else
            {
                if (null != _lastTile)
                {
                    _lastTile.MouseExit();
                    _lastTile = null;
                }

                if (null != _lastRole)
                {
                    _lastRole.MouseExit();
                    _lastRole = null;
                }
            }
        }
    }
}
