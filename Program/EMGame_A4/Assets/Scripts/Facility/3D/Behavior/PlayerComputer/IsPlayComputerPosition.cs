using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Player Is Play Computer Position.")]
    [TaskCategory("Player Conditional")]

    public class IsPlayComputerPosition : Conditional
    {
        public bool _bFindTargetPosition;
        public Vector3 _targetPosition;
        public Quaternion _targetRotation;

        public AgentPlayer _agentPlayer;

        public override void OnStart()
        {
            _bFindTargetPosition = false;
            _agentPlayer = this.transform.parent.GetComponent<AgentPlayer>();
        }

        public override TaskStatus OnUpdate()
        {
            if (!_bFindTargetPosition)
            {
                //找到目标点
                List<FacilityItem3D> computerChair = _agentPlayer.GetBuild().GetItem(FacilityBuild3D.ItemType.Computer);
                if (computerChair.Count > 0)
                {
                    _targetPosition = computerChair[_agentPlayer._playerIndex].transform.position;
                    _targetPosition.y = 0;
                    _targetRotation = computerChair[_agentPlayer._playerIndex].transform.rotation;
                    
                    _agentPlayer._navAgent.SetDestination(_targetPosition);
                    _agentPlayer._navAgent.updatePosition = false;
                    _agentPlayer._navAgent.Stop();
                    _bFindTargetPosition = true;
                }
            }
            else
            {
                if (_agentPlayer._navAgent.hasPath && _agentPlayer._animator.GetCurrentAnimatorClipInfo(0)[0].clip.name == "Idle")
                {
                    Vector3 dir = _agentPlayer._navAgent.path.corners[1] - _agentPlayer._animator.transform.position;
                    dir.y = 0;

                    Quaternion target = Quaternion.FromToRotation(new Vector3(0, 0, 1), dir);
                    _agentPlayer._animator.transform.localRotation = target;
                    _agentPlayer._navAgent.updatePosition = true;
                    _agentPlayer._navAgent.Resume();
                }

                if (_agentPlayer.AgentDone())
                {
                    _agentPlayer._animator.transform.localRotation = _targetRotation;
                    return TaskStatus.Success;
                }

                _agentPlayer._animator.SetBool("Idle", true);
                _agentPlayer._animator.SetFloat("Speed", _agentPlayer._navAgent.velocity.magnitude);

            }

            return TaskStatus.Running;
        }
    }
}