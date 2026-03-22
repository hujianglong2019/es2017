using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Event State.")]
    [TaskCategory("MobaCorePlayer")]

    public class EventStateCheck : Conditional
    {
        protected MobaCorePlayer _player;

        public override void OnAwake()
        {
            SharedInt teamSide = (SharedInt)this.Owner.GetVariable("_team");
            SharedInt position = (SharedInt)this.Owner.GetVariable("_position");
            _player = MobaGame.Instance.GetPlayer(teamSide.Value,position.Value);
        }

        public override TaskStatus OnUpdate()
        {
            if (_player.CurrentHp > 0 && _player.mobaEvent != null && MobaGame.Instance.EventController.period != MobaEventController.Period.AdvantageDefence)
                return TaskStatus.Success;

            return TaskStatus.Failure;
        }

    }
}