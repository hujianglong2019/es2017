using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Search Weapon")]
    [TaskCategory("FPS Player Action")]

    public class SearchWeapon : BaseAction
    {
         
        public override TaskStatus OnUpdate()
        {
            //TODO 角色是否有武器喜好倾向 或者是拿着低级武器时会主动捡起更高级的
            //if (PrimaryWeapon != EMWeapon.NONE) //有主武器不捡枪
            //    return;

            if ((_player._roundTickCount > 3 && _player._team._roundStatistics._kills == 0 && _player._team._teamD._roundStatistics._kills == 0)) //无死亡（掉落）不捡枪 //前几个tick换枪导致掉落不触发捡枪
                return TaskStatus.Running;

            if (_player.PrimaryWeapon == EMWeapon.AWP) //顶配不捡枪
                return TaskStatus.Running;

            int curValue = 0, weapon = 0;
            if (_player.PrimaryWeapon != EMWeapon.NONE)
            {
                curValue = CSWeapon.GetWeaponData(_player.PrimaryWeapon).Price;
            }

            CSMapTile tile = null;
            for (int i = (int)_player._position.x - 1; i <= (int)_player._position.x + 1; i++)
            {
                for (int j = (int)_player._position.y - 1; j <= (int)_player._position.y + 1; j++)
                {
                    if (i < 0 || i >= _player._game._map._mapTiles.GetLongLength(0) || j < 0 || j >= _player._game._map._mapTiles.GetLongLength(1))
                        continue;

                    if (null != _player._game._map._mapTiles[i, j])
                    {
                        List<int> _weapons = _player._game._map._mapTiles[i, j]._weapons;
                        for (int k = 0; k < _weapons.Count; k++)
                        {
                            CSWeapon.CSWeaponData data = CSWeapon.GetWeaponData((EMWeapon)_weapons[k]);
                            if (!CSWeapon.IsPositol(_weapons[k]))
                            {
                                int newValue = data.Price;
                                if (newValue > curValue)
                                {
                                    weapon = _weapons[k];
                                    curValue = newValue;
                                    tile = _player._game._map._mapTiles[i, j];
                                }
                            }
                        }
                    }
                }
            }

            if (weapon > 0)
            {
                if (_player.PrimaryWeapon != EMWeapon.NONE)
                    tile._weapons.Add((int)_player.PrimaryWeapon);

                _player.PrimaryWeapon = (EMWeapon)weapon;

                tile._weapons.Remove(weapon);

                if (CSGameManager.Exists)
                    CSGameManager.Instance.RecordPickUpWeapon(_player._team._index, _player._index, ((EMWeapon)weapon).ToString());
            }

            return TaskStatus.Running;
        }

    }
}
