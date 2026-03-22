using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[ExecuteInEditMode]
public class EMMobaWarChessBackGroundManager : MonoBehaviour
{
    public int _mapSize;

    public GameObject _tilesParent;
    public GameObject[] _tiles;

    public GameObject _treesParent;
    public GameObject[] _trees;

    public GameObject _plantsParent;
    public GameObject[] _plants;

    public GameObject _rocksParent;
    public GameObject[] _rocks;

    [HideInInspector]
    public GameObject _objs;

    public Vector2 _treeSizeRandom;
    public float _treeWeight;
    public float _plantWeight;
    public float _rockWeight;

    public Light _light1, _light2, _light3;

    private void Awake()
    {
        _tiles = new GameObject[_tilesParent.transform.childCount];
        for(int i=0;i< _tilesParent.transform.childCount;i++)
        {
            _tiles[i] = _tilesParent.transform.GetChild(i).gameObject;
        }

        _trees = new GameObject[_treesParent.transform.childCount];
        for (int i = 0; i < _treesParent.transform.childCount; i++)
        {
            _trees[i] = _treesParent.transform.GetChild(i).gameObject;
        }

        _plants = new GameObject[_plantsParent.transform.childCount];
        for (int i = 0; i < _plantsParent.transform.childCount; i++)
        {
            _plants[i] = _plantsParent.transform.GetChild(i).gameObject;
        }

        _rocks = new GameObject[_rocksParent.transform.childCount];
        for (int i = 0; i < _rocksParent.transform.childCount; i++)
        {
            _rocks[i] = _rocksParent.transform.GetChild(i).gameObject;
        }
    }

    public void Build()
    {
        if (_objs != null)
            return;

        _objs = new GameObject("_objs");
        _objs.transform.SetParent(this.transform);
        _objs.transform.localPosition = Vector3.zero;
        _objs.transform.localPosition = new Vector3(-_mapSize / 2 + 0.5f, 0f, -_mapSize / 2 + 0.5f);

        for (int x=0;x<_mapSize;x++)
        {
            for (int y = 0; y < _mapSize; y++)
            {
                int tileIndex = UnityEngine.Random.Range(0, _tiles.Length);
                GameObject tile = GameObject.Instantiate(_tiles[tileIndex]);
                tile.name = x + "_" + y;
                tile.transform.SetParent(_objs.transform);
                tile.transform.localPosition = new Vector3(x, _tiles[tileIndex].transform.localPosition.y, y);
                Utility.SetActive(tile, true);

                string layer = "CareerScene_Background";
                //bool inArea = false;
                //foreach (var item in EMMobaWarChessManager.Instance._render._mapRender._grounds)
                //{
                //    if(item.transform.position == tile.transform.position)
                //    {
                //        layer = "CareerScene";
                //        inArea = true;
                //        break;
                //    }
                //}

                //if (inArea)
                //    continue;

                SetLayer(tile, layer);

                float weight = UnityEngine.Random.Range(0f, 1f);
                if (weight < _treeWeight)
                {
                    int treeIndex = UnityEngine.Random.Range(0, _trees.Length);
                    GameObject item = GameObject.Instantiate(_trees[treeIndex]);
                    item.transform.SetParent(tile.transform);
                    float scale = UnityEngine.Random.Range(_treeSizeRandom.x, _treeSizeRandom.y) * _trees[treeIndex].transform.localScale.x;
                    item.transform.localScale = new Vector3(scale, scale, scale);
                    item.transform.localPosition = new Vector3(0, (1f - scale)/2F, 0) ;
                    Utility.SetActive(item, true);
                    SetLayer(item, layer);
                    continue;
                }

                //weight = UnityEngine.Random.Range(0f, 1f);
                //if (weight < _plantWeight)
                //{
                //    GameObject item = GameObject.Instantiate(_plants[UnityEngine.Random.Range(0, _plants.Length)]);
                //    item.transform.SetParent(tile.transform);
                //    item.transform.localPosition = new Vector3(0f,0.5f,0f);
                //    Utility.SetActive(item, true);
                //    SetLayer(item, layer);
                //    continue;
                //}

                //weight = UnityEngine.Random.Range(0f, 1f);
                //if (weight < _rockWeight)
                //{
                //    int rockIndex = UnityEngine.Random.Range(0, _rocks.Length);
                //    GameObject item = GameObject.Instantiate(_rocks[rockIndex]);
                //    item.transform.SetParent(tile.transform);
                //    item.transform.localPosition = new Vector3(0, (1f - _rocks[rockIndex].transform.localScale.x) / 2F, 0);
                //    Utility.SetActive(item, true);
                //    SetLayer(item, layer);
                //    continue;
                //}
            }
        }

        //SetLayer(_objs, "CareerScene_Background");
    }

    public void Show()
    {
        for (int x = 0; x < _mapSize; x++)
        {
            for (int y = 0; y < _mapSize; y++)
            {
                string tileName = x + "_" + y;
                GameObject tile = _objs.transform.Find(tileName).gameObject;

                string layer = "CareerScene_Background";
                bool inArea = false;
                foreach (var item in EMMobaWarChessManager.Instance._render._mapRender._grounds)
                {
                    if (item.transform.position == tile.transform.position)
                    {
                        tile.transform.DetachChildren();
                        layer = "CareerScene";
                        inArea = true;
                        break;
                    }
                }

                SetLayer(tile, layer);
            }
        }

        //SetLayer(_objs, "CareerScene_Background");
    }

    private void OnEnable()
    {
        //Build();
    }

    private void OnDisable()
    {
        //if (_objs != null)
        //    Destroy(_objs);
    }

    public void Hide(int x,int y)
    {
        string name = x + "_" + y;
        if(_objs!=null)
        {
            Transform tile = _objs.transform.Find(name);
            if (tile != null)
            {
                for(int i=0;i<tile.transform.childCount;i++)
                {
                    Utility.SetActive(tile.transform.GetChild(i).gameObject, false);
                }
                //SetLayer(tile.gameObject, "CareerScene");
            }
        }
    }

    void SetLayer(GameObject obj,string layerName)
    {
        obj.layer = LayerMask.NameToLayer(layerName);
        for(int i=0;i<obj.transform.childCount;i++)
        {
            SetLayer(obj.transform.GetChild(i).gameObject,layerName);
        }
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Q))
        {
            this._objs.SetActive(!this._objs.activeSelf);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            _light1.intensity += 0.1f;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            _light1.intensity -= 0.1f;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            _light2.intensity += 0.1f;
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            _light2.intensity -= 0.1f;
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            _light3.intensity += 0.1f;
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            _light3.intensity -= 0.1f;
        }
#endif
    }
}
