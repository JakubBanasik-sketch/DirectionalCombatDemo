using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DirectionalCombat.Input
{
    public class InputReader : MonoBehaviour, PlayerInputActions.ICombatActions
    {
        public event Action OnAttackPerformed;
        public event Action OnBlockPerformed;
        public event Action OnDodgePerformed;
        public event Action<Vector2> OnDirectionChanged;

        public Vector2 CurrentDirection { get; private set; }

        private PlayerInputActions _inputActions;


        private void Awake()
        {
            _inputActions = new PlayerInputActions();
            _inputActions.Combat.SetCallbacks(this);
        }

        private void OnEnable()
        {
            if (_inputActions == null)
            {
                _inputActions = new PlayerInputActions();
                _inputActions.Combat.SetCallbacks(this);
            }

            _inputActions.Combat.Enable();
        }

        private void OnDisable()
        {
            if (_inputActions == null) return;

            _inputActions.Combat.Disable();
        }

        private void OnDestroy()
        {
            if (_inputActions == null) return;

            _inputActions.Combat.SetCallbacks(null);
            _inputActions.Dispose();
        }

        public void OnDirection(InputAction.CallbackContext context)
        {
            Vector2 newDirection = context.ReadValue<Vector2>();
            if (newDirection == CurrentDirection) return;

            CurrentDirection = newDirection;
            OnDirectionChanged?.Invoke(CurrentDirection);
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnAttackPerformed?.Invoke();
        }

        public void OnBlock(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnBlockPerformed?.Invoke();
        }

        public void OnDodge(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnDodgePerformed?.Invoke();
        }
    }
}