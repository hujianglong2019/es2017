using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;



public partial class CSPlayer
{
    public int _roundTickCount;

    /// <summary>
    /// 上次开火的时间
    /// </summary>
    private int _lastFireWeaponTick;

    /// <summary>
    /// 是否在移动
    /// </summary>
    public bool _isMoving = false;


    /// <summary>
    /// 交火目标
    /// </summary>
    public List<CSPlayer> _combatTargetPlayer;
    public List<CSPlayer> _attackerPlayer;
    public List<float> _attackerDamage;


    /// <summary>
    /// 战斗模块初始化
    /// </summary>
    void RoundInitCombat()
    {
        _combatTargetPlayer = new List<CSPlayer>();
        _attackerPlayer = new List<CSPlayer>();
        _attackerDamage = new List<float>();

        _lastFireWeaponTick = 0;
    }


    /// <summary>
    /// 武器有发射速度，本次tick能否设计
    /// </summary>
    /// <returns></returns>
    public bool WeaponCanFire()
    {
        if (this.CurrentUseWeapon != EMWeapon.NONE)
        {
            CSWeapon.CSWeaponData weaponData = LuaManager.Instance._weaponDic[this.CurrentUseWeapon];
            if (_lastFireWeaponTick == 0 || weaponData.AttackTicks <= _roundTickCount - _lastFireWeaponTick)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 交火时候的第几枪
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public int GetShootCount(CSPlayer target)
    {
        int shootCount = 0;

        if (_combatTargetPlayer.Count == 1)
        {
            shootCount = 1;
        }
        else if (_combatTargetPlayer.Count > 1)
        {
            for (int i = _combatTargetPlayer.Count - 1; i >= 0; i--)
            {
                if (_combatTargetPlayer[i] == target)
                    shootCount++;
                else
                {
                    break;
                }
            }
        }
        return shootCount;
    }

    /// <summary>
    /// 是否击中目标
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public bool IsHitTarget(CSPlayer target)
    {
        float playermarksmanship = this._playerAbilityData.marksmanship;
        //反馈机制，差距太大的话，把弱队适当加强 测试
        int myWin = this._team._gameStatistics._winRound;
        int enemyWin = this._team._teamD._gameStatistics._winRound;
        if (myWin + Utility.Random(_game._random, 3, 7) < enemyWin)
        {
            int gapWin = enemyWin - myWin;
            float x = (float)gapWin / 15;
            playermarksmanship = Utility.Random(_game._random, playermarksmanship, playermarksmanship * (1 + x));
        }

        //（枪法 + 集中20% – 身法*90%）【-90%-120%】Min 20%
        float hitRate = playermarksmanship - target._playerAbilityData.agility * 0.9f;
        hitRate = Mathf.Max(33, hitRate);

        int shootCount = GetShootCount(target);
        if (shootCount == 1)
            hitRate += GetCurrentBuffValue(EMCSPlayerBuffType.FirstHitChanceAdd) * 100;
        else if (shootCount > 1)
            hitRate += GetCurrentBuffValue(EMCSPlayerBuffType.HitChanceAdd) * 100;

        //记录开枪次数
        _playerStatistics._fire++;

        if (this.PrimaryWeapon == EMWeapon.AWP)
        {
            hitRate += GetCurrentBuffValue(EMCSPlayerBuffType.AWPHitChanceAdd) * 100;

            //记录狙击枪开枪数
            _playerStatistics._awpFire++;
        }

        hitRate = Mathf.Max(20, hitRate);

        bool mustHit = false;
        if(_team.GetCurrentRoundOverall() > _team._teamD.GetCurrentRoundOverall())
        {
            if(_team._teamD._roundStatistics._kills == 4)
            {
                mustHit = true;
            }
            else if(_team._teamD._roundStatistics._kills > _team._roundStatistics._kills)
            {
                mustHit = true;
            }
        }
        else if (_team.GetCurrentRoundOverall() < _team._teamD.GetCurrentRoundOverall())
        {
            if (_team._roundStatistics._kills == 4)
            {
                mustHit = false;
            }
            else if (_team._roundStatistics._kills > _team._teamD._roundStatistics._kills)
            {
                mustHit = false;
            }
        }

        if (mustHit || hitRate > Utility.Random(_game._random, 0, 100))
        {
            //记录命中次数
            _playerStatistics._hit++;

            if (this.PrimaryWeapon == EMWeapon.AWP)
            {
                //记录狙击枪命中数
                _playerStatistics._awpHit++;
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// 是否击中头部
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public bool IsHitTargetTheHead(CSPlayer target)
    {
        // 决断50% + 选位50% -目标身法+ Random(0, 灵感)*20%;
        float hitHeadRate = this._playerAbilityData.marksmanship - target._playerAbilityData.agility;
        hitHeadRate += GetCurrentBuffValue(EMCSPlayerBuffType.CritChanceAdd) * 100;
        hitHeadRate = Mathf.Max(20, hitHeadRate);
        hitHeadRate = Mathf.Min(75, hitHeadRate);

        int shootCount = GetShootCount(target);
        if (shootCount == 1)
        {
            hitHeadRate += GetCurrentBuffValue(EMCSPlayerBuffType.FirstCritChanceAdd) * 100;
        }
        else if (shootCount > 1)
        {
            hitHeadRate = hitHeadRate / 5;
            hitHeadRate += GetCurrentBuffValue(EMCSPlayerBuffType.CritChanceAdd) * 100;
        }

        if (hitHeadRate > Utility.Random(_game._random, 0, 100))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// 得到击中目标的武器伤害
    /// </summary>
    /// <param name="target"></param>
    /// <param name="damageBodyPart"></param>
    /// <returns></returns>
    public List<float> GetWeaponDamage(CSPlayer target, EMWeaponBodyDamage damageBodyPart)
    {
        //1.血量伤害 护甲消耗
        float HPDamage = 0;
        float ArmorDamage = 0;
        CSWeapon.CSWeaponData weaponData = null;
        if (this.SecondaryWeapon != EMWeapon.NONE)
            weaponData = LuaManager.Instance._weaponDic[this.SecondaryWeapon];
        if (this.PrimaryWeapon != EMWeapon.NONE)
            weaponData = LuaManager.Instance._weaponDic[this.PrimaryWeapon];

        List<float> damages = new List<float>();
        if (weaponData == null)
        {
            damages.Add(HPDamage);
            damages.Add(ArmorDamage);
            return damages;
        }

        //3.考虑射速和命中修正
        int hitBullets = Utility.Random(_game._random, 1, (int)(weaponData.FireRate / 200 + 1));

        //距离修正(伤害=伤害*(距离系数^(距离/12.7m))
        float distance = Vector2.Distance(this._position, target._position);
        float weaponDamage = weaponData.damage * Mathf.Pow(weaponData.RangeModifier, (distance / 12.7f));
        weaponDamage *= hitBullets * weaponData.Bullets;

        if (damageBodyPart == EMWeaponBodyDamage.Head)
        {
            LuaManager.WeaponBodyDamage bodyDamge = LuaManager.Instance.GetBodyDamage(damageBodyPart);
            weaponDamage *= bodyDamge.DamageRaido;

            if (target.HaveKevlarVestHelmet())
            {
                HPDamage = weaponDamage * weaponData.ArmorRadio / 2;
                ArmorDamage = (weaponDamage - HPDamage) * 0.5f;
            }
            else
            {
                HPDamage = weaponDamage;
                ArmorDamage = 0;
            }
        }
        else if (damageBodyPart == EMWeaponBodyDamage.Abdomen
            || damageBodyPart == EMWeaponBodyDamage.Chest
            || damageBodyPart == EMWeaponBodyDamage.Hand
            || damageBodyPart == EMWeaponBodyDamage.Arm)
        {
            LuaManager.WeaponBodyDamage bodyDamge = LuaManager.Instance.GetBodyDamage(damageBodyPart);
            weaponDamage *= bodyDamge.DamageRaido;

            if (target.HaveKevlarVestHelmet() || target.HaveKevlarVest())
            {
                HPDamage = weaponDamage * weaponData.ArmorRadio;
                ArmorDamage = (weaponDamage - HPDamage) * 0.5f;
            }
            else
            {
                HPDamage = weaponDamage;
                ArmorDamage = 0;
            }
        }
        else
        {
            LuaManager.WeaponBodyDamage bodyDamge = LuaManager.Instance.GetBodyDamage(damageBodyPart);
            weaponDamage *= bodyDamge.DamageRaido;
            HPDamage = weaponDamage;
            ArmorDamage = 0;
        }

        //伤害不会溢出
        if (HPDamage < 0)
            HPDamage = 0;

        if (HPDamage > target._playerRoundStat.CurrentHp)
        {
            HPDamage = target._playerRoundStat.CurrentHp;  
        }

        damages = new List<float>();
        damages.Add(HPDamage);
        damages.Add(ArmorDamage);

        if(CSGameManager.Exists)
            CSGameManager.Instance.Log(CSLogType.Combat, ("<color=green>" + GetPlayerName() + " attack to " + target.GetPlayerName() + " damage:" + damages[0] + "[" + damages[1] + "](" + damageBodyPart + ")<" + hitBullets + "> with " + weaponData.name + " at " + distance + "m</color>"));

        return damages;
    }


    /// <summary>
    /// 成功击杀 目标
    /// </summary>
    /// <param name="p"></param>
    /// <param name="crit"></param>
    public void Killed(CSPlayer p, bool crit)
    {
        _playerRoundStat._kills++;
        _team._roundStatistics._kills++;
        _playerGameStat.kill++;
        _playerStatistics._kill = _playerGameStat.kill;
        p._playerGameStat.dead++;
        p._playerStatistics._dead = _playerGameStat.dead;

        //p.DropWeapon();

        float maxDamage = 0;
        int index = -1;
        for (int i = 0; i < p._attackerPlayer.Count; i++)
        {
            if (_index != p._attackerPlayer[i]._index)
            {
                if (p._attackerDamage[i] > maxDamage && p._attackerDamage[i] > 40)
                {
                    maxDamage = p._attackerDamage[i];
                    index = 1;
                }
            }
        }
        if (index >= 0)
        {
            p._attackerPlayer[index]._playerGameStat.assist++;
            p._attackerPlayer[index]._playerStatistics._assist = _playerGameStat.assist;
        }

        //TODO 手雷呢 记录枪械击杀数据
        if (PrimaryWeapon != EMWeapon.NONE)
        {
            _playerStatistics.AddWeaponKill(PrimaryWeapon);
        }
        else
        {
            _playerStatistics.AddWeaponKill(SecondaryWeapon);
        }

        //记录首杀
        if (_team._roundStatistics._kills == 1 && _team._teamD._roundStatistics._kills == 0)
        {
            _playerStatistics._firstKill++;
        }

        //记录爆头击杀
        if (crit)
        {
            _playerStatistics._critKill++;
        }

        //杀人奖励
        if (PrimaryWeapon != EMWeapon.NONE)
            _playerGameStat.money += LuaManager.Instance._weaponDic[PrimaryWeapon].KillAward; //CSGameCfg._killMoney;
        else
            _playerGameStat.money += LuaManager.Instance._weaponDic[SecondaryWeapon].KillAward;

        if(CSGameManager.Exists)
        {
            if (PrimaryWeapon != EMWeapon.NONE)
                CSGameManager.Instance.RecordPlayKill(_team._index, _index, p._index, PrimaryWeapon, crit);
            else CSGameManager.Instance.RecordPlayKill(_team._index, _index, p._index, SecondaryWeapon, crit);
        }


        //TODO 区域功能实现后删除该逻辑
        if (p._team._side == CSTeamSide.CT)
        {
            if (p._team.IsClutch || p._team._forceBack) return;

            if (CSGameManager.Exists)
                CSGameManager.Instance.Log(CSLogType.Combat, "<color=red>CT被击杀，判断距离包点最近的是否是T...</color>");

            //CT被击杀时判断离包点最近的是否是T 是的话触发CT回防
            CSMapTile target = null;
            List<CSMapTile> c4Site = _game._map.GetMapTile(CSMapTileName.ASide);
            c4Site.AddRange(_game._map.GetMapTile(CSMapTileName.BSide));
            for (int i = 0; i < c4Site.Count; i++)
            {
                int minDis = int.MaxValue;
                bool isT = false;
                for (int j = 0; j < _team._players.Length; j++)
                {
                    if (_team._teamD._players[j]._playerRoundStat.CurrentHp > 0)
                    {
                        int dis = _team._teamD._players[j].GetTargetTilePathDis(c4Site[i]);
                        if (dis < minDis)
                        {
                            minDis = dis;
                        }
                    }
                }
                for (int j = 0; j < _team._players.Length; j++)
                {
                    if (_team._players[j]._playerRoundStat.CurrentHp > 0)
                    {
                        int dis = _team._players[j].GetTargetTilePathDis(c4Site[i]);
                        if (dis < minDis)
                        {
                            minDis = dis;
                            isT = true;
                            break;
                        }
                    }
                }

                if (isT)
                {
                    if(CSGameManager.Exists)
                        CSGameManager.Instance.Log(CSLogType.Combat, "<color=red>距离包点最近的是T...</color>");
                    target = c4Site[i];
                    break;
                }
                else
                {
                    if (CSGameManager.Exists)
                        CSGameManager.Instance.Log(CSLogType.Combat, "<color=blue>距离包点最近的是CT...</color>");
                }
            }

            if (null != target)
            {
                _team.StimulatePlayer(CSPlayerStimulation.InstallC4, this, 1000, 1, 0);
                //p._team._forceBack = true;
                //p._team._forceBackTarget = target;
            }
        }
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    /// <param name="player"></param>
    /// <param name="damages"></param>
    public void Damage(CSPlayer player, List<float> damages)
    {
        float damage = damages[0];

        //护甲的伤害
        float armorDamage = 0;
        if (damages.Count >= 2)
        {
            armorDamage = damages[1];
            _playerGameStat.armor -= armorDamage;
            if (_playerGameStat.armor <= 0) //护甲损坏
            {
                _playerGameStat.armor = 0;
                RemoveKevlarVest();
            }
        }

        if (damage >= 0 && null != player)
        {
            if (player._team._side != _team._side)
            {
                bool _attackRecord = false;
                for (int i = 0; i < _attackerPlayer.Count; i++)
                {
                    if (_attackerPlayer[i]._index == player._index)
                    {
                        _attackRecord = true;
                        _attackerDamage[i] += damage;
                        break;
                    }
                }
                if (!_attackRecord)
                {
                    _attackerPlayer.Add(player);
                    _attackerDamage.Add(damage);
                }
            }
        }

        _playerRoundStat.CurrentHp -= damage;
        if (_playerRoundStat.CurrentHp <= 0)
        {
            _playerRoundStat.CurrentHp = 0;
            _playerGameStat.armor = 0;
            DropAllWeapon();
            RemoveKevlarVest();
            Dead();

            if (_skillUpdate != null)
                _skillUpdate();

            if (_game._stat._c4DefusedPlayerIndex == _index) //如果在拆除C4中被击杀 切换C4拆除状态
            {
                _game._stat._c4DefusedPlayerIndex = -1;
                _game._stat._c4Defusing = false;

                if (CSGameManager.Exists)
                    CSGameManager.Instance.HideC4DefuseBar();
            }
        }

        if (null != _hpChangeEvent)
        {
            _hpChangeEvent();
        }
    }


    /// <summary>
    /// 计算伤害输出
    /// </summary>
    /// <param name="target"></param>
    /// <param name="bHitHead"></param>
    /// <returns></returns>
    public List<float> GetDPT(CSPlayer target, ref bool bHitHead)
    {
        bHitHead = false;
        List<float> damages = new List<float>();

        //fire time record for CSWeaponData AttackTicks like awp 4tick one shoot
        this._lastFireWeaponTick = _roundTickCount;

        TickCombatBuffer(target);

        if (IsHitTarget(target))
        {
            if (IsHitTargetTheHead(target))
            {
                damages = GetWeaponDamage(target, EMWeaponBodyDamage.Head);
                bHitHead = true;
            }
            else
            {
                int index = Utility.Random(_game._random, ((int)EMWeaponBodyDamage.Head) + 1, (int)EMWeaponBodyDamage.Foot + 1);
                damages = GetWeaponDamage(target, (EMWeaponBodyDamage)index);
            }

            float dis = Vector2.Distance(_position, target._position);
            if (CurPlayerRender != null)
                CurPlayerRender.ShowTrajectory(dis);

            //记录伤害
            _playerStatistics._allDamage += damages[0];

        }
        else
        {
            float dis = Vector2.Distance(_position, target._position + new Vector2(0.7f, 0.7f));
            if (CurPlayerRender != null)
                CurPlayerRender.ShowTrajectory(dis);
            damages.Add(0);
            damages.Add(0);

            if(CSGameManager.Exists)
                CSGameManager.Instance.Log(CSLogType.Combat, ("<color=red>" + GetPlayerName() + " attack to " + target.GetPlayerName() + " missed with " + PrimaryWeapon + "</color>"));

        }

        return damages;
    }



    public void C4Explode()
    {
        if (_playerRoundStat.CurrentHp <= 0)
            return;

        Vector2 c4Position = _game._stat._c4InstallSite.MapPosition;
        if (!_game._map.CanSee(c4Position, _position))
            return;

        int c4Dis = (int)Vector2.Distance(c4Position, _position);

        //炸弹的威力为230
        //float damage = 230;

        float a1 = 450.7f/5;
        float b1 = 75.68f;
        float c1 = 789.2f;

        float x = Mathf.Pow(((float)c4Dis * (100f / 2.54f) - b1) / c1, 2f);
        float damage = a1 * Mathf.Exp(-x);
        float damageAromr = 0;

        if (HaveKevlarVest())
        {
            damage = damage / 2;
            damageAromr = damage / 2;
        }

        if (damage > 0)
        {
            List<float> damages = new List<float>();
            damages.Add(damage);
            damages.Add(damageAromr);
            Damage(null, damages);
        }
    }



    /// <summary>
    /// 热点 朝向
    /// </summary>
    public void ChooseHotPoint()
    {
        CSMapTile tile = GetPlayerMapTile();
        if (tile != null)
        {
            if (tile._hotPoints.Count > 0)
            {
                this._direction = tile._hotPoints[Utility.Random(_game._random, 0, tile._hotPoints.Count)] - this._position; //朝向随机热点
            }
        }
    }


    /// <summary>
    /// 当前交火对象
    /// </summary>
    /// <returns></returns>
    public CSPlayer GetCurrentTarget()
    {
        if (_combatTargetPlayer.Count > 0)
            return _combatTargetPlayer[_combatTargetPlayer.Count - 1];

        return null;
    }

    /// <summary>
    /// 获取目标对象与自己朝向的角度
    /// </summary>
    /// <param name="p"></param>
    /// <returns></returns>
    public float GetTargetDegree(CSPlayer p)
    {
        Vector3 mDir = CurPlayerRender._dir.transform.TransformDirection(Vector3.up);
        Vector3 tDir = p._position - _position;

        return Vector3.Angle(mDir, tDir);
    }

    /// <summary>
    /// 获取目标位置与自己朝向的角度
    /// </summary>
    /// <param name="p"></param>
    /// <returns></returns>
    public float GetCustomDegree(Vector2 pos)
    {
        Vector3 mDir = CurPlayerRender._dir.transform.TransformDirection(Vector3.up);
        Vector3 tDir = _position - pos;

        return Vector3.Angle(mDir, tDir);
    }

    /// <summary>
    /// 获取到目标地块的路径长度
    /// </summary>
    /// <param name="tile"></param>
    /// <returns></returns>
    public int GetTargetTilePathDis(CSMapTile tile)
    {
        AStarNode startNode = _game._map._aStarUtils.GetNode((int)_position.x, (int)_position.y);
        AStarNode endNode = _game._map._aStarUtils.GetNode(tile._posX, tile._posY);
        IList<AStarNode> _path = _game._map._aStarUtils.FindPath(startNode, endNode);
        return _path.Count - 2;
    }
















    //Damage Response Speed, 当前TICK的 反应速度，决定着这个回合开枪的先后顺序
    public float _responseSpeed;
    public float GetResponseSpeed()
    {
        _responseSpeed = _playerAbilityData.response;

        if (!_isMoving) //不动时有反应优势
        {
            _responseSpeed *= 1.2f;
        }

        _responseSpeed *= (1f+ GetCurrentBuffValue(EMCSPlayerBuffType.ResponseSpeedAdd));

        return _responseSpeed;
    }


}