using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;


public partial class CSPlayer  {

    public CSGame _game;
    public int _index;
    public EMGamePositionFPS _ingamePosition;
    public EMGamePositionFPS IngamePosition { get { return _ingamePosition; } }
    public CSTeam _team;
    public EMTeamMember _teamMember;
    public CSPlayerAbilityData _playerAbilityData;
 
     
    public CSPlayerGameStat _playerGameStat;//本场状态
    public CSPlayerRoundStat _playerRoundStat;//本局状态
    public CSPlayerStatistics _playerStatistics;//数据统计


    public Vector2 _position;//当前位置
    public Vector2 _nextPosition;//下一个位置
    public Vector2 _aimPosotion;//瞄准目标
    public Vector2 _direction;//朝向

    public CSPlayerMoveAndRender _playerRender;
    public CSPlayerRender CurPlayerRender
    {
        get
        {
           if(null != _playerRender)
            return _playerRender.CurPlayerRender;
            return null;
        }
    }

    /// <summary>
    /// 选手AI行为树
    /// </summary>
    public BehaviorTree _bhTree_CT;
    public BehaviorTree _bhTree_T;
    public BehaviorTree _currentBHTree;
    public BehaviorTree _combatBHTree;

    /// <summary>
    /// 游戏初始化
    /// </summary>
    /// <param name="team"></param>
    /// <param name="member"></param>
    public void GameInit(int index,CSTeam team, EMTeamMember member)
    {
        _index = index;
        _ingamePosition = (EMGamePositionFPS)_index;
        _roundTickCount = 0;
        _team = team;
        _game = _team._game;
        _teamMember = member;
        _playerAbilityData = new CSPlayerAbilityData(_teamMember,_ingamePosition);
        _playerGameStat = new CSPlayerGameStat();
        _playerStatistics = new CSPlayerStatistics();
        GameInitWeapon();

        GameObject obj = new GameObject(_team._index.ToString() + IngamePosition.ToString() + "Behavior_PlayerAI");

        GameObject CT = new GameObject("CT");
        CT.transform.SetParent(obj.transform);
        _bhTree_CT = CT.AddComponent<BehaviorTree>();

        GameObject T = new GameObject("T");
        T.transform.SetParent(obj.transform);
        _bhTree_T = T.AddComponent<BehaviorTree>();

        GameObject C = new GameObject("Combat");
        C.transform.SetParent(obj.transform);
        _combatBHTree = C.AddComponent<BehaviorTree>();
 
        _bhTree_CT.ExternalBehavior = Resources.Load<ExternalBehavior>("BehaviorTree/Behavior_PlayerAI_FPS_CT");
        _bhTree_T.ExternalBehavior = Resources.Load<ExternalBehavior>("BehaviorTree/Behavior_PlayerAI_FPS_T");
        _combatBHTree.ExternalBehavior = Resources.Load<ExternalBehavior>("BehaviorTree/Behavior_PlayerAI_FPS_Combat");

        BehaviorManager.instance.DisableBehavior(_bhTree_CT);
        BehaviorManager.instance.DisableBehavior(_bhTree_T);
        BehaviorManager.instance.DisableBehavior(_combatBHTree);
    }
 
    /// <summary>
    /// 加时赛初始化
    /// </summary>
    public void GameInitOverTime()
    {
        ResetECO(); //重置武器和经济
        GameInitWeapon();
    }

    /// <summary>
    /// 一局 初始化
    /// </summary>
    /// <param name="tactic"></param>
    public void RoundInit(CSTeamTactic tactic)
    {
        _tactic = tactic;
        _playerRoundStat = new CSPlayerRoundStat();
        _roundTickCount = 0;

        _playerMentaility = _team._teamData._data.fpsLineupData.PositionSetitng[IngamePosition].posSetting[0];
        _playerFireStyle = _team._teamData._data.fpsLineupData.PositionSetitng[IngamePosition].posSetting[1];
        _playerPushStyle = _team._teamData._data.fpsLineupData.PositionSetitng[IngamePosition].posSetting[2];

        RoundInitEvent();
        RoundInitWeapon();
        RoundInitCombatThorw();
        RoundInitBuffer();
        RoundInitStyle();
        RoundInitCombat();
        RoundInitStimulate();
        RoundInitClutch();
 
        if (null != this._playerRender)
            this._playerRender.RoundInit();

        RoundInitPlayerBHTree();
    }

    /// <summary>
    /// 一局 行为树初始化
    /// </summary>
    void RoundInitPlayerBHTree()
    {
        _combatBHTree.transform.parent.gameObject.SetActive(true);

        BehaviorManager.instance.DisableBehavior(_bhTree_CT);
        BehaviorManager.instance.DisableBehavior(_bhTree_T);
        _bhTree_CT.gameObject.SetActive(false);
        _bhTree_T.gameObject.SetActive(false);

        _currentBHTree = _bhTree_T;
        if (_team._side == CSTeamSide.CT)
            _currentBHTree = _bhTree_CT;

        _currentBHTree.StartWhenEnabled = false;
        SharedInt team = (SharedInt)_currentBHTree.GetVariable("_teamIndex");
        team.Value = (int)_team._index;
        SharedInt teamMemberPosition = (SharedInt)_currentBHTree.GetVariable("_ingamePosition");
        teamMemberPosition.Value = (int)IngamePosition;

        _currentBHTree.gameObject.SetActive(true);
        BehaviorManager.instance.DisableBehavior(_currentBHTree);
        BehaviorManager.instance.EnableBehavior(_currentBHTree);


        _combatBHTree.StartWhenEnabled = false;
        SharedInt _combatBHTree_team = (SharedInt)_combatBHTree.GetVariable("_teamIndex");
        _combatBHTree_team.Value = (int)_team._side;
        SharedInt _combatBHTree_teamMemberPosition = (SharedInt)_combatBHTree.GetVariable("_ingamePosition");
        _combatBHTree_teamMemberPosition.Value = (int)IngamePosition;

        _combatBHTree.gameObject.SetActive(true);
        BehaviorManager.instance.DisableBehavior(_combatBHTree);
        BehaviorManager.instance.EnableBehavior(_combatBHTree);
    }

    /// <summary>
    /// 本局结束
    /// </summary>
    public void RoundEnd()
    {
        _tacticDone = CSPlayerTacticState.NotBegin;

        //刷新统计数据
        switch(_playerRoundStat._kills)
        {
            case 1:
                _playerStatistics._killOne++;
                break;
            case 2:
                _playerStatistics._killTwo++;
                break;
            case 3:
                _playerStatistics._killThree++;
                break;
            case 4:
                _playerStatistics._killFour++;
                break;
            case 5:
                _playerStatistics._killFive++;
                break;
        }
    }


    /// <summary>
    /// 主逻辑 运行
    /// </summary>
    /// <param name="tickCount"></param>
    public void Tick(int tickCount)
    {
        _roundTickCount = tickCount;

        if (_playerRoundStat.CurrentHp <= 0)
            return;

        TickPlayerStyle();
     
        BehaviorManager.instance.Tick(_currentBHTree);

        TickCombatThorw();
        TickStimulate();
    }

    /// <summary>
    /// 选手移动的显示
    /// </summary>
    public void TickRenderMove()
    {
        if(_playerRender!=null)
            _playerRender.TickMove();
    }

    /// <summary>
    /// 交火逻辑 运行
    /// </summary>
    /// <param name="tickCount"></param>

    public float _stimulateDis = 20; //刺激范围
    public float _stimulateChance = 1; //刺激概率
    public float _stimulateDecay = 0.05f; //刺激衰减

    public void TickCombat(int tickCount)
    {
        if (_playerRoundStat.CurrentHp <= 0)
            return;

        //seek enemy
        if (!this.IsCombat())
        {
            CSTeam td = null;
            for (int i = 0; i < this._game._teams.Length; i++)
            {
                if (this._game._teams[i]._side == this._team._sideD)
                {
                    td = this._game._teams[i];
                }
            }

            float minDis = float.MaxValue;

            CSPlayer targetPlayer = null;
            for (int i = 0; i < td._players.Length; i++)
            {
                if (this.CanAttack(td._players[i]))
                {
                    float dis = Vector2.Distance(this._position, td._players[i]._position);

                    if (minDis > dis)
                    {
                        targetPlayer = td._players[i];
                        minDis = dis;
                    }
                }
            }

            this._combatTargetPlayer = new List<CSPlayer>();
            if (targetPlayer != null)
            {
                this._combatTargetPlayer.Add(targetPlayer);
            }
        }

        if (this.GetCurrentTarget() != null)
        {
            this._team.StimulatePlayer(this._tacticDone == CSPlayerTacticState.UnderWay ? CSPlayerStimulation.TacticCombat : CSPlayerStimulation.Combat,
                this, _stimulateDis, _stimulateChance, _stimulateDecay);

            CSPlayer targetPlayer = this.GetCurrentTarget();
            if (targetPlayer._position != this._position)
                this._direction = targetPlayer._position - this._position;

            if (Attack(targetPlayer))
            {
                this._combatTargetPlayer = new List<CSPlayer>();

                //如果已经到残局，每次击杀刷新残局的形势
                if(this._team.IsClutch)
                {
                    this._team.EnterClutch();
                }
            }
            else //没打死对手继续把对手添加到_combatTargetPlayer队列 zjq
            {
                this._combatTargetPlayer.Add(targetPlayer);
            }
        }
    }

    bool Attack(CSPlayer p)
    {
        if (p._playerRoundStat.CurrentHp <= 0)
        {
            return true;
        }

        if (this._playerRoundStat.CurrentHp <= 0)
        {
            return true;
        }

        if (!this.WeaponCanFire())
        {
            return false;
        }

        bool crit = false;
        List<float> damages = this.GetDPT(p, ref crit);

        //if (this._team._side == CSTeamSide.CT && this._team._teamD._roundStatistics._kills == 4)
        //    damages[0] *= 10;

        //if (this._team._side == CSTeamSide.T && this._team._roundStatistics._kills == 4)
        //    damages[0] /= 10;

        if (CSGameManager.Exists)
            CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.Shot, this);

        p.Damage(this, damages);

        if (p._playerRoundStat.CurrentHp <= 0)
        {
            this.Killed(p, crit);
            return true;
        }

        return false;
    }

    /// <summary>
    /// 死亡
    /// </summary>
    void Dead()
    {
        _bhTree_CT.gameObject.SetActive(false);
        _bhTree_T.gameObject.SetActive(false);
        _combatBHTree.gameObject.SetActive(false);
        _combatBHTree.transform.parent.gameObject.SetActive(false);
    }

    /// <summary>
    /// 选手姓名
    /// </summary>
    /// <returns></returns>
    public string GetPlayerName()
    {
        return _teamMember._data.nickName;
    }

}
