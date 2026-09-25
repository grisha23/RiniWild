using System;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public IState CurrentState { get; private set; }
    public event Action<IState> OnStateChanged;

    private readonly Dictionary<Type, IState> _states = new();
    private readonly MonoBehaviour _owner;

    public StateMachine(MonoBehaviour owner) { _owner = owner; }

    public void RegisterState(IState state)
    {
        _states[state.GetType()] = state;
    }

    public void ChangeState<T>() where T : IState
    {
        if (!_states.TryGetValue(typeof(T), out var next))
        {
            Debug.LogError($"State {typeof(T).Name} not registered");
            return;
        }

        CurrentState?.Exit();
        CurrentState = next;
        CurrentState.Enter();
        OnStateChanged?.Invoke(CurrentState);
    }

    public void Tick(float dt) => CurrentState?.Tick(dt);
    public void FixedTick(float dt) => CurrentState?.FixedTick(dt);
}
