using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskCategory("Tutorial")]
    public class TutorialWindow : Action
    {
        public UIModelName _ui;
        public string _element;
        public List<string> _contentText;
        public TutorialWindowType _type;

        private bool _actionDone;

        public override TaskStatus OnUpdate()
        {
            if (!_actionDone)
                return TaskStatus.Running;

            return TaskStatus.Success;
        }

        public override void OnStart()
        {
            _actionDone = false;
            if (UIManager.Exists)
            {
                UIManager.Instance.ShowTutorialWindow(this, _ui, _element, _contentText, _type);
            }
        }

        public void SetActionDone()
        {
            _actionDone = true;
        }
    }
}