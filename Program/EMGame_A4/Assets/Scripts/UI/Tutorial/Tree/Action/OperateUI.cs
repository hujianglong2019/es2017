using UnityEngine;
using System.Collections;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Tutorial")]
    public class OperateUI : Action
    {
        public UIModelName _ui;
        public UIOperation _operation = UIOperation.ShowStack;
        public UIManager.CanvasType _canvas = UIManager.CanvasType.normal;

        public override TaskStatus OnUpdate()
        {
            if (UIManager.Exists)
            {
                UIManager.Instance.Command(_operation, _ui, _canvas);
                return TaskStatus.Success;
            }
            else
                return TaskStatus.Failure;
        }
    }
}