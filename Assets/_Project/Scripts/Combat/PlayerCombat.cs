using System;
using System.Collections;
using UnityEngine;
using DirectionalCombat.Core;
using DirectionalCombat.Input;

namespace DirectionalCombat.Combat
{
    public class PlayerCombat : MonoBehaviour, IDamageable
    {
        private enum DefenseType { None, Block, Dodge }

        [Header("References")]
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private EnemyCombat _enemyCombat;

        [Header("Health")]
        [SerializeField] private float _maxHealth = 100f;

        [Header("Defense Timings (seconds)")]
        [SerializeField] private float _blockDuration = 0.45f;
        [SerializeField] private float _dodgeDuration = 0.25f;
        [SerializeField] private float _directionDeadzone = 0.2f;

        [Header("Attack & Sweet Spot")]
        [SerializeField] private float _baseDamage = 10f;
        [SerializeField] private float _criticalDamage = 30f;
        [SerializeField, Range(0f, 1f)] private float _sweetSpotMin = 0.55f;
        [SerializeField, Range(0f, 1f)] private float _sweetSpotMax = 0.80f;

        public event Action<AttackDirection> OnBlockStarted;
        public event Action<AttackDirection> OnDodgeStarted;
        public event Action OnDefenseEnded;
        public event Action OnDodgeSucceeded;
        public event Action<float, float> OnHealthChanged;
        public event Action<AttackDirection> OnDirectionChanged;
        public event Action OnBlockSucceeded;
        public event Action OnDamaged;
        public event Action OnDefeated;
        public event Action<bool> OnAttackLanded; // true = Sweet Spot (krytyk)


        public float SweetSpotMin => _sweetSpotMin;
        public float SweetSpotMax => _sweetSpotMax;
        public bool IsDead => _currentHealth <= 0f;
        private bool _isCombatActive = true;
        private float _currentHealth;
        private DefenseType _activeDefense = DefenseType.None;
        private AttackDirection _activeDefenseDirection = AttackDirection.None;
        private AttackDirection _lastInputDirection = AttackDirection.None;
        private Coroutine _defenseRoutine;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        private void OnEnable()
        {
            if (_inputReader != null)
            {
                _inputReader.OnAttackPerformed += HandleAttack;
                _inputReader.OnBlockPerformed += HandleBlock;
                _inputReader.OnDodgePerformed += HandleDodge;
                _inputReader.OnDirectionChanged += HandleDirectionInput;
            }

            if (_enemyCombat != null)
            {
                _enemyCombat.OnAttackStrike += HandleEnemyStrike;
            }
        }

        private void OnDisable()
        {
            if (_inputReader != null)
            {
                _inputReader.OnAttackPerformed -= HandleAttack;
                _inputReader.OnBlockPerformed -= HandleBlock;
                _inputReader.OnDodgePerformed -= HandleDodge;
                _inputReader.OnDirectionChanged -= HandleDirectionInput;
            }

            if (_enemyCombat != null)
            {
                _enemyCombat.OnAttackStrike -= HandleEnemyStrike;
            }
        }

        public void TakeDamage(float amount)
        {
            if (!_isCombatActive || IsDead) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            OnDamaged?.Invoke();
            Debug.Log($"[Player] Otrzymano {amount} obrażeń! HP: {_currentHealth}/{_maxHealth}");

            if (IsDead)
            {
                StopCombat();
                OnDefeated?.Invoke();
                Debug.Log("[Player] Pokonany!");
            }
        }

        private void HandleBlock()
        {
            if (!_isCombatActive || IsDead) return;
            if (_activeDefense != DefenseType.None) return;

            AttackDirection dir = GetCurrentInputDirection();
            if (dir == AttackDirection.None) return;

            _defenseRoutine = StartCoroutine(DefenseRoutine(DefenseType.Block, dir, _blockDuration));
        }

        private void HandleDodge()
        {
            if (!_isCombatActive || IsDead) return;
            if (_activeDefense != DefenseType.None) return;

            AttackDirection dir = GetCurrentInputDirection();
            if (dir == AttackDirection.None) return;

            _defenseRoutine = StartCoroutine(DefenseRoutine(DefenseType.Dodge, dir, _dodgeDuration));
        }

        private IEnumerator DefenseRoutine(DefenseType type, AttackDirection direction, float duration)
        {
            _activeDefense = type;
            _activeDefenseDirection = direction;

            if (type == DefenseType.Block)
                OnBlockStarted?.Invoke(direction);
            else
                OnDodgeStarted?.Invoke(direction);

            yield return new WaitForSeconds(duration);

            _activeDefense = DefenseType.None;
            _activeDefenseDirection = AttackDirection.None;
            OnDefenseEnded?.Invoke();
        }

        private void HandleEnemyStrike(AttackDirection incomingDirection)
        {
            if (!_isCombatActive || IsDead) return;
            if (_activeDefense == DefenseType.Block && _activeDefenseDirection == incomingDirection)
            {
                Debug.Log($"[Player] ZABLOKOWANO cios z kierunku: {incomingDirection}!");
                OnBlockSucceeded?.Invoke();
                return;
            }

            if (_activeDefense == DefenseType.Dodge && _activeDefenseDirection == incomingDirection)
            {
                Debug.Log($"[Player] PERFEKCYJNY UNIK ({incomingDirection})!");
                OnDodgeSucceeded?.Invoke();
                return;
            }

            TakeDamage(15f);
        }

        private void HandleAttack()
        {
            if (!_isCombatActive || IsDead) return;
            if (_enemyCombat == null || !_enemyCombat.IsVulnerable)
            {
                Debug.Log("[Player] Atak pudło — wróg nie jest odsłonięty.");
                return;
            }

            float progress = _enemyCombat.VulnerableProgress;
            bool isSweetSpot = progress >= _sweetSpotMin && progress <= _sweetSpotMax;
            float damage = isSweetSpot ? _criticalDamage : _baseDamage;

            Debug.Log(isSweetSpot
                ? $"[Player] KRYTYK (Sweet Spot: {progress:F2})! Zadano {damage} obrażeń."
                : $"[Player] Zwykły cios ({progress:F2}). Zadano {damage} obrażeń.");

            _enemyCombat.TakeDamage(damage);
            OnAttackLanded?.Invoke(isSweetSpot);
        }


        private void HandleDirectionInput(Vector2 input)
        {
            if (!_isCombatActive || IsDead) return;
            AttackDirection currentDir = ParseDirection(input);
            if (currentDir == _lastInputDirection) return;

            _lastInputDirection = currentDir;
            OnDirectionChanged?.Invoke(currentDir);
        }
        private AttackDirection GetCurrentInputDirection()
        {
            return ParseDirection(_inputReader.CurrentDirection);
        }

        private AttackDirection ParseDirection(Vector2 input)
        {
            if (input.magnitude < _directionDeadzone)
                return AttackDirection.None;

            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
                return input.x > 0 ? AttackDirection.Right : AttackDirection.Left;

            return input.y > 0 ? AttackDirection.Up : AttackDirection.Down;
        }
        public void StopCombat()
        {
            _isCombatActive = false;

            if (_defenseRoutine != null)
            {
                StopCoroutine(_defenseRoutine);
                _defenseRoutine = null;
            }

            _activeDefense = DefenseType.None;
            _activeDefenseDirection = AttackDirection.None;
        }
    }
}