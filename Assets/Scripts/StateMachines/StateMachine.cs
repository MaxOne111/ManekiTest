using System;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    private readonly Dictionary<Type, IState> _states = new();

    private IState _currentState;
    

    public void AddState<TState>(TState state) where TState : class, IState
    {
        _states.Add(typeof(TState), state);
    }
    
    
    public void Enter<TState>() where TState : class , IState
    {
        if (!_states.TryGetValue(typeof(TState), out IState newState))
        {
            Debug.LogError($"State {typeof(TState)} is not registered");
            return;
        }

        if (_currentState == _states[typeof(TState)])
            return;

        if (_currentState != null)
        {
            _currentState.Exit();
            
            DebugExitState(_currentState);
        }
        
        _currentState = _states[typeof(TState)];
        
        _currentState.Enter();
        
        DebugEnterState(_currentState);
    }
    
    public void ReEnter<T>() where T : IState
    {
        var state = _states[typeof(T)];

        state.Exit();
        state.Enter();

        _currentState = state;
    }
    
    private static void DebugEnterState(IState state)
    {
        Debug.Log($"<-Enter state: {state.GetType()}, time: {DateTime.Now.ToString("HH:mm:ss zz")}");
    }

    private static void DebugExitState(IState state)
    {
        Debug.Log($"->Exit state: {state.GetType()}, time: {DateTime.Now.ToString("HH:mm:ss zz")}");
    }

}