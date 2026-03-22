using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DynamicTaskProtectTower : MobaTask
{
    public int _vaildL = 15;
    public int _vaildAttackFind = 5;

    public DynamicTaskProtectTower(MobaCoreTeam team)
    {
        _team = team;
        _taskData = new MobaTaskData();
        _taskData.Reset();
        _taskData._excutePlayers = new List<MobaCorePlayer>();
    }

    public override bool NeedUpdate()
    {
        return true;
    }

    public override bool AssginTask()
    {
        foreach(var p in this._taskData._excutePlayers)
        {
            MobaCoreTower protectTower = this._taskData._target as MobaCoreTower;
            if(protectTower._towType!= MobaCoreTowerType.Nexus)
            {
                p.ProtectTower(protectTower, protectTower._lane, this._taskData._excutePlayers);
            }
            else if(protectTower._towType == MobaCoreTowerType.Nexus)
            {
                Vector2 BotLane = _team._game._map._creepManager.GetLaneCreepPosition(protectTower._sideD, MobaCoreLane.BotLane);
                Vector2 MidLane = _team._game._map._creepManager.GetLaneCreepPosition(protectTower._sideD, MobaCoreLane.MidLane);
                Vector2 TopLane = _team._game._map._creepManager.GetLaneCreepPosition(protectTower._sideD, MobaCoreLane.TopLane);

                MobaCoreLane lane = MobaCoreLane.MidLane;
                if (BotLane == protectTower.Position)  
                   lane = MobaCoreLane.BotLane;

                if (TopLane == protectTower.Position)
                    lane = MobaCoreLane.TopLane;

                p.ProtectTower(protectTower, lane, this._taskData._excutePlayers);
            }
       
        }

        return base.AssginTask();
    }

    public override bool ComputeSuccessRate()
    {
        MobaCoreTeam enemyTeam = _team._game._teams[_team._sideD];

        if (enemyTeam.CurTaskChunk == null)
            return false;

        Dictionary<MobaCoreTower,float> needProtectTower = new Dictionary<MobaCoreTower, float>();

        MobaCoreTower tower = _team._game._map.GetLaneFirstLiveTower(_team._side, MobaCoreLane.TopLane);
        if (!needProtectTower.ContainsKey(tower) && NeedProtect(tower, this._taskData._mannerType))
            needProtectTower.Add(tower, MobaCoreTower.GetTowerValue(tower._towType));

        tower = _team._game._map.GetLaneFirstLiveTower(_team._side, MobaCoreLane.MidLane);
        if (!needProtectTower.ContainsKey(tower) && NeedProtect(tower, this._taskData._mannerType))
            needProtectTower.Add(tower, MobaCoreTower.GetTowerValue(tower._towType));

        tower = _team._game._map.GetLaneFirstLiveTower(_team._side, MobaCoreLane.BotLane);
        if (!needProtectTower.ContainsKey(tower) && NeedProtect(tower, this._taskData._mannerType))
            needProtectTower.Add(tower, MobaCoreTower.GetTowerValue(tower._towType));

        ///有多个塔需要保护，按价值优先来保护塔
        MobaCoreTower targetTower = null;
        float protectValue = float.MinValue;
        foreach(var t in needProtectTower)
        {
            if(t.Value > protectValue)
            {
                protectValue = t.Value;
                targetTower = t.Key;
            }
        }

        if (targetTower == null)
            return false;

        ///基地,则尽可能的保护
        if (targetTower._towType == MobaCoreTowerType.Nexus)
        {
            this._taskData._target = targetTower;
            this._taskData._excutePlayers = new List<MobaCorePlayer>();

            foreach (MobaCorePlayer mp in this._taskData._mustExcutePlayers)
            {
                if (mp.HaveTask && mp.CurrentTask._priority > this._priority)
                {
                    continue;
                }

                if ((!mp.bCombat && mp.CurrentHp > 0))
                {
                    _taskData._excutePlayers.Add(mp);
                }
            }

            if (_taskData._excutePlayers.Count > 0)
                return true;
        }
        else
        {
            this._taskData._target = targetTower;
            _taskData._excutePlayers = GetProtectPlayer(targetTower);

            if (_taskData._excutePlayers.Count > 0)
                return true;
        }

        return false;
    }

    List<MobaCorePlayer> GetProtectPlayer(MobaCoreTower tower)
    {
        List<MobaCorePlayer> excutePlayer = new List<MobaCorePlayer>();

        float allEnemyV = _team._game._map.GetAroundPlayersDPS(tower.Position, 1, tower._sideD);
        _taskData._mustExcutePlayers.Sort((x, y) => MobaCoreMap.Distance(this._taskData._target, x).CompareTo(MobaCoreMap.Distance(this._taskData._target, y)));

        float allDefV = 0;

        foreach (MobaCorePlayer mp in _taskData._mustExcutePlayers)
        {
            if (mp.HaveTask && mp.CurrentTask._priority > this._priority)
            {
                continue;
            }

            if ((!mp.bCombat && mp.CurrentHp > 0) && MobaCoreMap.Distance(mp, this._taskData._target) <= _vaildL)
            {
                allDefV += mp.GetDPS();

                //back to defense tower
                float value = allEnemyV * 2;
                if (allDefV + tower.GetDPS() < value)
                {
                    excutePlayer.Add(mp);
                }
            }
        }
        return excutePlayer;
    }

    bool NeedProtect(MobaCoreTower tower, MOBATaskExecuteMannerType mannerType)
    {
        //保守-外塔，默认-内塔，激进-高地，非常激进-基地

        if (mannerType == MOBATaskExecuteMannerType.Low || mannerType == MOBATaskExecuteMannerType.VeryLow)
        {

        }
        else if (mannerType == MOBATaskExecuteMannerType.Normal)
        {
            if (tower._towType == MobaCoreTowerType.OuterTowerBot || tower._towType == MobaCoreTowerType.OuterTowerMid || tower._towType == MobaCoreTowerType.OuterTowerTop)
            {
                return false;
            }
        }
        else if (this._taskData._mannerType == MOBATaskExecuteMannerType.High)
        {
            if (tower._towType == MobaCoreTowerType.OuterTowerBot || tower._towType == MobaCoreTowerType.OuterTowerMid || tower._towType == MobaCoreTowerType.OuterTowerTop)
            {
                return false;
            }
            if (tower._towType == MobaCoreTowerType.InnerTowerBot || tower._towType == MobaCoreTowerType.InnerTowerMid || tower._towType == MobaCoreTowerType.InnerTowerTop)
            {
                return false;
            }
        }
        else if (this._taskData._mannerType == MOBATaskExecuteMannerType.VeryHigh)
        {
            if (tower._towType == MobaCoreTowerType.OuterTowerBot || tower._towType == MobaCoreTowerType.OuterTowerMid || tower._towType == MobaCoreTowerType.OuterTowerTop)
            {
                return false;
            }
            if (tower._towType == MobaCoreTowerType.InnerTowerBot || tower._towType == MobaCoreTowerType.InnerTowerMid || tower._towType == MobaCoreTowerType.InnerTowerTop)
            {
                return false;
            }
            if (tower._towType == MobaCoreTowerType.InhibTowerBot || tower._towType == MobaCoreTowerType.InhibTowerMid || tower._towType == MobaCoreTowerType.InhibTowerTop)
            {
                return false;
            }
        }

        List<MobaCorePlayer> enemy = _team._game._map.GetAroundPlayers(tower.Position, 1, tower._sideD);
        List<MobaCorePlayer> allies = _team._game._map.GetAroundPlayers(tower.Position, 1, tower._side);

        int alliesCount = 0;
        foreach( var ally in allies)
        {
            if(ally.CurrentTask != this)
            {
                alliesCount++;
            }
        }

        Vector2 BotLane = _team._game._map._creepManager.GetLaneCreepPosition(tower._sideD, MobaCoreLane.BotLane);
        Vector2 MidLane = _team._game._map._creepManager.GetLaneCreepPosition(tower._sideD, MobaCoreLane.MidLane);
        Vector2 TopLane = _team._game._map._creepManager.GetLaneCreepPosition(tower._sideD, MobaCoreLane.TopLane);

        if(BotLane== tower.Position || MidLane == tower.Position || TopLane == tower.Position)
            return true;

        if (enemy.Count <= 0)
            return false;

        if (enemy.Count <= alliesCount)
            return false;

        switch (tower._towType)
        {
            case MobaCoreTowerType.OuterTowerBot:
            case MobaCoreTowerType.OuterTowerMid:
            case MobaCoreTowerType.OuterTowerTop:
                if (allies.Count >= 1)
                    return false;
                break;
            case MobaCoreTowerType.InnerTowerBot:
            case MobaCoreTowerType.InnerTowerMid:
            case MobaCoreTowerType.InnerTowerTop:
                if (allies.Count >= 2)
                    return false;
                break;
            case MobaCoreTowerType.InhibTowerBot:
            case MobaCoreTowerType.InhibTowerMid:
            case MobaCoreTowerType.InhibTowerTop:
                if (allies.Count >= 3)
                    return false;
                break;
        }

        return true;
    }

}
