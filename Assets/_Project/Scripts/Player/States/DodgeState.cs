using UnityEngine;

public class DodgeState : PlayerStateBase
{
    // ⚙️ Настройки ролла
    private const float RollDuration = 0.5f;   // весь ролл
    private const float InvulnDuration = 0.3f;   // окно неуязвимости (i-frames)
    private const float RollSpeed = 10;    // скорость движения во время ролла

    private Vector3 _rollDirection;
    private bool _invulnerabilityActive;

    public DodgeState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        base.Enter();

        player.StartDodgeCooldown(RollDuration + 0.2f);

        // 1. Определяем направление ролла
        _rollDirection = CalculateRollDirection();

        // 2. Резко разворачиваем игрока в сторону ролла
        if (_rollDirection.sqrMagnitude > 0.01f)
            player.transform.rotation = Quaternion.LookRotation(_rollDirection);

        // 3. Включаем i-frames
        _invulnerabilityActive = true;
        player.IsInvulnerable = true;

    }

    public override void Tick(float dt)
    {
        base.Tick(dt);

        // Отключаем i-frames по таймеру
        if (_invulnerabilityActive && stateTime >= InvulnDuration)
        {
            _invulnerabilityActive = false;
            player.IsInvulnerable = false;
        }

        // Двигаем игрока в направлении ролла
        player.Movement.MoveBy(_rollDirection * RollSpeed, dt);

        // Завершение ролла
        if (stateTime >= RollDuration)
        {
            if (player.Input.MoveInput.sqrMagnitude > 0.01f)
                player.StateMachine.ChangeState<MoveState>();
            else
                player.StateMachine.ChangeState<IdleState>();
        }
    }

    public override void Exit()
    {
        // Страховка: если что-то прервало ролл — снимаем неуязвимость
        player.IsInvulnerable = false;
    }

    /// <summary>
    /// Направление ролла относительно камеры (как в соулсах).
    /// Нет ввода — ролл назад от направления взгляда игрока.
    /// </summary>
    private Vector3 CalculateRollDirection()
    {
        Vector2 input = player.Input.MoveInput;

        // Нет ввода — ролл назад
        if (input.sqrMagnitude < 0.01f)
            return -player.transform.forward;

        // Есть ввод — относительно камеры
        Transform cam = Camera.main.transform;
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 dir = camForward * input.y + camRight * input.x;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f)
            dir = -player.transform.forward; // fallback

        return dir.normalized;
    }
}