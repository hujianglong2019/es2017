using UnityEngine;
using System;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;

public class StateManager<TClass> where TClass : class
{
	public abstract class State
	{
        public StateManager<TClass> _manager;

		public virtual void onEnter(TClass owner) {	}
		public virtual void onExit(TClass owner) {}
		public virtual void onUpdate(TClass owner) {}
        public virtual void onPauseUpdate(TClass owner) { }
	}

    protected TClass _owner;
	public TClass owner
	{
        protected set { _owner = value; }
		get { return _owner; }
	}

	protected Dictionary<Enum, State> _states;

	public StateManager(TClass owner)
	{
		this.owner = owner;

		_states = new Dictionary<Enum, State>();
	}

	public void addState(Enum e, State state)
	{
        _states.Add(e, state);
        state._manager = this;
	}

	public bool isStateEqual(Enum targetState)
	{
		if (_currentState == null)
		{
			return (targetState == null);
		}
		else
		{
			return _currentState.Equals(targetState);
		}
	}

    protected Enum _previousState;
	public Enum previousState
	{
		get { return _previousState; }
	}

    protected Enum _currentState;
	public Enum currentState
	{
		set
		{
			if (_currentState != null && _currentState.Equals(value))
			{
				return;
			}

			_previousState = _currentState;
			if (_previousState != null)
			{
				_states[_previousState].onExit(owner);
			}

			_currentState = value;

			if (_currentState != null)
			{
				_states[_currentState].onEnter(owner);
			}
		}
		get { return _currentState; }
	}

	public State currentExecuteState
	{
		get { return _states[_currentState]; }
	}

    public bool Pause
    {
        get;
        set;
    }

	public State getExecuteState(Enum e)
	{
		return _states[e];
	}

	public void updateState()
	{
        if (_currentState != null && !Pause)
		{
			_states[_currentState].onUpdate(owner);
		}
        if(Pause)
           _states[_currentState].onPauseUpdate(owner);

	}

    public void updateAllState()
    {
        foreach(var state in _states)
        {
            if (state.Value != null && !Pause)
            {
                state.Value.onUpdate(owner);
            }
            if (Pause)
                state.Value.onPauseUpdate(owner);
        }
    }
}
