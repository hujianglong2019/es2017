using UnityEngine;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Jungle.")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerJungleCore : MPlayerBaseActionCore
    {
        public List<MobaCoreMonsterType[]> _junglePath;
        public int _monsterIndex;
        public MobaCoreMonster _monsterTarget;
        public int _junglePathIndex;

       
        public override void OnAwake()
        {

            base.OnAwake();

            //´òÒ°Â·¾¶
            _junglePath = new List<MobaCoreMonsterType[]>();
            _junglePath.Add(new MobaCoreMonsterType[6] { MobaCoreMonsterType.Gromp, MobaCoreMonsterType.Wolf, MobaCoreMonsterType.BlueSentinel, MobaCoreMonsterType.CrimsonRaptor, MobaCoreMonsterType.RedBrambleback, MobaCoreMonsterType.Krugs });

            if (_junglePath.Count > 0)
            {
                _junglePathIndex = _player._game.Random(0, _junglePath.Count);
            }

            _monsterIndex = _player._game.Random(0, _junglePath[_junglePathIndex].Length);
        }

        public override void OnStart()
        {
            _monsterTarget = GetMonsterTarget();
        }

        public override TaskStatus OnUpdate()
        {
 
            _player._move._bMove = true;
            _player._move.TargetPosition = _monsterTarget.Position;

            if (_player._move.IsOnPosition())
            {
                if(!_monsterTarget.IsDead())
                {
                    _monsterTarget.Damage(_player, _player.GetATK()*3f);
                }

                if(_monsterTarget.IsDead())
                {
                    _monsterTarget = GetMonsterTarget();
                }
            }
      
            return TaskStatus.Running;
        }

        public MobaCoreMonster GetMonsterTarget()
        {
            //_monsterIndex++;
            //_monsterIndex = _monsterIndex % 6;
            //MobaCoreMonsterType monsterType = _junglePath[_junglePathIndex][_monsterIndex];
            //MobaCoreMonster target = _player._game._map._monsters[_player._side][monsterType];

            List<MobaCoreMonster> targets = new List<MobaCoreMonster>();
            List<MobaCoreMonster> deadTargets = new List<MobaCoreMonster>();
     
            foreach(var m in _junglePath[_junglePathIndex])
            {
                MobaCoreMonster target = _player._game._map._monsters[_player._side][m];
                MobaCoreMonster targetD = _player._game._map._monsters[_player._side][m];

                if (!target.IsDead())
                    targets.Add(target);
                else deadTargets.Add(target);

                if (!target.IsDead())
                    targets.Add(targetD);
                else deadTargets.Add(targetD);
            }

            if(targets.Count>0)
            {
                targets.Sort((x, y) => MobaCoreMap.Distance(x, _player).CompareTo(MobaCoreMap.Distance(y, _player)));
                return targets[0];
            }
           
            if(deadTargets.Count>0)
            {
                deadTargets.Sort((x, y) => MobaCoreMap.Distance(x, _player).CompareTo(MobaCoreMap.Distance(y, _player)));
                return deadTargets[0];
            }

            return null;
        }
    }
}