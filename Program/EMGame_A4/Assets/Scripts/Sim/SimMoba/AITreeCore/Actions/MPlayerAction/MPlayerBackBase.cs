using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player BackBase")]
    [TaskCategory("MobaCorePlayer")]

    public class MPlayerBackBaseCore : MPlayerBaseActionCore
    {
        protected int _needTickCount;

        public override void OnStart()
        {
            _needTickCount = 2;

            if (_player.OnBackbase != null)
                _player.OnBackbase();

            _player._move._bMove = false;
        }

        public override TaskStatus OnUpdate()
        {
            if (_needTickCount <=0)
            {
                _player.Backbase();
                _player._move._bMove = true;
            }
            _needTickCount--;
            return TaskStatus.Running;
        }
    }
}
 