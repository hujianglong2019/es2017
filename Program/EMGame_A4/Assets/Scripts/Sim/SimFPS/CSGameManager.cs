using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using UnityStandardAssets.ImageEffects;
using System.IO;
using System.Text;


public class CSGameManager : SingletonMonoBehaviour<CSGameManager>  {

    public MobaGameData _gameData;

    [HideInInspector]
    public bool _inGameMode;

    [HideInInspector]
    public bool _inTestMode;//测试模式

    [HideInInspector]
    public CSGame _game;

    [HideInInspector]
    public CSTeam[] _teams
    {
        get
        {
           return _game._teams;
        }
    }

    [HideInInspector]
    public CSMap _map;

    [HideInInspector]
    public string _loggerText;

    [HideInInspector]
    private BlurOptimized _blurEffect;

    [HideInInspector]
    public bool _preMatchSetting = false;

    [HideInInspector]
    public EMTeam _teamData1, _teamData2;

    public CSPlayerMoveAndRender _renderPlayer;
    [HideInInspector]
    public List<CSPlayerMoveAndRender> _renderPlayers;

    public int tickCount { private set; get; }

    protected float _roundEndTime = 1f;
    protected float _roundStartTime = 2f;

    [HideInInspector]
    public float _roundTickTime ;
    public const float _roundTickTimeDefault = 0.25f;

    public bool _bRoundPause;

    private AudioSource BombWarning;

    public CSMapRender _mapRender;

    protected override void Awake()
    {
        base.Awake();
        _blurEffect = GetComponentInChildren<BlurOptimized>();

        _inGameMode = !GameManager.Exists;

        _renderPlayers = new List<CSPlayerMoveAndRender>();
        _renderPlayers.Add(_renderPlayer);
        for (int i=0;i<9;i++)
        {
            CSPlayerMoveAndRender p = GameObject.Instantiate(_renderPlayer);
            p.transform.SetParent(_renderPlayer.transform.parent);
            p.transform.localPosition = _renderPlayer.transform.localPosition;
            p.transform.localRotation = _renderPlayer.transform.localRotation;
            p.transform.localScale = _renderPlayer.transform.localScale;
            _renderPlayers.Add(p);
        }

        _roundTickTime = _roundTickTimeDefault;
    }

    private void Start()
    {
        if (_inGameMode)
        {
            StartGame_Test(_gameData);
        }
    }

    public void ShowBlurEffect(bool enable)
    {
        _blurEffect.enabled = enable;
    }

    public CSPlayer GetPlayer(int side, int pos)
    {
       return this._teams[side]._players[pos];
    }

    void StartGame_Test(MobaGameData gamedata)
    {
        _teamData1 = _gameData._team1;
        _teamData2 = _gameData._team2;

        _game = new CSGame();

        _map = CSMap.LoadMapData(GameConst.GameFpsMapDataFilePath, "train.data");
        _game.GameInit(_map, _teamData1, _gameData._teamMember1, _teamData2, _gameData._teamMember2);

        //string path = Path.Combine(GameConst.GameFpsMapDataFilePath, "train_1024.png").Replace('/'
        //            , Path.DirectorySeparatorChar);
        //string fileName = "file://" + path;

        //WWW www = new WWW(fileName);
        //while (!www.isDone)
        //{

        //}

        //if (www.error == null && null != www.texture)
        //{
        //    Sprite sp = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width, www.texture.height), Vector2.zero);
        //    _mapRender.render.material.SetTexture("_MainTex", sp.texture);
        //}

        GameInit();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="team1"></param>
    /// <param name="team2"></param>
    public void StartGame_Normal(EMMatch match)
    {
        if (match.Team1.GetClub()._data.id == GameManager.Instance._game.GetPlayerClub()._data.id)
        {
            _teamData1 = match.Team1;
            _teamData2 = match.Team2;
        }
        else
        {
            _teamData1 = match.Team2;
            _teamData2 = match.Team1;
        }

        EMTeamMember[] members1 = new EMTeamMember[5];
        List<EMTeamMember> ms1 = _teamData1.GetAllTeamMember();
     
        EMTeamMember[] members2 = new EMTeamMember[5];
        List<EMTeamMember> ms2 = _teamData2.GetAllTeamMember();

        for (int i = 0; i < 5; i++)
        {
            members1[i] = ms1[i];
            members2[i] = ms2[i];
        }

        _game = new CSGame();

        int mapid = match.FpsMapIds[0];
        if (match.Result != null)
        {
            mapid = match.FpsMapIds[match.Result.history.Count];
        }

        CSMap map = GameManager.Instance._game._fpsMapDatas[mapid].mapData;
        map._id = mapid;
        _game.GameInit(map, _teamData1, members1, _teamData2, members2);
        _mapRender.render.material.SetTexture("_MainTex", GameManager.Instance._game._fpsMapDatas[mapid].mapSprite.texture);

        GameInit();
        AudioManager.Instance.PlayerMusicBg(false,AudioNameEnum.FPS_Bg1,true);
    }

    void GameInit()
    {
        _map = _game._map;

        _loggerText = "";


        if (null != CSUIFpsSimMain.Instance)
        {
            CSUIFpsSimMain.Instance.Init();
            CSUIDagger.Instance.Init();
        }

        for (int i = 0; i < 2; i++)
        {
            foreach (var p in _teams[i]._players)
            {
                p._playerRender = _renderPlayers[i * 5 + p._index];
                p._playerRender.GameInit(p);
                p.OnThrowBombFlash += ThrowBombFlash;
                p.OnThrowBombGrenade += ThrowBombGrenade;
                p.OnThrowBombSmoke += ThrowBombSmoke;
            }
        }
    }
  
    void RoundInit()
    {
        if (BombWarning != null)
            BombWarning.Stop();

        _loggerText = "";

        BtnPlay(true);
    }

    void GameEnd()
    {
        for (int i = 0; i < 2; i++)
        {
            foreach (var p in _teams[i]._players)
            {
                Destroy(p._currentBHTree.transform.parent.gameObject);
            }
        }

        AudioManager.Instance.PlayerMusicBg(false, AudioNameEnum.bg1, true);

        CSUIFpsSimMain.Instance.OnFinishMatchEnd();

        if (BombWarning != null)
            BombWarning.Stop();

    
    }

    //写入流
    void WriteFile(string fileName, string str)
    {
        FileStream fs = new FileStream(Application.dataPath + "//" + fileName, FileMode.Create);   //打开一个写入流
        byte[] bytes = Encoding.UTF8.GetBytes(str);
        fs.Write(bytes, 0, bytes.Length);
        fs.Flush();     //流会缓冲，此行代码指示流不要缓冲数据，立即写入到文件。
        fs.Close();     //关闭流并释放所有资源，同时将缓冲区的没有写入的数据，写入然后再关闭。
        fs.Dispose();   //释放流所占用的资源，Dispose()会调用Close(),Close()会调用Flush();    也会写入缓冲区内的数据。
    }

    /// <summary>
    /// 开始游戏
    /// </summary>
    /// <param name="playerSideIsCT"></param>
    public void PlayGame(bool playerSideIsCT)
    {

#if UNITY_EDITOR

            //string winRateString = _map._mapName + "\n";
            ////for (int ti = 0; ti < _map._tTactics.Count; ti++)
            //for (int ti = 0; ti <1; ti++)
            //{
            //    //for (int cti = 0; cti < _map._ctTactics.Count; cti++)
            //    for (int cti = 0; cti < 1; cti++)
            //    {
            //        winRateString +=_map._tTactics[ti]._name + " vs " + _map._ctTactics[cti]._name + " : " + GetWinRate(100, _map._tTactics[ti], _map._ctTactics[cti])+"\n";
            //    }
            //}

            //Debug.LogWarning(winRateString);

            //WriteFile("FPSTacticsWinRate", winRateString);

            //Debug.Log(_map._tTactics[0]._name + " vs " + _map._ctTactics[6]._name + " : " + GetWinRate(100, _map._tTactics[0], _map._ctTactics[6]));
#endif

        if (playerSideIsCT)
        {
            _teams[0]._side = CSTeamSide.CT;
            _teams[1]._side = CSTeamSide.T;
        }
        else
        {
            _teams[0]._side = CSTeamSide.T;
            _teams[1]._side = CSTeamSide.CT;
        }

        foreach (var p in _teams[0]._players)
        {
            p.ResetECO();
            p.GameInitWeapon();
        }

        foreach (var p in _teams[1]._players)
        {
            p.ResetECO();
            p.GameInitWeapon();
        }

        StartCoroutine("GameSim");
    }


    /// <summary>
    /// 胜率测试
    /// </summary>
    /// <returns>true 返回 team1 对 team2 的 testTimes 场的胜率 </returns>
    public float GetWinRate(int testTimes,CSTeamTactic t_tactic, CSTeamTactic ct_tactic)
    {
        _inTestMode = true;
        _teams[0]._side = CSTeamSide.T;
        _teams[1]._side = CSTeamSide.CT;

        int winTimes = 0;
        for (int i = 0; i < testTimes; i++)
        {
            int seed = UnityEngine.Random.Range(0, int.MaxValue);
            _game._random = new System.Random(seed);
            _game.OverTimeGameInit();
            _game.RoundInitTestMode(t_tactic, ct_tactic);

            while (true)
            {
                CSGameStat.RoundWin matchEnd = _game.TickRound();
                if (matchEnd != CSGameStat.RoundWin.none)
                {
                    if(_game._teams[0]._gameStatistics._winRound > _game._teams[1]._gameStatistics._winRound)
                        winTimes += 1;
                    break;
                }
            }
        }

        float rate = (float)winTimes / testTimes;
        _inTestMode = false;
        return rate;
    }

    IEnumerator GameSim()
    {
        while(true)
        {
            if (null != CSUIFpsSimMain.Instance)
                CSUIFpsSimMain.Instance.ChangeTeamBtnColor((int)_game._teams[0]._side, (int)_game._teams[1]._side);
 
            if (_preMatchSetting)
                UIFpsRoundTacticSetting.Instance.ShowTacticSetting(false);

            while (_preMatchSetting) //战术设置时暂停模拟
            {
                yield return null;
            }

            CSGameStat.RoundWin winType = _game.TickRound();

            //一局比赛
            if (winType!= CSGameStat.RoundWin.none)
            {
                if (_roundTickTime > 0)
                    yield return new WaitForSeconds(_roundEndTime);

                //战术暂停相关
                _teams[0]._tacticSelected = null; //清空临时战术
                _teams[0]._playerEcoTypeSetting = CSRoundEcoType.auto; //重置经济局选择

                if (_roundTickTime > 0)
                {
                    _bRoundPause = true;
                    UIFpsRoundEnd.Instance.ShowRoundEnd(_game.IsEnd());
                    while (_bRoundPause)
                    {
                        yield return new WaitForEndOfFrame();
                    }
                }

                //比赛结束
                if (_game.IsEnd())
                {
                    _game.End();

                    GameEnd();

                    //快速模拟时刷新比分
                    CSUIFpsSimMain.Instance.RefreshScoreOnSimFinish(_game._teams[0]._gameStatistics._winRound, _game._teams[1]._gameStatistics._winRound);

                    yield break;
                }

                //加时赛
                if (_game.NeedOverTimeGame())
                {
                    _game.OverTimeGameInit();
                }

                RoundInit();
 
                CSTeamSide winSide = CSTeamSide.CT;
                if (winType == CSGameStat.RoundWin.win_t_bomb || winType == CSGameStat.RoundWin.win_t_kill)
                    winSide = CSTeamSide.T;

                string winTip = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT") + " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.WIN") + "!";
                if (winSide == CSTeamSide.T)
                    winTip = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T") + " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.WIN") + "!";
                CSUIFpsSimMain.Instance.ShowTips(winTip);


                yield return new WaitForSeconds(_roundTickTime);

                //快速模拟时刷新比分
                CSUIFpsSimMain.Instance.RefreshScoreOnSimFinish(_game._teams[0]._gameStatistics._winRound, _game._teams[1]._gameStatistics._winRound);
            }

            if (_roundTickTime > 0)
                yield return new WaitForSeconds(_roundTickTime);

        }
    }

    public void OnC4Defused()
    {
        if (BombWarning != null)
            BombWarning.Stop();
    }

    void OnC4Explode()
    {
        PlaySound(CSSoundType.BigBomb1, null);

        if (BombWarning != null)
            BombWarning.Stop();
    }

    public void OnC4Installed()
    {
        BombWarning = PlaySound(CSSoundType.BombWarning, null);
    }

    #region throw
    public ParticleSystem _bombFlash;
    public ParticleSystem _bombSmoke;
    public ParticleSystem _bombGrenade;

    private List<ParticleSystem> _bombFlashList;
    private List<ParticleSystem> _bombSmokeList;
    private List<ParticleSystem> _bombGrenadeList;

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
        ps.transform.SetParent(CSGameManager.Instance.gameObject.transform);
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
        ps.transform.SetParent(CSGameManager.Instance.gameObject.transform);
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
        ps.transform.SetParent(CSGameManager.Instance.gameObject.transform);
        _bombGrenadeList.Add(ps);
        return ps;
    }

    public void ThrowBombFlash(Vector2 position)
    {
        if (_inTestMode)
            return;

        if (Time.timeScale == 0 || _roundTickTime == 0)
            return;

        ParticleSystem ps = GetBombFlash();
        ps.transform.localPosition = _game._map.GetMapPosition(position);
        ps.gameObject.SetActive(false);
        ps.gameObject.SetActive(true);

        CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.Flashbang, null);
    }

    public void ThrowBombSmoke(Vector2 position)
    {
        if (_inTestMode)
            return;

        if (Time.timeScale == 0 || _roundTickTime == 0)
            return;

        ParticleSystem ps = GetBombSmoke();
        ps.transform.localPosition = _game._map.GetMapPosition(position);
        ps.gameObject.SetActive(false);
        ps.gameObject.SetActive(true);

        CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.SmokeGrenade, null);
    }

    public void ThrowBombGrenade(Vector2 position)
    {
        if (_inTestMode)
            return;

        if (Time.timeScale == 0 || _roundTickTime == 0)
            return;

        ParticleSystem ps = GetBombGrenade();
        ps.transform.localPosition = _game._map.GetMapPosition(position);
        ps.gameObject.SetActive(false);
        ps.gameObject.SetActive(true);

        CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.HighExplosiveGrenade, null);
    }

    #endregion

    #region Game Controller UI
    public void BtnPlay(bool bPlay)
    {
        if (bPlay)
            Time.timeScale = 1; //_roundTickTime =0.1f;
        else
        {
            Time.timeScale = 0; //_roundTickTime = float.MaxValue;
            if (BombWarning != null)
                BombWarning.Stop();
        }
    }

    public bool IsPuase()
    {
        if (Time.timeScale == 0)
            return true;
        return false;
    }

    public void BtnSpeed(int scale)
    {
        _roundTickTime = _roundTickTimeDefault / scale;

        if(scale!=1)
        {
            if (BombWarning != null)
                BombWarning.Stop();
        }
    }

    public void BtnNextRound()
    {
        _roundTickTime = 0;
    }
    #endregion

    #region Record Event
    public void RecordPlayKill(int team, int killer, int killed,EMWeapon weapon,bool headShot = false)
    {
        if (_inTestMode)
            return;

            /*
             * <color=#00ff00>01'02''   </color><color=#1a48ff> <i>DFS</i></color> killed <color=#ff421a> <i>DFS</i></color> with Glock18 in site A.
             * */

        string timeFormat = "<color=#c6c6c6>_time</color>";
        string ctFormat = "<color=#22a9ff><i>_name</i></color>";
        string tFormat = "<color=#ff4b2d><i>_name</i></color>";


        string killFormat = ctFormat;
        string killedFormat = tFormat;

  
        if (_game._teams[team]._side ==  CSTeamSide.T)
        {
            killFormat = tFormat;
            killedFormat = ctFormat;
        }

        int min = (CSGameCfg._roundTime - _game._stat._currentRountTime) / 60;
        int second = (CSGameCfg._roundTime - _game._stat._currentRountTime) % 60;
        string time = string.Format("{0:D2}'{1:D2}''", min, second);

        string text = timeFormat.Replace("_time", time)+"   ";

        text += killFormat.Replace("_name", _game._teams[team]._players[killer].GetPlayerName());

        int td = (1 - team) * (1 - team);

        if (!headShot)
        {
            text += "   <sprite=\"fps\" name=\"" + weapon + "\">   ";
        }   
        else
        {
            text += "   <sprite=\"fps\" name=\"" + weapon + "\"> ";
            text += "<sprite=\"fps\" name=\"HeadBoom\">    ";
        }

        text += killedFormat.Replace("_name", _game._teams[td]._players[killed].GetPlayerName());
        text += ".";

        _loggerText += text + "\n";

    }

    public void RecordTactic(int team, string tacticName)
    {
        if (_inTestMode)
            return;
        /*
         * <color=#00ff00>01'02''   </color><color=#1a48ff> <i>DFS</i></color> killed <color=#ff421a> <i>DFS</i></color> with Glock18 in site A.
         * */

        string timeFormat = "<color=#00ff00>_time</color>";
        string ctFormat = "<color=#22a9ff><i>_name</i></color>";
        string tFormat = "<color=#ff421a><i>_name</i></color>";
        string tacticFormat = "<color=#00ff00>_name</color>";

        string teamFormat = ctFormat;

        if (_game._teams[team]._side == CSTeamSide.T)
        {
            teamFormat = tFormat;
        }

        int min = (CSGameCfg._roundTime - _game._stat._currentRountTime) / 60;
        int second = (CSGameCfg._roundTime - _game._stat._currentRountTime) % 60;
        string time = string.Format("{0:D2}'{1:D2}''", min, second);

        string text = timeFormat.Replace("_time", time) + "   ";

        text += teamFormat.Replace("_name", _game._teams[team]._teamData.GetName());
        text += " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.LOG.USEDTACTIC") + " ";
        text += tacticFormat.Replace("_name", tacticName);
        text += ".\n";
    
        _loggerText += text;

    }

    public void RecordC4Install(int team,int player, CSMapTileName type)
    {
        if (_inTestMode)
            return;

        string timeFormat = "<color=#00ff00>_time</color>";
        string tFormat = "<color=#ff421a><i>_name</i></color>";
        string c4Format = "<color=#00ff00>_name</color>";

        int min = (CSGameCfg._roundTime - _game._stat._currentRountTime) / 60;
        int second = (CSGameCfg._roundTime - _game._stat._currentRountTime) % 60;
        string time = string.Format("{0:D2}'{1:D2}''", min, second);

        string text = timeFormat.Replace("_time", time) + "   ";

        text += tFormat.Replace("_name", _game._teams[team]._players[player].GetPlayerName());
        text += " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.LOG.INSTALLEDC4") + " ";
        text += c4Format.Replace("_name", type.ToString());
        text += ".\n";

        _loggerText += text;
    }

    public void RecordPickUpWeapon(int team, int player, string weapon)
    {
        if (_inTestMode)
            return;

        string timeFormat = "<color=#c6c6c6>_time</color>";
        string ctFormat = "<color=#22a9ff><i>_name</i></color>";
        string tFormat = "<color=#ff421a><i>_name</i></color>";

        int min = (CSGameCfg._roundTime - _game._stat._currentRountTime) / 60;
        int second = (CSGameCfg._roundTime - _game._stat._currentRountTime) % 60;
        string time = string.Format("{0:D2}'{1:D2}''", min, second);

        string text = timeFormat.Replace("_time", time) + "   ";

        string teamFormat = ctFormat;

        if (_game._teams[team]._side == CSTeamSide.T)
        {
            teamFormat = tFormat;
        }

        text += teamFormat.Replace("_name", _game._teams[team]._players[player].GetPlayerName());
        text += " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.LOG.PICKEDUP") + " ";
        text += "   <sprite=\"fps\" name=\"" + weapon + "\">   ";
        text += ".\n";

        _loggerText += text;
    }

    public void RecordGiveGun(int team, int playerFrom, int playerTo, string weapon)
    {
        if (_inTestMode)
            return;

        string timeFormat = "<color=#c6c6c6>_time</color>";
        string ctFormat = "<color=#22a9ff><i>_name</i></color>";
        string tFormat = "<color=#ff421a><i>_name</i></color>";

        int min = (CSGameCfg._roundTime - _game._stat._currentRountTime) / 60;
        int second = (CSGameCfg._roundTime - _game._stat._currentRountTime) % 60;
        string time = string.Format("{0:D2}'{1:D2}''", min, second);

        string text = timeFormat.Replace("_time", time) + "   ";

        string teamFormat = ctFormat;

        if (_game._teams[team]._side == CSTeamSide.T)
        {
            teamFormat = tFormat;
        }

        text += teamFormat.Replace("_name", _game._teams[team]._players[playerFrom].GetPlayerName());
        text += " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.LOG.GIVEGUNGIVE") + " ";
        text += "   <sprite=\"fps\" name=\"" + weapon + "\">   ";
        text += " " + Language.Instance.GetText("STRINGS.UI.SIM_FPS.LOG.GIVEGUNTO") + " ";
        text += teamFormat.Replace("_name", _game._teams[team]._players[playerTo].GetPlayerName());
        text += ".\n";

        _loggerText += text;
    }
    #endregion

    #region Audio

    public enum CSSoundType
    {
        Shot,
        CTWin,
        TWin,
        BombHasBeenPlanted,
        BombWarning,
        StartDefuse,
        DefuseSuccess,
        StartPlant,
        Reload1,
        Reload2,
        Reload3,
        BigBomb1,
        Flashbang,
        HighExplosiveGrenade,
        SmokeGrenade,
        Dagger
    }

    public AudioSource PlaySound(CSSoundType type, CSPlayer player)
    {
        if (_inTestMode)
            return null;

        if(_roundTickTime == _roundTickTimeDefault)
        {
            switch (type)
            {
                case CSSoundType.Shot:
                    if (player.PrimaryWeapon == EMWeapon.NONE)
                    {
                        AudioNameEnum name1 =(AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), player.SecondaryWeapon.ToString());
                        AudioManager.Instance.PlayAudioEffect(name1, false, 0,0.1F);
                    }
                    else
                    {
                        AudioNameEnum name2 = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), player.PrimaryWeapon.ToString());
                        AudioManager.Instance.PlayAudioEffect(name2, false, 0, 0.1F);
                    }
                    break;
                case CSSoundType.CTWin:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.CTWin, false, 0);
                case CSSoundType.TWin:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.TWin, false, 0);
                case CSSoundType.BombHasBeenPlanted:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.BombHasBeenPlanted, false, 0);
                case CSSoundType.BombWarning:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.BombWarning, false, 0);
                case CSSoundType.StartDefuse:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.StartDefuse, false, 0);
                case CSSoundType.DefuseSuccess:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.DefuseSuccess, false, 0);
                case CSSoundType.StartPlant:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.StartPlant, false, 0);
                case CSSoundType.Reload1:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.reload1, false, 0);
                case CSSoundType.Reload2:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.reload2, false, 0);
                case CSSoundType.Reload3:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.reload3, false, 0);
                case CSSoundType.BigBomb1:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.c4_explode, false, 0, 0.6F);

                case CSSoundType.Flashbang:
                    AudioNameEnum name = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), CSSoundType.Flashbang.ToString());
                    return AudioManager.Instance.PlayAudioEffect(name, false, 0,0.2F);
                case CSSoundType.HighExplosiveGrenade:
                    name = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), CSSoundType.HighExplosiveGrenade.ToString());
                    return AudioManager.Instance.PlayAudioEffect(name, false, 0, 0.2F);
                case CSSoundType.SmokeGrenade:
                    name = (AudioNameEnum)Enum.Parse(typeof(AudioNameEnum), CSSoundType.SmokeGrenade.ToString());
                    return AudioManager.Instance.PlayAudioEffect(name, false, 0,0.1F);
                case CSSoundType.Dagger:
                    return AudioManager.Instance.PlayAudioEffect(AudioNameEnum.knife_hit1, false, 0, 0.2F);
            }
        }

        return null;
    }

    public void StopAllSound()
    {
        AudioManager.Instance.StopAllAudioResource();
    }

    #endregion


    #region Map

   

    public Vector3 GetMapPosition(Vector2 pos)
    {
        return _mapRender.GetMapPosition(pos);
    }

    public void ShowC4InstallBar(Vector3 pos, float value)
    {
        _mapRender.ShowC4InstallBar(pos, value);
    }

    public void ShowC4DefuseBar(Vector3 pos, float value)
    {
        _mapRender.ShowC4DefuseBar(pos, value);
    }

    public void HideC4InstallBar()
    {
        _mapRender.HideC4InstallBar();
    }

    public void HideC4DefuseBar()
    {
        _mapRender.HideC4DefuseBar();
    }

    #endregion

    public void Log(CSLogType type, string content)
    {
#if UNITY_EDITOR
        if(CSLogManager.Instance)
        {
            CSLogManager.Instance.Log(type, content);
        }
#endif
    }
}
