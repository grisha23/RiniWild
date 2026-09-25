using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool SprintHeld { get; private set; }
    public bool LightAttackPressed { get; private set; }
    public bool HeavyAttackPressed { get; private set; }

    public bool LockOnPressed
    {
        get
        {
            if (!_lockOnQueued) return false;
            _lockOnQueued = false;
            return true;
        }
    }
    public bool DodgePressed
    {
        get
        {
            if (!_dodgeQueued) return false;
            _dodgeQueued = false;
            return true;
        }
    }


    // ќдноразовые триггеры (потребл€ютс€ при чтении)
    private bool _dodgeQueued;
    // private bool _lightAttackQueued;
    // private bool _heavyAttackQueued;
    private bool _lockOnQueued;


    // «акомментировано до ƒн€ 11 (комбо атак)
    // private bool _lightAttackQueued;
    // private bool _heavyAttackQueued;

    // public bool LightAttackPressed
    // {
    //     get
    //     {
    //         if (!_lightAttackQueued) return false;
    //         _lightAttackQueued = false;
    //         return true;
    //     }
    // }


    private PlayerControls _actions;

    private void Awake()
    {
        _actions = new PlayerControls();
    }

    private void OnEnable()
    {
        _actions.Player.Enable();

        _actions.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        _actions.Player.Move.canceled += ctx => MoveInput = Vector2.zero;

        _actions.Player.Look.performed += ctx => LookInput = ctx.ReadValue<Vector2>();
        _actions.Player.Look.canceled += ctx => LookInput = Vector2.zero;

        _actions.Player.Sprint.performed += ctx => SprintHeld = true;
        _actions.Player.Sprint.canceled += ctx => SprintHeld = false;

        // ќдноразовые Ч ставим флаг, а не bool-свойствоџ
        _actions.Player.Dodge.performed += ctx => _dodgeQueued = true;
        //_actions.Player.LightAttack.performed += ctx => _lightAttackQueued = true;
        //_actions.Player.HeavyAttack.performed += ctx => _heavyAttackQueued = true;
        _actions.Player.LockOn.performed += ctx => _lockOnQueued = true;
    }

    private void OnDisable()
    {
        if (_actions == null) return;
        _actions.Player.Disable();
    }
}