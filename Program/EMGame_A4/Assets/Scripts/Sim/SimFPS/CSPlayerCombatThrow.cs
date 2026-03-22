using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;



public partial class CSPlayer
{
    public class Missile
    {
        public TacticsAction.ActionType type;
        public Vector2 target;
        public int costTicks;
        public float param;
        public Missile(TacticsAction.ActionType type, Vector2 target, int costTicks, float param)
        {
            this.type = type;
            this.target = target;
            this.costTicks = costTicks;
            this.param = param;
        }
    }

    private List<Missile> _missiles;

    void RoundInitCombatThorw()
    {
        _missiles = new List<Missile>();
    }

    public void MissileThrow(TacticsAction.ActionType type, Vector2 target, int costTicks, float param)
    {
        if (null == _missiles)
            _missiles = new List<Missile>();
        _missiles.Add(new Missile(type, target, costTicks, param));
    }

    void TickCombatThorw()
    {
        if (null != _missiles)
        {
            for (int i = _missiles.Count - 1; i >= 0; i--)
            {
                _missiles[i].costTicks--;
                if (_missiles[i].costTicks <= 0)
                {
                    switch (_missiles[i].type)
                    {
                        case TacticsAction.ActionType.throwFlash:
                            if(OnThrowBombFlash!=null)
                                OnThrowBombFlash(_missiles[i].target);
                            BombFlashBuffer(_missiles[i]);
                            break;
                        case TacticsAction.ActionType.throwGrenade:
                            if(OnThrowBombGrenade!=null)
                                OnThrowBombGrenade(_missiles[i].target);
                            BombGrenadeBuffer(_missiles[i]);
                            break;
                        case TacticsAction.ActionType.throwSmoke:
                            if(OnThrowBombSmoke!=null)
                                OnThrowBombSmoke(_missiles[i].target);
                            BombSmokeBuffer(_missiles[i]);
                            break;
                    }
                    _missiles.RemoveAt(i);
                }
            }
        }
    }

    //降低反应数值
    void BombFlashBuffer(Missile bomb)
    {
        //for (int j = 0; j < _team._players.Length; j++)
        //{
        //    float degree = _team._players[j].GetCustomDegree(bomb.target);
        //    float effect = 0;
        //    if (degree >= -45 && degree <= 45)
        //    {
        //        effect = 1;
        //    }
        //    else if ((degree > 45 && degree <= 90) || (degree <= -45 && degree >= -90))
        //    {
        //        effect = 0.5f;
        //    }
        //    if (effect > 0)
        //    {
        //        //Flash_Time（tick） = 投掷者道具-被闪者（集中+预判*0.5）/1.5 * rand（0.25,1）/10，向下取整
        //        int ticks = (int)((_playerAbilityData.grenadeability - (_team._players[j]._playerAbilityData.attentiveness + _team._players[j]._playerAbilityData.playingIQ * 0.5f) / 1.5f) *
        //            Utility.Random(_game._random, 0.25f, 1) / 10);
        //        if (ticks > 0)
        //        {
        //            _team._players[j].AddBuff(CSPlayerBuffScource.Continuous, EMCSPlayerBuffType.Flash, 1, ticks);
        //        }
        //        CSGameManager.Instance.Log(CSLogType.Missile, _team._players[j].GetPlayerName() + " is flashed " + ticks + " ticks");
        //    }
        //}
        //for (int j = 0; j < _team._teamD._players.Length; j++)
        //{
        //    float degree = _team._teamD._players[j].GetCustomDegree(bomb.target);
        //    float effect = 0;
        //    if (degree >= -45 && degree <= 45)
        //    {
        //        effect = 1;
        //    }
        //    else if ((degree > 45 && degree <= 90) || (degree <= -45 && degree >= -90))
        //    {
        //        effect = 0.5f;
        //    }
        //    if (effect > 0)
        //    {
        //        //Flash_Time（tick） = 投掷者道具-被闪者（集中+预判*0.5）/1.5 * rand（0.25,1）/10，向下取整
        //        int ticks = (int)((_playerAbilityData.grenadeability - (_team._teamD._players[j]._playerAbilityData.attentiveness + _team._teamD._players[j]._playerAbilityData.playingIQ * 0.5f) / 1.5f) *
        //            Utility.Random(_game._random, 0.25f, 1) / 10);
        //        if (ticks > 0)
        //        {
        //            _team._teamD._players[j].AddBuff(CSPlayerBuffScource.Continuous, EMCSPlayerBuffType.Flash, 1, ticks);
        //        }
        //        CSGameManager.Instance.Log(CSLogType.Missile, _team._teamD._players[j].GetPlayerName() + " is flashed " + ticks + " ticks");
        //    }
        //}
    }

    //周边一个1个格子，造成伤害
    void BombGrenadeBuffer(Missile bomb)
    {
        /* CSMapTile[] tiles = GetAroundMap((int)bomb.target.x, (int)bomb.target.y);
         for (int j = 0; j < _team._players.Length; j++)
         {
             if ((int)_team._players[j]._position.x == (int)bomb.target.x && (int)_team._players[j]._position.y == (int)bomb.target.y)
             {
                 float damage = bomb.param;
                 if (_team._players[j].HaveKevlarVest())
                     damage -= 40; //有护甲降低40点伤害
                 if (damage > 0)
                 {
                     _team._players[j].Damage(this, damage);
                     CSGameManager.Instance.Log(CSLogType.Missile, _team._players[j].GetPlayerName() + " is attacked by grenade with " + damage + " damage.");
                 }
             }
             else
             {
                 for (int k = 0; k < tiles.Length; k++)
                 {
                     if (null != tiles[k] && (int)_team._players[j]._position.x == tiles[k]._posX && (int)_team._players[j]._position.y == tiles[k]._posY)
                     {
                         float damage = bomb.param;
                         if (_team._players[j].HaveKevlarVest())
                             damage -= 40; //有护甲降低40点伤害
                         if (damage > 0)
                         {
                             damage = damage * Utility.Random(_game._random,0.25f, 0.5f);
                             _team._players[j].Damage(this, damage);
                             CSGameManager.Instance.Log(CSLogType.Missile, _team._players[j].GetPlayerName() + " is attacked by grenade with " + damage + " damage.");
                         }
                         break;
                     }
                 }
             }
         }
         for (int j = 0; j < _team._teamD._players.Length; j++)
         {
             if ((int)_team._teamD._players[j]._position.x == (int)bomb.target.x && (int)_team._teamD._players[j]._position.y == (int)bomb.target.y)
             {
                 float damage = bomb.param;
                 if (_team._teamD._players[j].HaveKevlarVest())
                     damage -= 40; //有护甲降低40点伤害
                 if (damage > 0)
                 {
                     _team._teamD._players[j].Damage(this, damage);
                     CSGameManager.Instance.Log(CSLogType.Missile, _team._teamD._players[j].GetPlayerName() + " is attacked by grenade with " + damage + " damage.");
                 }
             }
             else
             {
                 for (int k = 0; k < tiles.Length; k++)
                 {
                     if (null != tiles[k] && (int)_team._teamD._players[j]._position.x == tiles[k]._posX && (int)_team._teamD._players[j]._position.y == tiles[k]._posY)
                     {
                         float damage = bomb.param;
                         if (_team._teamD._players[j].HaveKevlarVest())
                             damage -= 40; //有护甲降低40点伤害
                         if (damage > 0)
                         {
                             damage = damage * Utility.Random(_game._random,0.25f, 0.5f);
                             _team._teamD._players[j].Damage(this, damage);
                             CSGameManager.Instance.Log(CSLogType.Missile, _team._teamD._players[j].GetPlayerName() + " is attacked by grenade with " + damage + " damage.");
                         }
                         break;
                     }
                 }
             }
         }*/
    }

    //周边一个1个格子，不可视，持续15个tick(秒)
    void BombSmokeBuffer(Missile bomb)
    {
        //float fault = Mathf.Pow((100 - this._playerAbilityData.grenadeability) / 100, 3); //失误概率 = [（100 – 选手道具属性）/100]^3
        //if (Utility.RandomValid(_game._random, 0f, 1f, fault)) //失误
        //{
        //    CSMapTile[] tiles = this.GetAroundMap((int)bomb.target.x, (int)bomb.target.y);
        //    List<CSMapTile> tilesAvaliable = new List<CSMapTile>();
        //    for (int i = 0; i < tiles.Length; i++)
        //    {
        //        if (null != tiles[i])
        //            tilesAvaliable.Add(tiles[i]);
        //    }
        //    CSMapTile faultTile = tilesAvaliable[Utility.Random(_game._random, 0, tilesAvaliable.Count)];
        //    if (null != faultTile)
        //    {
        //        //faultTile.StartSmoke(10);
        //        tiles = this.GetAroundMap(faultTile._posX, faultTile._posY);
        //        for (int i = 0; i < tiles.Length; i++)
        //        {
        //            //if (null != tiles[i])
        //            //tiles[i].StartSmoke(10);
        //        }
        //    }
        //}
        //else //未失误
        //{
        //    //_game._map._mapTiles[(int)bomb.target.x, (int)bomb.target.y].StartSmoke(10);
        //    CSMapTile[] tiles = this.GetAroundMap((int)bomb.target.x, (int)bomb.target.y);
        //    for (int i = 0; i < tiles.Length; i++)
        //    {
        //        //if (null != tiles[i])
        //        //tiles[i].StartSmoke(10);
        //    }
        //}
        ////_game._map.VisibleInit(); //重置可见地块
    }

}