using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("NexusIsAttacked.")]
    [TaskCategory("MobaCorePlayer")]

    public class IsDefenseNexus : Conditional
    {
        protected MobaCoreTower _nexus;
        protected int _side;

        public override void OnAwake()
        {
            _side = ((SharedInt)this.Owner.GetVariable("_team")).Value;
            _nexus = MobaGame.Instance.GetTeam(_side)._game._map._towers[_side][MobaCoreTowerType.Nexus];
        }

        public override TaskStatus OnUpdate()
        {
            //水晶周围有敌人
            foreach (var player in MobaGame.Instance.GetTeam(1 - _side)._players)
            {
                if(!player.IsDead() && MobaCoreMap.Distance(_nexus, player) <= 1)
                {
                    return TaskStatus.Success;
                }
            }

            return TaskStatus.Failure;
        }
    }
}