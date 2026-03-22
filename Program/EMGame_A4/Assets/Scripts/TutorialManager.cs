using UnityEngine;
using BehaviorDesigner.Runtime;
using System;
using System.Threading;
using BehaviorDesigner;
public class TutorialManager : SingletonSpawningMonoBehaviour<TutorialManager>
{
    public BehaviorTree _behavior;

    protected override void Awake()
    {
        base.Awake();
        _behavior.DisableBehavior();
    }

    public void StartTutorial(string behavior)
    {
        if (null != _behavior.ExternalBehavior)
            return;

        _behavior.ExternalBehavior = Resources.Load<ExternalBehavior>("BehaviorTree/" + behavior);
        if (null == _behavior.ExternalBehavior)
            Debug.LogError("Cannot find tutorial behavior : " + behavior);

        _behavior.OnBehaviorEnd -= OnTutorialBehaviorEnd;
        _behavior.OnBehaviorEnd += OnTutorialBehaviorEnd;
        BehaviorManager.instance.DisableBehavior(_behavior);
        BehaviorManager.instance.EnableBehavior(_behavior);
    }

    void Update()
    {
        if(null != _behavior.ExternalBehavior)
            BehaviorManager.instance.Tick(_behavior);
    }

    void OnTutorialBehaviorEnd()
    {
        BehaviorManager.instance.DisableBehavior(_behavior);
        _behavior.ExternalBehavior = null;
    }
}
