using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class DelayCallFunctionManager : SingletonSpawningMonoBehaviour<DelayCallFunctionManager>
{
    public class DelayCallFunction
    {
        public bool _free;
        public GameObject _target;
        public UnityAction _function;
        public float _time;

        public void Word(GameObject target, UnityAction function, float time)
        {
            _free = false;
            _target = target;
            _function = function;
            _time = time;
        }

        public void Free()
        {
            _free = true;
            _target = null;
            _function = null;
            _time = 0;
        }
    }

    protected List<DelayCallFunction> _delayCallFunctions;

    protected override void Awake()
    {
        base.Awake();

        _delayCallFunctions = new List<DelayCallFunction>(20); //pool
        for (int i = 0; i < _delayCallFunctions.Count; i++)
        {
            _delayCallFunctions[i] = new DelayCallFunction();
            _delayCallFunctions[i].Free();
        }
    }
	
	void Update ()
    {
        for (int i = 0; i < _delayCallFunctions.Count; i++)
        {
            if(!_delayCallFunctions[i]._free)
            {
                _delayCallFunctions[i]._time -= Time.deltaTime;
                if(_delayCallFunctions[i]._time <= 0)
                {
                    if(null != _delayCallFunctions[i]._target)
                        _delayCallFunctions[i]._function();
                    _delayCallFunctions[i].Free();
                }
            }
        }
	}

    public void StartDelayCallFunction(GameObject target, UnityAction function, float time)
    {
        for (int i = 0; i < _delayCallFunctions.Count; i++)
        {
            if(_delayCallFunctions[i]._free)
            {
                _delayCallFunctions[i].Word(target, function, time);
                return;
            }
        }

        DelayCallFunction newDelay = new DelayCallFunction();
        newDelay.Word(target, function, time);
        _delayCallFunctions.Add(newDelay);
    }

    public void StopDelayCallFunction(GameObject target, UnityAction function)
    {
        for (int i = 0; i < _delayCallFunctions.Count; i++)
        {
            if (_delayCallFunctions[i]._target == target && _delayCallFunctions[i]._function == function)
            {
                _delayCallFunctions[i].Free();
                return;
            }
        }
    }

    public void StopAllDelayCallFunction()
    {
        for (int i = 0; i < _delayCallFunctions.Count; i++)
        {
            _delayCallFunctions[i].Free();
        }
    }
}
