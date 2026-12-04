using System.Collections;
using UnityEngine;
using DirectionalCombat.Core;

namespace DirectionalCombat.Combat
{
    [RequireComponent(typeof(PlayerCombat), typeof(Renderer))]
    public class PlayerVisuals : MonoBehaviour
    {
        [Header("Stance (WASD Preparation)")]
        [SerializeField] private float _stanceSideOffset = 0.2f;
        [SerializeField] private float _stanceUpScaleY = 1.08f;
        [SerializeField] private float _stanceDownScaleY = 0.85f;
        [SerializeField] private float _stanceUpTiltX = 0f; // Przetestuj w Play np. -6f vs 0f
        [SerializeField] private float _smoothSpeed = 16f;

        [Header("Block (K - Grounded & Wide)")]
        [SerializeField] private float _blockWidthMultiplier = 1.25f;
        [SerializeField] private float _blockDownScaleY = 0.65f;

        [Header("Dodge (Space - Dynamic)")]
        [SerializeField] private float _dodgeSideOffset = 0.75f;
        [SerializeField] private float _dodgeJumpHeight = 0.6f;
        [SerializeField] private float _dodgeDownScaleY = 0.45f;

        [Header("Colors & Flashes")]
        [SerializeField] private Color _idleColor = Color.white;
        [SerializeField] private Color _blockColor = new Color(0.2f, 0.5f, 1f);
        [SerializeField] private Color _dodgeColor = new Color(0.2f, 0.85f, 0.35f);
        [SerializeField] private Color _blockSuccessFlash = Color.white;
        [SerializeField] private Color _dodgeSuccessFlash = Color.yellow;
        [SerializeField] private Color _damageFlash = Color.red;
        [SerializeField] private float _flashDuration = 0.1f;

        private PlayerCombat _playerCombat;
        private Renderer _renderer;
        private Vector3 _initialPosition;
        private Vector3 _initialScale;
        private Quaternion _initialRotation;

        private Vector3 _targetPosition;
        private Vector3 _targetScale;
        private Quaternion _targetRotation;
        private Color _baseColor;

        private AttackDirection _currentDirection = AttackDirection.None;
        private bool _isActionActive;
        private Coroutine _flashRoutine;

        private void Awake()
        {
            _playerCombat = GetComponent<PlayerCombat>();
            _renderer = GetComponent<Renderer>();
            _initialPosition = transform.position;
            _initialScale = transform.localScale;
            _initialRotation = transform.rotation;

            _baseColor = _idleColor;
            ResetTargets();
        }

        private void OnEnable()
        {
            _playerCombat.OnDirectionChanged += HandleDirectionChanged;
            _playerCombat.OnBlockStarted += HandleBlockStarted;
            _playerCombat.OnDodgeStarted += HandleDodgeStarted;
            _playerCombat.OnDefenseEnded += HandleDefenseEnded;
            _playerCombat.OnBlockSucceeded += HandleBlockSucceeded;
            _playerCombat.OnDodgeSucceeded += HandlePerfectDodge;
            _playerCombat.OnDamaged += HandleDamaged;
        }

        private void OnDisable()
        {
            _playerCombat.OnDirectionChanged -= HandleDirectionChanged;
            _playerCombat.OnBlockStarted -= HandleBlockStarted;
            _playerCombat.OnDodgeStarted -= HandleDodgeStarted;
            _playerCombat.OnDefenseEnded -= HandleDefenseEnded;
            _playerCombat.OnBlockSucceeded -= HandleBlockSucceeded;
            _playerCombat.OnDodgeSucceeded -= HandlePerfectDodge;
            _playerCombat.OnDamaged -= HandleDamaged;
        }

        private void Update()
        {
            float step = Time.deltaTime * _smoothSpeed;
            transform.position = Vector3.Lerp(transform.position, _targetPosition, step);
            transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, step);
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, step);
        }

        private void HandleDirectionChanged(AttackDirection direction)
        {
            _currentDirection = direction;
            if (!_isActionActive)
                ApplyStancePose(direction);
        }

        private void HandleBlockStarted(AttackDirection direction)
        {
            _isActionActive = true;
            _baseColor = _blockColor;
            ApplyColor(_baseColor);

            ResetTargets();

            switch (direction)
            {
                case AttackDirection.Up:
                    _targetScale = new Vector3(_initialScale.x * _blockWidthMultiplier, _initialScale.y * 1.05f, _initialScale.z * _blockWidthMultiplier);
                    break;
                case AttackDirection.Down:
                    _targetScale = new Vector3(_initialScale.x * _blockWidthMultiplier, _initialScale.y * _blockDownScaleY, _initialScale.z * _blockWidthMultiplier);
                    break;
                case AttackDirection.Left:
                    _targetPosition = _initialPosition + Vector3.left * _stanceSideOffset;
                    _targetScale = new Vector3(_initialScale.x * _blockWidthMultiplier, _initialScale.y, _initialScale.z * _blockWidthMultiplier);
                    break;
                case AttackDirection.Right:
                    _targetPosition = _initialPosition + Vector3.right * _stanceSideOffset;
                    _targetScale = new Vector3(_initialScale.x * _blockWidthMultiplier, _initialScale.y, _initialScale.z * _blockWidthMultiplier);
                    break;
            }

            // Utrzymanie podstawy kapsuły na podłodze (bazowa wysokość kapsuły = 2)
            _targetPosition.y = _initialPosition.y + (_targetScale.y - _initialScale.y);
        }

        private void HandleDodgeStarted(AttackDirection direction)
        {
            _isActionActive = true;
            _baseColor = _dodgeColor;
            ApplyColor(_baseColor);

            ResetTargets();

            switch (direction)
            {
                case AttackDirection.Up:
                    _targetPosition = _initialPosition + Vector3.up * _dodgeJumpHeight;
                    _targetScale = new Vector3(_initialScale.x * 0.9f, _initialScale.y * 1.1f, _initialScale.z * 0.9f);
                    break;
                case AttackDirection.Down:
                    _targetScale = new Vector3(_initialScale.x * 1.15f, _initialScale.y * _dodgeDownScaleY, _initialScale.z * 1.15f);
                    _targetPosition = _initialPosition - Vector3.up * (_initialScale.y - _targetScale.y);
                    break;
                case AttackDirection.Left:
                    _targetPosition = _initialPosition + Vector3.left * _dodgeSideOffset;
                    break;
                case AttackDirection.Right:
                    _targetPosition = _initialPosition + Vector3.right * _dodgeSideOffset;
                    break;
            }
        }

        private void HandleDefenseEnded()
        {
            _isActionActive = false;
            _baseColor = _idleColor;
            ApplyColor(_baseColor);
            ApplyStancePose(_currentDirection);
        }

        private void HandleBlockSucceeded() => TriggerFlash(_blockSuccessFlash);
        private void HandlePerfectDodge() => TriggerFlash(_dodgeSuccessFlash);
        private void HandleDamaged() => TriggerFlash(_damageFlash);

        private void ApplyStancePose(AttackDirection direction)
        {
            ResetTargets();

            switch (direction)
            {
                case AttackDirection.Up:
                    _targetScale = new Vector3(_initialScale.x, _initialScale.y * _stanceUpScaleY, _initialScale.z);
                    _targetPosition.y = _initialPosition.y + (_targetScale.y - _initialScale.y);
                    _targetRotation = _initialRotation * Quaternion.Euler(_stanceUpTiltX, 0f, 0f);
                    break;
                case AttackDirection.Down:
                    _targetScale = new Vector3(_initialScale.x * 1.08f, _initialScale.y * _stanceDownScaleY, _initialScale.z * 1.08f);
                    _targetPosition.y = _initialPosition.y - (_initialScale.y - _targetScale.y);
                    break;
                case AttackDirection.Left:
                    _targetPosition = _initialPosition + Vector3.left * _stanceSideOffset;
                    break;
                case AttackDirection.Right:
                    _targetPosition = _initialPosition + Vector3.right * _stanceSideOffset;
                    break;
            }
        }

        private void ResetTargets()
        {
            _targetPosition = _initialPosition;
            _targetScale = _initialScale;
            _targetRotation = _initialRotation;
        }

        private void TriggerFlash(Color flashColor)
        {
            if (_flashRoutine != null)
                StopCoroutine(_flashRoutine);

            _flashRoutine = StartCoroutine(FlashRoutine(flashColor));
        }

        private IEnumerator FlashRoutine(Color flashColor)
        {
            ApplyColor(flashColor);
            yield return new WaitForSeconds(_flashDuration);
            ApplyColor(_baseColor);
            _flashRoutine = null;
        }

        private void ApplyColor(Color color)
        {
            _renderer.material.color = color;
        }
    }
}