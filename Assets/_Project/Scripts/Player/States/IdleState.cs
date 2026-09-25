using UnityEngine;

public class IdleState : PlayerStateBase
{
    public IdleState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        // «десь позже Ч проиграть анимацию Idle
    }

    public override void Tick(float dt)
    {
        base.Tick(dt);

        if (player.Input.DodgePressed && player.CanDodge)
        {
            player.StateMachine.ChangeState<DodgeState>();
            return;
        }

        if (player.Input.MoveInput.sqrMagnitude > 0.01f)
        {
            player.StateMachine.ChangeState<MoveState>();
            return;
        }
    }
}