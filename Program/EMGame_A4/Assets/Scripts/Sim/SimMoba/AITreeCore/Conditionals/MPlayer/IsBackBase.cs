using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("IsBackBase")]
    [TaskCategory("MobaCorePlayer")]

    public class IsBackBaseCore : Conditional
    {
        protected MobaCorePlayer _player;

        public override void OnAwake()
        {
            SharedInt teamSide = (SharedInt)this.Owner.GetVariable("_team");
            SharedInt position = (SharedInt)this.Owner.GetVariable("_position");
            _player = MobaGame.Instance.GetPlayer(teamSide.Value, position.Value);
        }

        public override TaskStatus OnUpdate()
        {
            if (ComputeSuccessRate() || _player.bBackbase)
            {
                _player.bBackbase = true;
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    
        bool ComputeSuccessRate()
        {

            if (_player._game._teams[_player._sideD].GetDeadCount() == 5)
                return false;

            if (_player.mobaEvent != null)
                return false;

            float hpThreshold = _player.backBaseHpPercent;

            if (_player._game._teams[_player._side].CurTaskChunk == null)
                return false;

            //switch (_player._game._teams[_player._side].CurTaskChunk.GetMobaPlayerBackBaseMannerType((int)_player._playerPosition))
            //{
            //    case MOBATaskExecuteMannerType.VeryLow:
            //        hpThreshold = 0.8f;
            //        break;
            //    case MOBATaskExecuteMannerType.Low:
            //        hpThreshold = 0.7f;
            //        break;
            //    case MOBATaskExecuteMannerType.Normal:
            //        hpThreshold = 0.6f;
            //        break;
            //    case MOBATaskExecuteMannerType.High:
            //        hpThreshold = 0.35f;
            //        break;
            //    case MOBATaskExecuteMannerType.VeryHigh:
            //        hpThreshold = 0.25f;
            //        break;
            //}

            if (_player.CanTeleportBase() && _player.CurrentHp / _player.MaxHp() <= hpThreshold)
            {
                return true;
            }

            return false;
        }
    }
}