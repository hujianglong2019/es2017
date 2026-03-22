using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using XL.Game.Language;

public enum CSRoundEcoType
{
    pistol,         //手枪局
    eco,            //经济局
    halfForceBuy,   //半强起
    forceBuy,       //钢枪局
    fullBuy,        //长枪局
    auto,           //自动选择
    custom,         //自定义
}

public enum CSTeamSide
{
    CT=0,
    T=1,
    ALL
}

public class CSTeamGameStatistics
{
    public int _winRound;//总共赢的比赛
    public int _loseRound;//总共输的比赛

    public int _loseRoundTimes;//连续输的次数
    public int _winRoundTimes;//连续赢的次数
}

public class CSTeamRoundStatistics
{
    public int _kills;//击杀数
}

public partial class CSTeam {
     
    public int[] _fullBuyAverageMoney = { 4500, 4000 };  //长枪局全买经济
    public int[] _forceBuyAverageMoney = { 3250, 3000 }; //长枪局临界经济
    public int[] _minBuyAverageMoney = { 2250, 2000 };   //长枪局最低经济
    public int[] _pistolAverageMoney = { 1200, 1050 };

    public int _index;
 
    public EMTeam _teamData;
 
    public CSTeam _teamD
    {
        get
        {
          return _game._teams[1 - _index];
        }
    }

 
    public CSPlayer[] _players;

    public List<CSPlayer> _playersSortByMarksmanship; //按枪法排序的队友列表



    [HideInInspector]
    public int _roundTicks = 0;

    public CSTeamSide _side;//0 ct 1t
    public CSTeamSide _sideD
    {
        get { return (CSTeamSide)((1 - (int)this._side) * (1 - (int)this._side)); }
    }

    

    public int AverageMoney
    {
        get
        {
            int t = 0;
            for (int i = 0; i < this._players.Length; i++)
            {
                t += this._players[i].GetTotalMoney();
            }
            return t / this._players.Length;
        }
    }

    //队伍局势 击杀差值 正数代表优势 负数代表劣势
    public int Situation
    {
        get
        {
            return this._roundStatistics._kills - _teamD._roundStatistics._kills;
        }
    }

    public CSGame _game;
    public CSPlayer _c4Player;



    public CSRoundEcoType _roundEcoType;
    public CSRoundEcoType _playerEcoTypeSetting;
    public CSTeamTactic _currentTactic;

    //public List<FpsTacticsData> _tTacticsData, _ctTacticsData;

    //private List<CSTeamTactic> _tTactics, _ctTactics;
    //public List<CSTeamTactic> _tempTactics;


    public List<FpsTacticDataPower> _fpsMapTacticDataPower;
    public FpsTacticDataPower _tacticSelected;
    public FpsTacticDataPower _tacticSelectedRently;
    private float _currentPowerCost;

    public List<FpsTacticDataPower> GetAllFpsMapTacticDataPower(int mapId, CSTeamSide side)
    {
        if (side == CSTeamSide.CT)
        {
            return _fpsMapTacticDataPower.Where(x => x.mapID == mapId && x.tacticID >= 10000).ToList();
        }

        if (side == CSTeamSide.T)
        {
            return _fpsMapTacticDataPower.Where(x => x.mapID == mapId && x.tacticID < 10000).ToList();
        }

        return _fpsMapTacticDataPower.Where(x => x.mapID == mapId).ToList();
    }


    public bool IsClutch { private set; get; }//残局


    [NonSerialized]
    public bool _forceBack = false; //全局回防
    [NonSerialized]
    public CSMapTile _forceBackTarget = null; //全局回防目标


    public CSTeamGameStatistics _gameStatistics;
    public CSTeamRoundStatistics _roundStatistics;
    private float _allWeaponCost;

    public void GameInit(CSGame game, int index, CSTeamSide side, EMTeam team,EMTeamMember[] members,CSMap map)
    {
        _playerEcoTypeSetting = CSRoundEcoType.auto;

        _index = index;
        _teamData = team;// GameManager.Instance._game.GetTeam(_teamId);
        _game = game;
        _gameStatistics = new CSTeamGameStatistics();
        _side = side;

        TacticInit(map);

        _tacticUsedTimes = new Dictionary<int,int>();

        _players = new CSPlayer[5];
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i] = new CSPlayer();
            _players[i].GameInit(i,this, members[i]);
        }

        _playersSortByMarksmanship = new List<CSPlayer>();
        CSPlayer support = null;
        for (int i = 0; i < _players.Length; i++)
        {
            if(_players[i].IngamePosition == EMGamePositionFPS.Support)
            {
                support = _players[i];
            }
            else
            {
                _playersSortByMarksmanship.Add(_players[i]);
            }
        }

        _playersSortByMarksmanship.Sort((y, x) => (x._playerAbilityData.marksmanship.CompareTo(y._playerAbilityData.marksmanship)));
        _playersSortByMarksmanship.Add(support);


        _fpsMapTacticDataPower = new List<FpsTacticDataPower>();
        foreach(var item in _teamData._data.FpsMapTacticDataPower)
        {
            if(item.mapID == map._id)
            {
                FpsTacticDataPower power = new FpsTacticDataPower();
                power.mapID = map._id;
                power.tacticID = item.tacticID;
                power.power = item.power;
                power.currentPower = item.power;
                _fpsMapTacticDataPower.Add(power);
            }
        }

    }

    public void GameInitOverTime()
    {
        _gameStatistics = new CSTeamGameStatistics();

        _playerEcoTypeSetting = CSRoundEcoType.auto;
 
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].GameInitOverTime();
        }
    }

    public void RoundInitTactic(CSTeamTactic t_tactic, CSTeamTactic ct_tactic)
    {
        _currentTactic = t_tactic;
        if (_side == CSTeamSide.CT)
            _currentTactic = ct_tactic;
    }

    public void RoundInit()
    {
        if(_playerEcoTypeSetting != CSRoundEcoType.auto)
            _roundEcoType = _playerEcoTypeSetting;


        ChooseTactic();

        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].RoundInit(_currentTactic);
        }

        if (_roundEcoType == CSRoundEcoType.custom)
        {
            ApplyCustomECO();
        }
        else
        {
            GiveGun();//添加派枪列表
        }

        //添加正常买枪列表
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].BuyAllWeapon();
        }

        _roundStatistics = new CSTeamRoundStatistics();
        _c4Player = null;
        _roundTicks = 0;
        IsClutch = false;
        _forceBack = false;
        _forceBackTarget = null;

        if(CSGameManager.Exists)
        {
            CSGameManager.Instance.HideC4InstallBar();
            CSGameManager.Instance.HideC4DefuseBar();
        }

        //枪械经济和
        _allWeaponCost = 0;
        for (int i = 0; i < _players.Length; i++)
        {
            _allWeaponCost += _players[i].AllWeaponCost();
        }
    }

    public void RoundEnd()
    {
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].RoundEnd();
        }

        ChooseRoundEcoType();

        _currentPowerCost = _tacticSelected.currentPower * 0.2f;
        _tacticSelected.currentPower -= _currentPowerCost;
        _tacticSelected = null;//重置战术选择
        _playerEcoTypeSetting = CSRoundEcoType.auto; //重置经济局选择
    }

    public void WinRound()
    {
        this._gameStatistics._winRound++;
        this._gameStatistics._loseRoundTimes = 0;
        this._gameStatistics._winRoundTimes++;

        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].WinRound();
        }

        if (CSGameManager.Exists)
        {
            if (_side == CSTeamSide.CT)
            {
                CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.CTWin, null);
            }
            else
            {
                CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.TWin, null);
            }
        }

        
    }

    public void LoseRound()
    {
        this._gameStatistics._loseRound++;

        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].LoseRound();
        }

        this._gameStatistics._winRoundTimes = 0;
        this._gameStatistics._loseRoundTimes ++ ;
    }

    public void Tick(int tickCount)
    {
        _roundTicks = tickCount;


        //确定谁去安放c4
        if (this._side == CSTeamSide.T && (this._c4Player == null || this._c4Player._playerRoundStat.CurrentHp <= 0) && !_game._stat._c4Installed)
        {
            for (int i = 0; i < _players.Length; i++)
            {
                if (_players[i]._playerRoundStat.CurrentHp <= 0)
                {
                    _players[i].HaveC4(false, null);
                    continue;
                }

                this._c4Player = _players[i];

                //确定去哪安放c4
                if (this._side == CSTeamSide.T)
                {

                    float minDis = float.MaxValue;
                    CSMapTile site = null;

                    List<CSMapTile> c4Site = _game._map.GetMapTile(CSMapTileName.ASide);
                    c4Site.AddRange(_game._map.GetMapTile(CSMapTileName.BSide));

                    foreach (var A in c4Site)
                    {
                        float dis = Vector2.Distance(this._c4Player._position, A.MapPosition);

                        if (dis < minDis)
                        {
                            site = A;
                            minDis = dis;
                        }
                    }

                    this._c4Player.HaveC4(true, site);
                }
            }
        }

  
      
    }


    /// <summary>
    /// 战队选手的综合实力值
    /// </summary>
    /// <returns></returns>
    public float GetAllPlayerAblility()
    {
        float overall = 0;
        foreach (var p in _players)
        {
            overall += p._teamMember.Overall;
        }
        overall /= _players.Length;
        overall /= 100;
        return overall;
    }

    /// <summary>
    /// 得到当前局的经济总和
    /// </summary>
    /// <returns></returns>
    public float GetCurrentRoundEco()
    {
        return _allWeaponCost/5/16000;
    }

    /// <summary>
    /// 得到当前局的经济总和
    /// </summary>
    /// <returns></returns>
    public float GetNextRoundEco()
    {
        if (CSGameManager.Instance._game._stat._currentRound == CSGameManager.Instance._game._stat._totalRoundCount / 2)
        {
            return 800F / 16000F;
        }

        float overall = 0;
        foreach (var p in _players)
        {
            overall += p.AllWeaponCost();
            overall += p._playerGameStat.money;
        }
        return overall / 5 / 16000;
    }

    /// <summary>
    /// 得到当前战术的威力
    /// </summary>
    /// <returns></returns>
    public float GetCurrentTacticEffect()
    {
        return _tacticSelectedRently.currentPower + _currentPowerCost;
    }

    /// <summary>
    /// 得到当前局的综合评分
    /// </summary>
    /// <returns></returns>
    public float GetCurrentRoundOverall()
    {
        return (GetAllPlayerAblility() + GetCurrentRoundEco() + GetCurrentTacticEffect())/3f;
    }

    /// <summary>
    /// 获胜方的单局MVP,根据不同的情况需要描述不同的MVP获得原因。
    /// </summary>
    /// <returns></returns>
    public CSPlayer GetRoundMvp()
    {
        int maxkills = 0;
        CSPlayer mvp = null;
        foreach(var p in _players)
        {
            if(p._playerRoundStat._defuseC4)
            {
                mvp = p;
                break;
            }
            else if (p._playerRoundStat._installC4)
            {
                mvp = p;
                break;
            }
            else if (p._playerRoundStat._kills > maxkills)
            {
                maxkills = p._playerRoundStat._kills;
                mvp = p;
            }
        }

        if (mvp == null)
            Debug.Log("");

        return mvp;
    }

    /// <summary>
    /// 获胜方的单局MVP 描述
    /// </summary>
    /// <returns></returns>
    public string GetRoundMvpDesc(CSPlayer player)
    {
        string txt = "";
        if (player._playerRoundStat._defuseC4)
        {
            txt = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.MVP_DEFUSEC4");
            txt = string.Format(txt, player._teamMember._data.fullname);
        }
        else  if (player._playerRoundStat._installC4)
        {
            txt = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.MVP_INSTALLC4");
            txt = string.Format(txt, player._teamMember._data.fullname);
        }
        else
        {
            txt = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.MVP_KILLS");
            txt = string.Format(txt, player._teamMember._data.fullname,player._playerRoundStat._kills.ToString());
        }

       
        return txt;
    }

    /// <summary>
    /// 单局描述
    /// </summary>
    /// <returns></returns>
    public string GetRoundDesc()
    {
        return "";
    }

    /// <summary>
    /// 经济局势
    ///   //TODO 考虑战术设置对经济局确定的影响 决定经济局势
    /// </summary>
    void ChooseRoundEcoType()
    {
        if (_playerEcoTypeSetting == CSRoundEcoType.auto)
        {
            int forceBuySetting = _teamData._data.fpsLineupData.teamInstruction[1]; //强起设置 0从不 1偶尔 2有时 3经常 4总是
            bool forceECO = forceBuySetting == 0;
            bool forceBuy = forceBuySetting == 4;

            int moneyAverage = AverageMoney;

            _roundEcoType = CSRoundEcoType.eco;

            //手枪局
            if (_game._stat._currentRound == 0 || _game._stat._currentRound == _game._stat._totalRoundCount / 2)
            {
                _roundEcoType = CSRoundEcoType.pistol;
            }
            //长枪局
            else if (moneyAverage >= _fullBuyAverageMoney[(int)_side])
            {
                _roundEcoType = CSRoundEcoType.fullBuy;
            }
            //非长枪局
            else
            {
                //作为手枪局的下一局非长枪局中，手枪局获胜方会有大概率强起钢枪，有小概率半强起全队出手枪+半甲，不会ECO
                if (this._gameStatistics._loseRoundTimes == 0 && (_game._stat._currentRound == 1 || _game._stat._currentRound == _game._stat._totalRoundCount / 2 + 1))
                {
                    if (Utility.RandomValid(_game._random,0f, 1f, 0.9f + (forceBuySetting - 2) * 0.45f)) //大概率强起钢枪 90%
                    {
                        _roundEcoType = CSRoundEcoType.forceBuy;
                    }
                    else //小概率半强起 10%
                    {
                        _roundEcoType = CSRoundEcoType.halfForceBuy;
                    }
                }
                else
                {
                    //先判断大比分局势，如果对方处于赛点或劣势过大（-10及以上），必定强起进入钢枪局
                    if (_teamD._gameStatistics._winRound == _game._stat._totalRoundCount/2 || _teamD._gameStatistics._winRound - this._gameStatistics._winRound >= _game._stat._totalRoundCount / 3)
                    {
                        _roundEcoType = CSRoundEcoType.forceBuy;
                    }
                    else
                    {
                        if (forceECO)
                            _roundEcoType = CSRoundEcoType.eco;
                        else if (forceBuy)
                            _roundEcoType = CSRoundEcoType.forceBuy;
                        else
                        {
                            //判断下局增加保底经济后是否可达长枪局全买经济
                            int baseAddMoney = 0;
                            if (this._gameStatistics._loseRoundTimes < CSGameCfg._loseMoney.Length)
                            {
                                baseAddMoney = CSGameCfg._loseMoney[this._gameStatistics._loseRoundTimes];
                            }
                            else
                            {
                                baseAddMoney = CSGameCfg._loseMoney[CSGameCfg._loseMoney.Length - 1];
                            }
                            //是的话选择攒钱进入ECO局
                            if (moneyAverage + baseAddMoney >= _fullBuyAverageMoney[(int)_side])
                            {
                                {
                                    _roundEcoType = CSRoundEcoType.eco;
                                }
                            }
                            //否的话大概率ECO局，小概率半强起,小概率强起进入钢枪局
                            else
                            {
                                float random = Utility.Random(_game._random,0f, 1f);
                                float[] chanceEco = new float[] {0.2f, 0.1f, 0f, -0.4f, -0.8f , -1};
                                float[] chanceForceBuy = new float[] { 0.1f, 0.05f, 0f, -0.1f, -0.5f , -1};
                                if (random < 0.8f + chanceEco[forceBuySetting]) //大概率ECO 80%
                                {
                                    _roundEcoType = CSRoundEcoType.eco;
                                }
                                else if (random < 0.9f + chanceForceBuy[forceBuySetting])//小概率半强起 10%
                                {
                                    _roundEcoType = CSRoundEcoType.halfForceBuy;
                                }
                                else  //小概率钢枪 10%
                                {
                                    _roundEcoType = CSRoundEcoType.forceBuy;
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    #region tactic

    void TacticInit(CSMap map)
    {
        EMTeam team = _index == 0 ? CSGameManager.Instance._teamData1 : CSGameManager.Instance._teamData2;
    }

    public Dictionary<int, int> _tacticUsedTimes;

    /// <summary>
    /// 自动选择战术
    /// </summary>
    void ChooseTactic()
    {
        if (null != _tacticSelected) //玩家自定义本局战术
        {
            _currentTactic = _game._map.GetTactic(_tacticSelected.tacticID);
        }
        else
        {
            List<FpsTacticDataPower> tactics = OrderTactic(this._side);
            _tacticSelected = tactics[0];
            _currentTactic = _game._map.GetTactic(_tacticSelected.tacticID);
        }

        _tacticSelectedRently = _tacticSelected;

        for (int i = 0; i < _players.Length; i++)
        {
            _players[i]._tacticDone = CSPlayerTacticState.UnderWay;
        }

        CSGameManager.Instance.RecordTactic(_index, _currentTactic._name);
    }


    public List<FpsTacticDataPower> OrderTactic(CSTeamSide side)
    {
        List<FpsTacticDataPower> tactics = GetAllFpsMapTacticDataPower(_game._map._id, side);
        tactics.Sort((x,y)=>y.UpdateValue().CompareTo(x.UpdateValue()));
        return tactics;
    }

    private List<int> GenerateTacticWeightPool(List<CSTeamTactic> tactics, out int totalWeight)
    {
        List<int> weightPool = new List<int>();

        totalWeight = 0;

        for (int i = 0; i < tactics.Count; i++)
        {
            int weight = 5 - Mathf.Abs(tactics[i]._tempo - _teamData._data.fpsLineupData.teamInstruction[0]); //TODO fixme 临时权重算法 zjq
            weight *= weight;                                                               //TODO fixme 临时权重算法 zjq
            totalWeight += weight;
            weightPool.Add(totalWeight);
        }

        return weightPool;
    }

    private int GetRandomTactic(List<int> tacticWeightPool, int weight)
    {
        int index = 0;
        for (int i = tacticWeightPool.Count - 1; i >= 0; i--)
        {
            if (weight <= tacticWeightPool[i])
            {
                index = i;
            }
            else
            {
                break;
            }
        }
        return index;
    }
    #endregion

    #region Custom ECO
    void ApplyCustomECO()
    {
        List<List<CSUITacticSetting.BuyWeapon>> ownList = UIFpsRoundTacticSetting.Instance._ownWeaponList;
        List<List<CSUITacticSetting.BuyWeapon>> buyList = UIFpsRoundTacticSetting.Instance._buyWeaponList;

        for (int i = 0; i < 5; i++)
        {
            _players[i].ClearAllButArmor();
        }
        for (int i = 0; i < 5; i++)
        {
            //先整理原有的
            for (int j = 0; j < ownList[i].Count; j++)
            {
                int target = ownList[i][j].target;
                if (target >= 0)            //处理分配
                {
                    _players[i].CustomGive(_players[target], ownList[i][j].weapon);
                }
                //else if(target < 0)                       //不处理丢弃了
                //{
                //    _players[i].CustomDrop(ownList[i][j].weapon);
                //}
            }
        }
        for (int i = 0; i < 5; i++)
        {
            _players[i].RefreshItemShow();
        }

        for (int i = 0; i < 5; i ++)
        {
            //再整理买入的
            for (int j = 0; j < buyList[i].Count; j++)
            {
                int money = CSWeapon.GetWeaponData(buyList[i][j].weapon).Price;

                if(buyList[i][j].weapon == EMWeapon.KevlarVestHelmet)
                {
                    if(_players[i].HaveKevlarVest() && _players[i]._playerGameStat.armor == 100)
                    {
                        money = CSWeapon.GetWeaponData(EMWeapon.KevlarVestHelmet).Price - CSWeapon.GetWeaponData(EMWeapon.KevlarVest).Price;
                    }
                }

                _players[i]._playerGameStat.spendMoney += money;
                _players[i]._playerGameStat.money -= money;//先扣钱
                int target = buyList[i][j].target;
                if (target >= 0)            //处理分配
                {
                    _players[target].CustomGet(buyList[i][j].weapon, _players[i]);
                }
                else if (target < 0)        //处理丢弃
                {
                    //不处理
                }
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (_players[i].SecondaryWeapon == EMWeapon.NONE)
                _players[i].ResetDefaultPistol();
        }
    }
    #endregion

    #region Give Gun
    void GiveGun()
    {
        if (_roundEcoType == CSRoundEcoType.pistol) //手枪局特殊派枪 只有Support会向大哥派
        {
            if (_side == CSTeamSide.CT)
            {
                //概率派枪
                float random = Utility.Random(_game._random,0f, 1f);
                if(random < 0.6f)
                {
                    _playersSortByMarksmanship[4].BuyAndGiveGun(_playersSortByMarksmanship[0], EMWeapon.P250);
                }
            }
            else
            {
                //大概率派枪
                float random = Utility.Random(_game._random,0f, 1f);
                if (random < 0.75f)
                {
                    if(_playersSortByMarksmanship[0]._goodAtPistol != EMWeapon.NONE)
                        _playersSortByMarksmanship[4].BuyAndGiveGun(_playersSortByMarksmanship[0], _playersSortByMarksmanship[0]._goodAtPistol);
                    else
                    {
                        random = Utility.Random(_game._random,0f, 1f);
                        if(random < 0.33f)
                            _playersSortByMarksmanship[4].BuyAndGiveGun(_playersSortByMarksmanship[0], EMWeapon.P250);
                        else if(random < 0.66f)
                            _playersSortByMarksmanship[4].BuyAndGiveGun(_playersSortByMarksmanship[0], EMWeapon.Tec9);
                        else
                            _playersSortByMarksmanship[4].BuyAndGiveGun(_playersSortByMarksmanship[0], EMWeapon.DesertEagle);
                    }
                }
            }
        }
        else if (_roundEcoType != CSRoundEcoType.eco) //经济局不出现派枪
        {
            for (int i = 0; i < _players.Length; i++) //非AWPer捡到狙后 会派给AWPer
            {
                if (_players[i].PrimaryWeapon == EMWeapon.AWP && _players[i].IngamePosition != EMGamePositionFPS.Sniper)
                {
                    for (int j = 0; j < _players.Length; j++)
                    {
                        if(i != j && _players[j].IngamePosition == EMGamePositionFPS.Sniper && _players[j].PrimaryWeapon != EMWeapon.AWP)
                        {
                            _players[i].GivePrimaryGun(_players[j]);
                            break;
                        }
                    }
                    break;
                }
            }

            if(_roundEcoType == CSRoundEcoType.halfForceBuy) //半强起派手枪
            {
                for (int i = 0; i < _playersSortByMarksmanship.Count; i++)
                {
                    //有需求才请求派枪
                    if(_playersSortByMarksmanship[i].SecondaryWeapon == EMWeapon.NONE)
                    {
                        //先检查自己买不买得起
                        EMWeapon weaponSelf = _playersSortByMarksmanship[i].CheckForPistol();
                        if (weaponSelf != EMWeapon.NONE) //买得起
                        {
                            _playersSortByMarksmanship[i].BuyWeapon(weaponSelf); //自给自足
                        }
                        else //买不起 向各位队友求派
                        {
                            for (int j = _playersSortByMarksmanship.Count - 1; j >= 0; j--)
                            {
                                if(j != i)
                                {
                                    EMWeapon weaponOther = _playersSortByMarksmanship[j].CheckForPistol();
                                    if(weaponOther != EMWeapon.NONE)
                                    {
                                        _playersSortByMarksmanship[j].BuyAndGiveGun(_playersSortByMarksmanship[i], weaponOther); //队友给派
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else //否则则尝试派长枪
            {
                for (int i = 0; i < _playersSortByMarksmanship.Count; i++)
                {
                    //有需求才请求派枪
                    if (_playersSortByMarksmanship[i].PrimaryWeapon == EMWeapon.NONE)
                    {
                        //先检查自己买不买得起
                        EMWeapon weaponSelf = _playersSortByMarksmanship[i].CheckForRefile();
                        if (weaponSelf != EMWeapon.NONE) //买得起
                        {
                            _playersSortByMarksmanship[i].BuyWeapon(weaponSelf); //自给自足
                        }
                        else //买不起 向各位队友求派
                        {
                            for (int j = _playersSortByMarksmanship.Count - 1; j >= 0; j--)
                            {
                                if (j != i)
                                {
                                    EMWeapon weaponOther = _playersSortByMarksmanship[j].CheckForRefile();
                                    if (weaponOther != EMWeapon.NONE)
                                    {
                                        _playersSortByMarksmanship[j].BuyAndGiveGun(_playersSortByMarksmanship[i], weaponOther); //队友给派
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    #endregion


    /// <summary>
    /// 进入残局阶段 
    /// </summary>
    public void EnterClutch()
    {
        IsClutch = true;

        //1.敌方战力
        float enemyTotal = 0;
        int enemyNumber = 0;
        for (int i=0;i<_teamD._players.Length;i++)
        {
            CSPlayer p = _teamD._players[i];
            if (p._playerRoundStat.CurrentHp > 0)
            {
                if (p.PrimaryWeapon != EMWeapon.NONE)
                {
                    enemyTotal += CSWeapon.GetWeaponCost(p.PrimaryWeapon, _teamD._side)* p._playerRoundStat.CurrentHp;
                }

                enemyNumber++;
            }
        }

        //2.我方战力
        float myTotal = 0;
        int myNumber = 0;
        for (int i = 0; i < this._players.Length; i++)
        {
            CSPlayer p = this._players[i];
            if (p._playerRoundStat.CurrentHp > 0)
            {
                if (p.PrimaryWeapon != EMWeapon.NONE)
                {
                    myTotal += CSWeapon.GetWeaponCost(p.PrimaryWeapon, _teamD._side)* p._playerRoundStat.CurrentHp;
                }

                myNumber++;
            }
        }

        bool attack = false;

        //保枪的价值
        if (this._side == CSTeamSide.CT )
        {
            float totalEco = 0;
            for (int i=0;i<_players.Length;i++)
            {
                CSPlayer p = _players[i];
                if(p._playerRoundStat.CurrentHp > 0)
                {
                    if (p.PrimaryWeapon != EMWeapon.NONE)
                    {
                        totalEco += CSWeapon.GetWeaponCost(p.PrimaryWeapon, _side);
                    }
                }
            }

            //换边局
            if (_game._stat._currentRound == _game._stat._totalRoundCount / 2)
            {
                attack = true;
            }

            //敌方赛点
            if (_teamD._gameStatistics._winRound == _game._stat._totalRoundCount / 2)
            {
                attack = true;
            }

            //人数少于3人才考虑保枪
            if(myNumber>2)
            {
                attack = true;
            }

            //人数差不大 且 枪械实力差不大
            if (Situation >= -1 && myTotal / enemyTotal > 0.5f)
            {
                attack = true;
            }

            //枪械实力有优势
            if (myTotal / enemyTotal > 1f)
            {
                attack = true;
            }

            //经济少没必要保枪
            if (totalEco < 3000)
            {
                attack = true;
            }

#if UNITY_EDITOR
            if (!attack)
            {
                Debug.Log("保枪");
            }
#endif
        }

        //向每个队员下达方针指令
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].EnterClutch(attack);
        }
    }

    //刺激对方player
    public void StimulatePlayer(CSPlayerStimulation type, CSPlayer target, float distance, float chance, float decay)
    {
        if (_roundTicks == 0) //忽略初始化回合
        {
            return;
        }

        bool _global = (int)type > 10000;

        float _dis = float.MaxValue;
        int _index = -1;
        for (int i = 0; i < _teamD._players.Length; i++)
        {
            if (_teamD._players[i]._playerRoundStat.CurrentHp <= 0)
                continue;

            float realDis = Vector2.Distance(_teamD._players[i]._position, target._position);
            if (realDis <= distance)
            {
                if (_global) //TODO 全局刺激会根据情况做出全部回防/部分回防/不回防的反馈,这里只做了全部回防。
                {
                    _teamD._players[i].StimulatePlayer(type, target._position, chance - realDis * decay);
                }
                else
                {
                    if (realDis < _dis) //局部刺激只对最近的一个对象发出
                    {
                        _dis = realDis;
                        _index = i;
                    }
                }
            }
        }

        if (_index >= 0)
        {
            _teamD._players[_index].StimulatePlayer(type, target._position, chance - _dis * decay);
        }
    }
}
