using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Is In PlayerAction Position.")]
    [TaskCategory("Player Conditional")]

    public class OnPlayerActionPosition : Conditional
    {
        public bool _bFindTargetPosition;
        public Vector3 _targetPosition;
        public Quaternion _targetRotation;
        public AgentPlayer _agentPlayer;

        public FacilityBuild3D.ItemType _targetItemType;

        public override void OnStart()
        {
            _bFindTargetPosition = false;
            _agentPlayer = this.transform.parent.GetComponent<AgentPlayer>();
        }

        public override TaskStatus OnUpdate()
        {
            //if(_agentPlayer._lastAction == null)
            {
                List<FacilityItem3D> items = _agentPlayer.GetBuild().GetItem(_targetItemType);
                if (items.Count > 0)
                {
                    int itemIndex = _agentPlayer._playerIndex;
                    if (itemIndex >= items.Count)
                        itemIndex = items.Count - 1;

                    _targetPosition = items[itemIndex].transform.position;
                    _targetRotation = items[itemIndex].transform.rotation;
                    _targetPosition.y = 0;

                    _agentPlayer.transform.position = _targetPosition;
                    _agentPlayer._animator.transform.localRotation = _targetRotation;
                    _agentPlayer._animator.gameObject.SetActive(true);
                    _agentPlayer._animator.Play("PlayComputer", 0);
                    return TaskStatus.Success;
                }
            }

            _agentPlayer._animator.gameObject.SetActive(true);

            if (!_bFindTargetPosition)
            {
                List<FacilityItem3D> items = _agentPlayer.GetBuild().GetItem(_targetItemType);
                if (items.Count > 0)
                {
                    int itemIndex = _agentPlayer._playerIndex;
                    if (itemIndex >= items.Count)
                        itemIndex = items.Count - 1;

                    _targetPosition = items[itemIndex].transform.position;
                    _targetRotation = items[itemIndex].transform.rotation;
                    _targetPosition.y = 0;
                    _agentPlayer._navAgent.SetDestination(_targetPosition);
                    _agentPlayer._navAgent.updatePosition = false;
                    _agentPlayer._navAgent.Stop();
                    _bFindTargetPosition = true;
                }
            }
            else
            {
                _agentPlayer._animator.SetBool("Idle", true);
                _agentPlayer._animator.SetFloat("Speed", _agentPlayer._navAgent.velocity.magnitude);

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
            }

            return TaskStatus.Running;
        }
    }
}