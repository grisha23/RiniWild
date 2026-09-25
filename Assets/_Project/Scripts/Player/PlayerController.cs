using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerInputReader Input { get; private set; }
    public PlayerMovement Movement { get; private set; }
    public StateMachine StateMachine { get; private set; }

    public bool IsInvulnerable { get; set; }

    /// <summary>
    /// Время, до которого ролл заблокирован.
    /// </summary>
    public float DodgeCooldownUntil { get; private set; }

    /// <summary>
    /// Можно ли сейчас начать ролл.
    /// </summary>
    public bool CanDodge => Time.time >= DodgeCooldownUntil;

    public IdleState IdleState { get; private set; }
    public MoveState MoveState { get; private set; }
    public DodgeState DodgeState { get; private set; }

    private void Awake()
    {
        Input = GetComponent<PlayerInputReader>();
        Movement = GetComponent<PlayerMovement>();
        StateMachine = new StateMachine(this);

        IdleState = new IdleState(this);
        MoveState = new MoveState(this);
        DodgeState = new DodgeState(this);

        StateMachine.RegisterState(IdleState);
        StateMachine.RegisterState(MoveState);
        StateMachine.RegisterState(DodgeState);
    }

    private void Start()
    {
        StateMachine.ChangeState<IdleState>();
    }

    private void Update()
    {
        StateMachine.Tick(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        StateMachine.FixedTick(Time.fixedDeltaTime);
    }

    /// <summary>
    /// Запустить cooldown ролла. Вызывается из DodgeState.Enter.
    /// </summary>
    public void StartDodgeCooldown(float duration)
    {
        DodgeCooldownUntil = Time.time + duration;
    }
}