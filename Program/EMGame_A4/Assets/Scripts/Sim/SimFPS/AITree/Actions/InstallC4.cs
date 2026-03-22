using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("InstallC4 when in the position.")]
    [TaskCategory("FPS Player Action")]

    public class InstallC4 : BaseAction
    {
        public SharedVector2 _targetPosition;
        public SharedVector2 _position;
        public int  _c4InstallTimeCurrent;

        public float _stimulateDis = 1000; //´Ì¼¤·¶Î§
        public float _stimulateChance = 1; //´Ì¼¤¸ÅÂÊ
        public float _stimulateDecay = 0f; //´Ì¼¤Ë¥¼õ

        private bool _soundStartPlay, _soundEndPlay;

        public override TaskStatus OnUpdate()
        {
            _targetPosition.Value =  _player._playerRoundStat._targetC4Site.MapPosition;

            if (_position.Value == _targetPosition.Value)
            {
                _player._team.StimulatePlayer(CSPlayerStimulation.InstallC4, _player, _stimulateDis, _stimulateChance, _stimulateDecay);

                if(!_soundStartPlay)
                {
                    _soundStartPlay = true;

                    if (CSGameManager.Exists)
                        CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.StartPlant, null);
                }

                _c4InstallTimeCurrent++;

                if(CSGameManager.Exists)
                    CSGameManager.Instance.ShowC4InstallBar(_position.Value,(float)_c4InstallTimeCurrent / CSGameCfg._c4InstallTime);

                if (_c4InstallTimeCurrent > CSGameCfg._c4InstallTime && !_player.IsC4Installed())
                {
                    if (!_soundEndPlay)
                    {
                        _soundEndPlay = true;

                        if (CSGameManager.Exists)
                            CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.BombHasBeenPlanted, null);
                    }
                    _player.InstallC4(_player._playerRoundStat._targetC4Site._name);

                    if (CSGameManager.Exists)
                        CSGameManager.Instance.HideC4InstallBar();

                    return TaskStatus.Running;
                }
            }
            else
            {
                _c4InstallTimeCurrent = 0;
            }

            return TaskStatus.Running;
        }

        public override void OnStart()
        {
            _soundStartPlay = false;
            _soundEndPlay = false;
            _c4InstallTimeCurrent = 0;
        }
    }
}