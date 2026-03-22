using UnityEngine;
using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("DefuseC4 when arrived the site position.")]
    [TaskCategory("FPS Player Action")]

    public class DefuseC4 : BaseAction
    {
        public SharedVector2 _position;
        public SharedVector2 _targetPosition;
        public int _c4DefuseTime;
        public float _stimulateDis = 1000; //´Ì¼¤·¶Î§
        public float _stimulateChance = 1; //´Ì¼¤¸ÅÂÊ
        public float _stimulateDecay = 0f; //´Ì¼¤Ë¥¼õ

        protected bool _c4Defusing;
        private bool _soundStartPlay, _soundEndPlay;

        public override TaskStatus OnUpdate()
        {
            if(_player._playerRoundStat._haveC4 && _player._game._stat._c4Installed && (_player._game._stat._c4DefusedPlayerIndex < 0 || _c4Defusing))
            {
                _targetPosition.Value = _player._game._stat._c4InstallSite.MapPosition;

                if(_position.Value == _targetPosition.Value)
                {
                    if (!_soundStartPlay)
                    {
                        _soundStartPlay = true;

                        if(CSGameManager.Exists)
                            CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.StartDefuse, null);
                    }

                    _player._team.StimulatePlayer(CSPlayerStimulation.DefuseC4, _player, _stimulateDis, _stimulateChance, _stimulateDecay);

                    _c4DefuseTime++;

                    int defuseTimeNeed = CSGameCfg._c4DefuseTime;
                    if (_player.HaveDefuseKit())
                        defuseTimeNeed = CSGameCfg._c4DefuseTimeWithKit;

                    if (CSGameManager.Exists)
                        CSGameManager.Instance.ShowC4DefuseBar(_position.Value, (float)_c4DefuseTime / defuseTimeNeed);

                    _player._game._stat._c4DefusedPlayerIndex = _player._index;
                    _c4Defusing = true;
                    _player._game._stat._c4Defusing = true;

                    if (_c4DefuseTime> defuseTimeNeed)
                    {
                        if (!_soundEndPlay)
                        {
                            _soundEndPlay = true;

                            if (CSGameManager.Exists)
                                CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.DefuseSuccess, null);
                        }
                        _player.DefuseC4();

                        if (CSGameManager.Exists)
                            CSGameManager.Instance.HideC4DefuseBar();

                        return TaskStatus.Failure;
                    }
                
                }
                else
                {
                    _c4Defusing = false;
                    _c4DefuseTime = 0;
                }

                return TaskStatus.Running;
            }
     

            return TaskStatus.Failure;
        }

        public override void OnStart()
        {
            _c4Defusing = false;
            if (_player._game._stat._c4DefusedPlayerIndex == _player._index)
                _c4Defusing = true;
            _soundStartPlay = false;
            _soundEndPlay = false;
            _c4DefuseTime = 0;
            _player._game._stat._c4Defusing = false;

            if (CSGameManager.Exists)
                CSGameManager.Instance.HideC4DefuseBar();
        }

        public override void OnEnd()
        {
            OnStart();
        }
    }
}