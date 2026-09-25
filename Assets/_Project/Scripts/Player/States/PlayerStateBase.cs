using UnityEngine;

public abstract class PlayerStateBase : IState
{
    protected readonly PlayerController player;
    protected float stateTime;

    protected PlayerStateBase(PlayerController player) { this.player = player; }

    public virtual void Enter() { stateTime = 0f; }
    public virtual void Tick(float dt) { stateTime += dt; }
    public virtual void FixedTick(float dt) { }
    public virtual void Exit() { }
}