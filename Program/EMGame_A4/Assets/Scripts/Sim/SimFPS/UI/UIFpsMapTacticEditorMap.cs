using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;


public class UIFpsMapTacticEditorMap : MonoBehaviour  {

    public bool _useCells;
    public Image _mapImage;
    public CSMapTileBuild _cell;
    public RectTransform _container;
    public UIFpsMapTacticEditorMapPlayer _player;
    public Button _btnPlay;
    public Button _btnSpeed;
    public Text _speedText;
    public Text _time;

    private List<UIFpsMapTacticEditorMapPlayer> _players;
    private CSTeamTactic _tactic;
    private CSMapTileBuild[,] _tiles;
    public UIFpsMapEditorSelect.CfgFpsMap _cfgFpsMap;
    private float _mapwidth;
    private float _mapheight;
    private float _cellWidth;
    private float _cellHeight;

    public static float _roundTickTime = 1f;
    public static int _roundTickSpeed = 1;

    void Awake()
    {
        _btnPlay.onClick.AddListener(Play);
        _btnSpeed.onClick.AddListener(OnSpeed);
        _players = new List<UIFpsMapTacticEditorMapPlayer>();
        _players.Add(_player);
        while(_players.Count<5)
        {
            UIFpsMapTacticEditorMapPlayer p = GameObject.Instantiate(_player);
            p.GetComponent<RectTransform>().SetParent(_player.transform.parent);
            p.GetComponent<RectTransform>().localPosition = _player.GetComponent<RectTransform>().localPosition;
            p.GetComponent<RectTransform>().localScale = _player.GetComponent<RectTransform>().localScale;
            p.GetComponent<RectTransform>().localRotation = _player.GetComponent<RectTransform>().localRotation;
            _players.Add(p);
        }
    }

    public void Init(UIFpsMapEditorSelect.CfgFpsMap cfgFpsMap)
    {
        if (_container == null)
        {
            return;
        }

        for (int x = 0; x < _container.transform.childCount; x++)
        {
            //Destroy(_container.transform.GetChild(x).gameObject);
            Utility.SetActive(_container.transform.GetChild(x).gameObject, false);
        }

        _cfgFpsMap = cfgFpsMap;
        _mapImage.sprite = _cfgFpsMap.mapSprite;
    
        if (_cfgFpsMap.mapData._mapTiles == null || _cfgFpsMap.mapData._mapTiles.Length == 0)
        {
            _cfgFpsMap.mapData._mapTiles = new CSMapTile[_cfgFpsMap.mapData._xUnit, _cfgFpsMap.mapData._yUnit];
        }

        this._tiles = new CSMapTileBuild[_cfgFpsMap.mapData._xUnit, _cfgFpsMap.mapData._yUnit];

        _mapwidth = _container.sizeDelta.x;
        _mapheight = _container.sizeDelta.y;

        int widthUnit = _cfgFpsMap.mapData._xUnit;
        int heightUnit = _cfgFpsMap.mapData._yUnit;

        _cellWidth = _mapwidth / widthUnit;
        _cellHeight = _mapheight / heightUnit;

        if (!_useCells)
            return;

        for (int y = 0; y < heightUnit; y++)
        {
            for (int x = 0; x < widthUnit; x++)
            {
                CSMapTileBuild cell = null;
                if (y * widthUnit + x < _container.transform.childCount)
                {
                    cell = _container.transform.GetChild(y * widthUnit + x).GetComponent<CSMapTileBuild>();
                }

                if(cell==null)
                    cell = GameObject.Instantiate(_cell);

                cell.name = x.ToString() + "_" + y.ToString();
                cell.transform.SetParent(this._container.transform);
                cell.transform.localPosition = Vector3.zero;
                cell.transform.localScale = Vector3.one;
                cell.GetComponent<RectTransform>().sizeDelta = new Vector2(_cellWidth, _cellHeight);


                cell.GetComponent<RectTransform>().anchoredPosition = new Vector2(x * _cellWidth - _mapwidth / 2 + _cellWidth / 2, y * _cellHeight - _mapheight / 2 + _cellHeight / 2);

                cell.Init(null, x, y);
                cell.gameObject.SetActive(true);

                this._tiles[x, y] = cell;

                //读取数据 如果_map有数据
                if (_cfgFpsMap.mapData._mapTiles[x, y] != null)
                {
                    this._tiles[x, y]._mapTileData = _cfgFpsMap.mapData._mapTiles[x, y];
                }

                this._tiles[x, y]._mapTileData.InitVisible(_cfgFpsMap.mapData);
            }
        }
    }

    public void Show(CSTeamTactic tactic)
    {
        _tactic = tactic;
        _roundTickTime = 1f;
        _roundTickSpeed = 1;
        Play();
    }

    void Play()
    {
        CSTeamSide side = (CSTeamSide)Enum.Parse(typeof(CSTeamSide), _tactic._tacticType);
        for (int i = 0; i < 5; i++)
        {
            _players[i].Init(i, side, _tactic.GetPlayerActionGroup(i)._actions);
        }

        StopCoroutine("PlayTactic");
        StartCoroutine("PlayTactic");

        _speedText.text = _roundTickSpeed.ToString() + "X";
    }

    void OnSpeed()
    {
        _roundTickSpeed = (_roundTickSpeed) % 5 + 1;
        _speedText.text = _roundTickSpeed.ToString() + "X";
    }

    public Vector2 GetMapPosition(Vector2 pos)
    {
        _mapwidth = _container.sizeDelta.x;
        _mapheight = _container.sizeDelta.y;

        int widthUnit = _cfgFpsMap.mapData._xUnit;
        int heightUnit = _cfgFpsMap.mapData._yUnit;

        _cellWidth = _mapwidth / widthUnit;
        _cellHeight = _mapheight / heightUnit;

        if(_useCells)
            return _tiles[(int)pos.x, (int)pos.y].GetComponent<RectTransform>().anchoredPosition;
        else
        {
            return new Vector2(pos.x * _cellWidth - _mapwidth / 2 + _cellWidth / 2, pos.y * _cellHeight - _mapheight / 2 + _cellHeight / 2);
        }
    }

    IEnumerator PlayTactic()
    {
        int timeCount = 0;
        while(true)
        {
            timeCount++;

            int min = (timeCount) / 60;
            int second = (timeCount) % 60;
            string time = string.Format("{0:D2}:{1:D2}", min, second);
            _time.text = time;

            yield return new WaitForSeconds(_roundTickTime/ _roundTickSpeed);

            bool finished = true;
            for (int i = 0; i < 5; i++)
            {
                if (_players[i].TickMove())
                    finished = false;
            }

            if (finished)
                yield break;
        }

    }

}
