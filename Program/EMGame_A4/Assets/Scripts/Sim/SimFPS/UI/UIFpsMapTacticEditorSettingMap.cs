using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;


public class UIFpsMapTacticEditorSettingMap : MonoBehaviour  {

    public bool _useCells;
    public Image _mapImage;
    public CSMapTileBuild _cell;
    public RectTransform _container;

    public Button _play;
    public Button _speed;
    public Text _speedText;
    public Text _time;

    public UIFpsMapTacticEditorSettingMapPlayer[] _players;
    public UIFpsMapTacticEditorSettingMapPlayer[] _throw;
    public UIFpsMapTacticEditorSettingMapPlayer[] _aim;
    public Toggle[] _visibleSetting;

    public CSMapTileBuild[,] _tiles;
    public UIFpsMapEditorSelect.CfgFpsMap _cfgFpsMap;
    public CSMap _map;

    [HideInInspector]
    public int _currentPlayerIndex;
    [HideInInspector]
    public int _currentPlayerActionStepIndex;
    [HideInInspector]
    public CSTeamTactic _tactic;
    [HideInInspector]
    public UIFpsMapTacticEditorSetting _tacticSetting;

    public int _widthUnit;
    public int _heightUnit;

    public float _mapwidth;
    public float _mapheight;

    public float _cellWidth;
    public float _cellHeight;

    private void Awake()
    {
        foreach(var t in _visibleSetting)
        {
            t.onValueChanged.AddListener(OnVisibleSettingChanged);
        }
    }

    public void Init(UIFpsMapEditorSelect.CfgFpsMap cfgFpsMap)
    {
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].Init(null, i, this);
        }

        for (int i = 0; i < _throw.Length; i++)
        {
            _throw[i].InitBomb(null, this);
        }

        for (int i = 0; i < _aim.Length; i++)
        {
            _aim[i].InitAim(null, this);
        }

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

        _widthUnit = _cfgFpsMap.mapData._xUnit;
        _heightUnit = _cfgFpsMap.mapData._yUnit;

        _cellWidth = _mapwidth / _widthUnit;
        _cellHeight = _mapheight / _heightUnit;

        if (!_useCells)
            return;

        for (int y = 0; y < _heightUnit; y++)
        {
            for (int x = 0; x < _widthUnit; x++)
            {

                CSMapTileBuild cell = null;
                if (y * _widthUnit + x < _container.transform.childCount)
                {
                    cell = _container.transform.GetChild(y * _widthUnit + x).GetComponent<CSMapTileBuild>();
                }

                if (cell == null)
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

    public void Show(CSTeamTactic tactic, UIFpsMapTacticEditorSetting tacticSetting)
    {
        this.gameObject.SetActive(true);
        _tactic = tactic;
        _tacticSetting = tacticSetting;
        OnVisibleSettingChanged(true);
        StopPlay();
    }

    public List<UIFpsMapTacticEditorSettingMapPlayer> ShowPlayer(int playerIndex,int stepIndex)
    {
        StopPlay();

        _currentPlayerIndex = playerIndex;
        _currentPlayerActionStepIndex = stepIndex;
        List<UIFpsMapTacticEditorSettingMapPlayer> playAndBomb = new List<UIFpsMapTacticEditorSettingMapPlayer>();

        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].gameObject.SetActive(false);
            _throw[i].gameObject.SetActive(false);
            _aim[i].gameObject.SetActive(false);
        }

        TacticsActionGroup actionGroup = _tactic.GetPlayerActionGroup(playerIndex);

        _players[_currentPlayerIndex].Init(actionGroup._actions[stepIndex],playerIndex, this);
        _players[_currentPlayerIndex].gameObject.SetActive(true);
        _players[_currentPlayerIndex].SetPosition(actionGroup._actions[stepIndex]._targetPositionX, actionGroup._actions[stepIndex]._targetPositionY);
        _players[_currentPlayerIndex].ShowEditEffect(true);
        _players[_currentPlayerIndex].CanEdit(true);

       playAndBomb.Add(_players[_currentPlayerIndex]);
        if (actionGroup._actions[stepIndex]._action == TacticsAction.ActionType.throwFlash ||
            actionGroup._actions[stepIndex]._action == TacticsAction.ActionType.throwGrenade ||
            actionGroup._actions[stepIndex]._action == TacticsAction.ActionType.throwSmoke)
        {
            _players[_currentPlayerIndex].ShowEditEffect(false);
            _players[_currentPlayerIndex].CanEdit(false);
            _throw[_currentPlayerIndex].InitBomb(actionGroup._actions[stepIndex],this);
            _throw[_currentPlayerIndex].SetPosition((int)actionGroup._actions[stepIndex]._params[0], (int)actionGroup._actions[stepIndex]._params[1]);
            _throw[_currentPlayerIndex].gameObject.SetActive(true);
            _throw[_currentPlayerIndex].ShowEditEffect(true);
            _throw[_currentPlayerIndex].CanEdit(true);
            playAndBomb.Add(_throw[_currentPlayerIndex]);
        }

        if(actionGroup._actions[stepIndex]._action == TacticsAction.ActionType.aim)
        {
            _players[_currentPlayerIndex].ShowEditEffect(false);
            _players[_currentPlayerIndex].CanEdit(false);
            _aim[_currentPlayerIndex].InitAim(actionGroup._actions[stepIndex], this);
            _aim[_currentPlayerIndex].SetPosition((int)actionGroup._actions[stepIndex]._params[0], (int)actionGroup._actions[stepIndex]._params[1]);
            _aim[_currentPlayerIndex].gameObject.SetActive(true);
            _aim[_currentPlayerIndex].ShowEditEffect(true);
            _aim[_currentPlayerIndex].CanEdit(true);
            playAndBomb.Add(_aim[_currentPlayerIndex]);
        }

        return playAndBomb;
    }


    public bool _pathBrush;
    public bool _blockBrush;
    public bool _coverBrush;
    public bool _hotpointBrush;
    public bool _AsiteBrush;
    public bool _BsiteBrush;
    public bool _CTSpawnBrush;
    public bool _TSpawnBrush;

    void OnVisibleSettingChanged(bool value)
    {
        _pathBrush = false;
        _blockBrush = false;
        _coverBrush = false;
        _hotpointBrush = false;
        _AsiteBrush = false;
        _BsiteBrush = false;
        _CTSpawnBrush = false;
        _TSpawnBrush = false;

        foreach (var btn in _visibleSetting)
        {
            if (btn.name == "path" && btn.isOn)
            {
                _pathBrush = true;
            }
            else if (btn.name == "block" && btn.isOn)
            {
                _blockBrush = true;
            }
            else if (btn.name == "cover" && btn.isOn)
            {
                _coverBrush = true;
            }
            else if (btn.name == "hotpoint" && btn.isOn)
            {
                _hotpointBrush = true;
            }
            else if (btn.name == "Asite" && btn.isOn)
            {
                _AsiteBrush = true;
            }
            else if (btn.name == "Bsite" && btn.isOn)
            {
                _BsiteBrush = true;
            }
            else if (btn.name == "CTSpawn" && btn.isOn)
            {
                _CTSpawnBrush = true;
            }
            else if (btn.name == "TSpawn" && btn.isOn)
            {
                _TSpawnBrush = true;
            }
        }

    }

    public UIFpsMapTacticEditorMapPlayer[] _simPlayer;
    public bool _isPlaying;
    public bool _isPlayingPause;
 
    public void Play()
    {
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].gameObject.SetActive(false);
            _throw[i].gameObject.SetActive(false);
            _aim[i].gameObject.SetActive(false);
        }

        if(!_isPlaying)
        {
            CSTeamSide side = (CSTeamSide)Enum.Parse(typeof(CSTeamSide), _tactic._tacticType);
            for (int i = 0; i < 5; i++)
            {
                _simPlayer[i].Init(i, side, _tactic.GetPlayerActionGroup(i)._actions);
                Utility.SetActive(_simPlayer[i].gameObject, true);
            }

            StopCoroutine("PlayTactic");
            StartCoroutine("PlayTactic");
            _isPlaying = true;
            _isPlayingPause = true;
        }

        if(!_isPlayingPause)
        {
            _isPlayingPause = true;
            _play.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/fps", "btn_play");
        }
        else
        {
            _isPlayingPause = false;
            _play.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/fps", "btn_pause");
        }

        _speedText.text = UIFpsMapTacticEditorMap._roundTickSpeed.ToString() + "X";
    }

    public void OnSpeed()
    {
        UIFpsMapTacticEditorMap._roundTickSpeed = (UIFpsMapTacticEditorMap._roundTickSpeed) % 5 + 1;
        _speedText.text = UIFpsMapTacticEditorMap._roundTickSpeed.ToString() + "X";
    }

    public void StopPlay()
    {
        for (int i = 0; i < 5; i++)
        {
            Utility.SetActive(_simPlayer[i].gameObject, false);
        }

        StopCoroutine("PlayTactic");

        _isPlaying = false;
        _isPlayingPause = false;
        _play.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/fps", "btn_play");

        int timeCount = 0;
        int min = (timeCount) / 60;
        int second = (timeCount) % 60;
        string time = string.Format("{0:D2}:{1:D2}", min, second);
        _time.text = time;

        _speedText.text = UIFpsMapTacticEditorMap._roundTickSpeed.ToString() + "X";
    }

    public void Restart()
    {
        StopPlay();
        Play();
    }

    public Vector2 GetMapPosition(Vector2 pos)
    {
        _mapwidth = _container.sizeDelta.x;
        _mapheight = _container.sizeDelta.y;

        int widthUnit = _cfgFpsMap.mapData._xUnit;
        int heightUnit = _cfgFpsMap.mapData._yUnit;

        _cellWidth = _mapwidth / widthUnit;
        _cellHeight = _mapheight / heightUnit;

        if (_useCells)
            return _tiles[(int)pos.x, (int)pos.y].GetComponent<RectTransform>().anchoredPosition;
        else
        {
            return new Vector2(pos.x * _cellWidth - _mapwidth/2 + _cellWidth/2, pos.y * _cellHeight - _mapheight/2 + _cellHeight/2);
        }
    }

    IEnumerator PlayTactic()
    {
        int timeCount = 0;
        while (true)
        {
            if(_isPlayingPause)
            {
                yield return new WaitForSeconds(UIFpsMapTacticEditorMap._roundTickTime / UIFpsMapTacticEditorMap._roundTickSpeed);
            }
            else
            {
                timeCount++;

                int min = (timeCount) / 60;
                int second = (timeCount) % 60;
                string time = string.Format("{0:D2}:{1:D2}", min, second);
                _time.text = time;

                yield return new WaitForSeconds(UIFpsMapTacticEditorMap._roundTickTime / UIFpsMapTacticEditorMap._roundTickSpeed);

                bool finished = true;
                for (int i = 0; i < 5; i++)
                {
                    if (_simPlayer[i].TickMove())
                        finished = false;
                }

                if (finished)
                    yield break;
            }
       
        }
    }


    #region throw
    public ParticleSystem _bombFlash;
    public ParticleSystem _bombSmoke;
    public ParticleSystem _bombGrenade;

    private List<ParticleSystem> _bombFlashList;
    private List<ParticleSystem> _bombSmokeList;
    private List<ParticleSystem> _bombGrenadeList;

    public AudioSource PlaySound(CSGameManager.CSSoundType type, CSPlayer player)
    {
         
        switch (type)
        {
            case CSGameManager.CSSoundType.Shot:
                if (player.PrimaryWeapon == EMWeapon.NONE)
                {
                    AudioNameEnum name1 = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), player.SecondaryWeapon.ToString());
                    AudioManager.Instance.PlayAudioEffect(name1, false, 0, 0.1F);
                }
                else
                {
                    AudioNameEnum name2 = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), player.PrimaryWeapon.ToString());
                    AudioManager.Instance.PlayAudioEffect(name2, false, 0, 0.1F);
                }
                break;
            case CSGameManager.CSSoundType.CTWin:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.CTWin, false, 0);
            case CSGameManager.CSSoundType.TWin:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.TWin, false, 0);
            case CSGameManager.CSSoundType.BombHasBeenPlanted:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.BombHasBeenPlanted, false, 0);
            case CSGameManager.CSSoundType.BombWarning:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.BombWarning, false, 0);
            case CSGameManager.CSSoundType.StartDefuse:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.StartDefuse, false, 0);
            case CSGameManager.CSSoundType.DefuseSuccess:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.DefuseSuccess, false, 0);
            case CSGameManager.CSSoundType.StartPlant:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.StartPlant, false, 0);
            case CSGameManager.CSSoundType.Reload1:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.reload1, false, 0);
            case CSGameManager.CSSoundType.Reload2:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.reload2, false, 0);
            case CSGameManager.CSSoundType.Reload3:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.reload3, false, 0);
            case CSGameManager.CSSoundType.BigBomb1:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.c4_explode, false, 0, 0.6F);

            case CSGameManager.CSSoundType.Flashbang:
                AudioNameEnum name = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), CSGameManager.CSSoundType.Flashbang.ToString());
                return AudioManager.Instance.PlayAudioEffect(name, false, 0, 0.2F);
            case CSGameManager.CSSoundType.HighExplosiveGrenade:
                name = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), CSGameManager.CSSoundType.HighExplosiveGrenade.ToString());
                return AudioManager.Instance.PlayAudioEffect(name, false, 0, 0.2F);
            case CSGameManager.CSSoundType.SmokeGrenade:
                name = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), CSGameManager.CSSoundType.SmokeGrenade.ToString());
                return AudioManager.Instance.PlayAudioEffect(name, false, 0, 0.1F);
            case CSGameManager.CSSoundType.Dagger:
                return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.knife_hit1, false, 0, 0.2F);
        }
    
        return null;
    }

    ParticleSystem GetBombFlash()
    {
        if (_bombFlashList == null)
            _bombFlashList = new List<ParticleSystem>();

        for (int i = 0; i < _bombFlashList.Count; i++)
        {
            if (!_bombFlashList[i].gameObject.activeSelf)
                return _bombFlashList[i];
        }

        ParticleSystem ps = GameObject.Instantiate(_bombFlash);
        ps.transform.SetParent(this.gameObject.transform);
        ps.transform.localScale = _bombFlash.transform.localScale;
        _bombFlashList.Add(ps);
        return ps;
    }

    ParticleSystem GetBombSmoke()
    {
        if (_bombSmokeList == null)
            _bombSmokeList = new List<ParticleSystem>();

        for (int i = 0; i < _bombSmokeList.Count; i++)
        {
            if (!_bombSmokeList[i].gameObject.activeSelf)
                return _bombSmokeList[i];
        }

        ParticleSystem ps = GameObject.Instantiate(_bombSmoke);
        ps.transform.SetParent(this.gameObject.transform);
        ps.transform.localScale = _bombSmoke.transform.localScale;
        _bombSmokeList.Add(ps);
        return ps;
    }

    ParticleSystem GetBombGrenade()
    {
        if (_bombGrenadeList == null)
            _bombGrenadeList = new List<ParticleSystem>();

        for (int i = 0; i < _bombGrenadeList.Count; i++)
        {
            if (!_bombGrenadeList[i].gameObject.activeSelf)
                return _bombGrenadeList[i];
        }

        ParticleSystem ps = GameObject.Instantiate(_bombGrenade);
        ps.transform.SetParent(this.gameObject.transform);
        ps.transform.localScale = _bombGrenade.transform.localScale;
        _bombGrenadeList.Add(ps);
        return ps;
    }

    public void ThrowBombFlash(Vector2 position)
    {
        ParticleSystem ps = GetBombFlash();
        ps.transform.localPosition = GetMapPosition(position);
        ps.gameObject.SetActive(false);
        ps.gameObject.SetActive(true);
        PlaySound(CSGameManager.CSSoundType.Flashbang, null);
    }

    public void ThrowBombSmoke(Vector2 position)
    {
        ParticleSystem ps = GetBombSmoke();
        ps.transform.localPosition = GetMapPosition(position);
        ps.gameObject.SetActive(false);
        ps.gameObject.SetActive(true);
        PlaySound(CSGameManager.CSSoundType.SmokeGrenade, null);
    }

    public void ThrowBombGrenade(Vector2 position)
    {
        ParticleSystem ps = GetBombGrenade();
        ps.transform.localPosition = GetMapPosition(position);
        ps.gameObject.SetActive(false);
        ps.gameObject.SetActive(true);
        PlaySound(CSGameManager.CSSoundType.HighExplosiveGrenade, null);
    }
    #endregion
}
