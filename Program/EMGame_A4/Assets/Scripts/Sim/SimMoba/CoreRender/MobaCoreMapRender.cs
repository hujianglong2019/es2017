using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MobaCoreMapRender : MonoBehaviour
{
    public Renderer _render;

    public GameObject _visible;

    protected GameObject[,] _visibles;

    private MobaCoreGame _game;

    private int _mapColumn;
    private int _mapRow;


    public Transform _monsters;
    public Transform _towers;

    private List<MobaCoreMonsterRender> _monstersList;
    private List<MobaCoreTowerRender> _towerList;

    /// <summary>
    /// 小兵显示
    /// </summary>
    public MobaCoreCreepWaveRenderManager _creepWaveRenderManager;

    public GameObject _battleEffect;
    public GameObject _battleChoiceEffect;

    public Vector3 _offset;

    float _scaleCoef;

    void Awake()
    {
        _scaleCoef = transform.localScale.x;
    }

    public void Tick(int tickCount)
    {
#if UNITY_EDITOR

        if (_game._map._mapTiles == null)
            return;

        for (int y = 0; y < _mapRow; y++)
        {
            for (int x = 0; x < _mapColumn; x++)
            {
                if (_game._map._mapTiles[x, y] != null && _game._map._mapTiles[x, y]._visionSide[1])
                {
                    _visibles[x, y].SetActive(true);
                }
                else
                {
                    _visibles[x, y].SetActive(false);
                }
            }
        }
#endif

        foreach (var m in _monstersList)
        {
            m.Tick(tickCount);
        }

        foreach (var t in _towerList)
        {
            t.Tick(tickCount);
        }

        _creepWaveRenderManager.Tick(tickCount);
    }

    public void Init(MobaCoreGame game)
    {
        _game = game;

        _mapColumn = _game._map._columnCount;
        _mapRow = _game._map._rowCount;

        _visibles = new GameObject[_mapColumn, _mapRow];
        _visible.SetActive(false);
        for (int y = 0; y< _mapRow; y++)
        {
            for(int x =0; x < _mapColumn; x ++)
            {
                GameObject obj = GameObject.Instantiate(_visible) as GameObject;
                obj.name = x.ToString() + "_" + y.ToString();
                obj.transform.SetParent(_visible.transform.parent);
                obj.transform.localScale = _visible.transform.localScale;
                obj.transform.localRotation = _visible.transform.localRotation;
                obj.transform.localPosition = GetMapPosition(x, y);
                _visibles[x, y] = obj;
            }
        }

        _monstersList = new List<MobaCoreMonsterRender>();
        for (int i=0;i< _monsters.childCount;i++)
        {
            Transform m = _monsters.GetChild(i);
            MobaCoreMonsterRender monster = m.GetComponent<MobaCoreMonsterRender>();
            if(monster!=null)
            {
                monster.Init(_game._map._monsters[monster._side][monster._type]);
                _monstersList.Add(monster);
            }
        }

        _towerList = new List<MobaCoreTowerRender>();
        for (int i = 0; i < _towers.childCount; i++)
        {
            Transform m = _towers.GetChild(i);
            MobaCoreTowerRender tower = m.GetComponent<MobaCoreTowerRender>();
            if (tower != null)
            {
                tower.Init(_game._map._towers[tower._side][tower._type]);
                _towerList.Add(tower);
            }
        }

        _creepWaveRenderManager.Init(_game._map._creepManager);
    }

    public Vector3 GetMapPosition(int x, int y, bool offset = true)
    {
        float w = _render.bounds.extents.x * 2/ _mapColumn;
        float h = _render.bounds.extents.y * 2 / _mapRow;

        float px = x * w + w / 2 - _render.bounds.extents.x;
        float py = y * h + h / 2 - _render.bounds.extents.y;

        if (offset)
            return new Vector3(px, py, 0) + _offset;
        else
            return new Vector3(px, py, 0);
    }

    public Vector3 GetMapTargetPosition(int x, int y, int posIndex, float dx = 1, float dy = 1)
    {
        return GetMapPosition(x, y);

        float w = _render.bounds.extents.x / _mapColumn;
        float h = _render.bounds.extents.y / _mapRow;

        Vector3[] pos = new Vector3[12];
        pos[0] = new Vector3(1 * w / 2, 1 * h / 2, 0);
        pos[1] = new Vector3(0 * w / 2, 1 * h / 2, 0);
        pos[2] = new Vector3(1 * w / 2, 0 * h / 2, 0);
        pos[3] = new Vector3(-1 * w / 2, 1 * h / 2, 0);
        pos[4] = new Vector3(0 * w / 2, 0 * h / 2, 0);
        pos[5] = new Vector3(1 * w / 2, -1 * h / 2, 0);

        pos[6] = new Vector3(-1 * w / 2, -1 * h / 2, 0);
        pos[7] = new Vector3(-1 * w / 2, 0 * h / 2, 0);
        pos[8] = new Vector3(0 * w / 2, -1 * h / 2, 0);
        pos[9] = new Vector3(-1 * w / 2, 1 * h / 2, 0);
        pos[10] = new Vector3(0 * w / 2, 0 * h / 2, 0);
        pos[11] = new Vector3(1 * w / 2, -1 * h / 2, 0);

        pos[posIndex].x *= dx;
        pos[posIndex].y *= dy;
        return GetMapPosition(x,y) + pos[posIndex];
        //return GetMapPosition(x, y);
    }

    public void ShowBattleEffect(int x, int y)
    {
        _battleEffect.transform.position = GetMapPosition(x, y);
        _battleEffect.SetActive(true);
    }

    public void ShowBattleChoiceEffect(int x, int y)
    {
        _battleChoiceEffect.transform.position = GetMapPosition(x, y);
        _battleChoiceEffect.SetActive(true);
    }

    public void HideBattleEffect()
    {
        _battleEffect.SetActive(false);
    }

    public void HideBattleChoiceEffect()
    {
        _battleChoiceEffect.SetActive(false);
    }
}
