using UnityEngine;

public class MoveState : PlayerStateBase
{
    public MoveState(PlayerController player) : base(player) { }

    public override void Tick(float dt)
    {
        base.Tick(dt);

        if (player.Input.DodgePressed && player.CanDodge)
        {
            player.StateMachine.ChangeState<DodgeState>();
            return;
        }

        if (player.Input.MoveInput.sqrMagnitude < 0.01f)
        {
            player.StateMachine.ChangeState<IdleState>();
            return;
        }
    }
}