using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("it will return success when c4 can be defused.")]
    [TaskCategory("FPS Player Conditional")]

    public class CanC4Defuse : BaseConditional
    {
        public override TaskStatus OnUpdate()
        {
            if(!_player.IsC4Installed())
                return TaskStatus.Failure;

            if (_player.IsC4Defused())
                return TaskStatus.Failure;

            if (_player.IsC4Defusing())
                return TaskStatus.Failure;

            if (_player._team._side == CSTeamSide.CT)
            {
                float distance = float.MaxValue;
                int index = -1;
                for (int i = 0; i < _player._team._players.Length; i++)
                {
                    CSPlayer pToDefuse = _player._team._players[i];
                    if (pToDefuse._playerRoundStat.CurrentHp <= 0)
                        continue;

                    float dis = Vector2.Distance(pToDefuse._position, _player._game._stat._c4InstallSite.MapPosition);
                    if (pToDefuse.HaveDefuseKit())
                        dis -= CSGameCfg._c4DefuseTime - CSGameCfg._c4DefuseTimeWithKit;

                    if (dis < distance)
                    {
                        distance = dis;
                        index = i;
                    }
                }

                if(distance > _player._game._stat._c4ExplodeLeftTime+1)
                    return TaskStatus.Failure;

                if (index >= 0)
                {
                    for (int i = 0; i < _player._team._players.Length; i++)
                    {
                        if (_player._team._players[i]._playerRoundStat.CurrentHp <= 0)
                            continue;
                        _player._team._players[i].HaveC4(false, null);
                    }

                    _player._team._c4Player = _player._team._players[index];
                    _player._team._c4Player.HaveC4(true, _player._game._stat._c4InstallSite);

                    if(_player == _player._team._c4Player)
                        return TaskStatus.Success;
                    else return TaskStatus.Failure;
                }
            }

            return TaskStatus.Failure;
        }
    }
}