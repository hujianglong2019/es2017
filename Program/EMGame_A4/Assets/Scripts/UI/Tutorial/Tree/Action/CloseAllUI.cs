using UnityEngine;
using System.Collections;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Tutorial")]
    public class CloseAllUI : Action
    {

        public override TaskStatus OnUpdate()
        {
            if (UIManager.Exists)
            {
                UIManager.Instance.ClearStackUI();
                return TaskStatus.Success;
            }
            else
                return TaskStatus.Failure;
        }
    }
}
