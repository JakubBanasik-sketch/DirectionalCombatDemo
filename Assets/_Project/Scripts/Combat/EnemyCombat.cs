using System;
using System.Collections;
using UnityEngine;
using DirectionalCombat.Core;
using DirectionalCombat.Data;

namespace DirectionalCombat.Combat
{
    public class EnemyCombat : MonoBehaviour, IDamageable
    {
        [Header("Data")]
        [SerializeField] private AttackSequenceSO _attackSequence;
        [SerializeField] private float _maxHealth = 100f;

        public event Action<AttackDirection, float> OnAttackTelegraphed;
        public event Action<AttackDirection> OnAttackStrike;
        public event Action OnVulnerableStarted;
        public event Action OnVulnerableEnded;
        public event Action<float, float> OnHealthChanged;
        public event Action OnDefeated;

        public bool IsVulnerable { get; private set; }
        public float VulnerableProgress { get; private set; }
        public bool IsDead => _currentHealth <= 0f;
        private float _currentHealth;
        private Coroutine _combatLoop;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        private void Start()
        {
            if (_attackSequence == null)
            {
                Debug.LogError("Brak przypisanego AttackSequenceSO na wrogu!", this);
                return;
            }

            _combatLoop = StartCoroutine(CombatLoopRoutine());
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || !IsVulnerable) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

            // Jedna szansa na atak w oknie precyzji — po ciosie okno natychmiast się zamyka
            IsVulnerable = false;

            if (IsDead)
            {
                if (_combatLoop != null) StopCoroutine(_combatLoop);
                OnDefeated?.Invoke();
                Debug.Log("[Enemy] Pokonany!");
            }
        }

        private IEnumerator CombatLoopRoutine()
        {
            while (!IsDead)
            {
                // 1. Sekwencja 3 ataków z ScriptableObject
                foreach (AttackDirection direction in _attackSequence.Attacks)
                {
                    Debug.Log($"[Enemy] Sygnalizacja ataku: {direction}");
                    OnAttackTelegraphed?.Invoke(direction, _attackSequence.TelegraphDuration);
                    yield return new WaitForSeconds(_attackSequence.TelegraphDuration);

                    Debug.Log($"[Enemy] UDERZENIE: {direction}!");
                    OnAttackStrike?.Invoke(direction);
                    yield return new WaitForSeconds(_attackSequence.DelayBetweenAttacks);
                }

                // 2. Okno podatności (Sweet Spot dla gracza)
                yield return StartCoroutine(VulnerableWindowRoutine());
            }
        }

        private IEnumerator VulnerableWindowRoutine()
        {
            IsVulnerable = true;
            VulnerableProgress = 0f;
            OnVulnerableStarted?.Invoke();
            Debug.Log("[Enemy] ODSŁONIĘTY! Okno na atak otwarte.");

            float elapsed = 0f;
            float duration = _attackSequence.VulnerableWindowDuration;

            while (elapsed < duration && IsVulnerable)
            {
                elapsed += Time.deltaTime;
                VulnerableProgress = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }

            IsVulnerable = false;
            VulnerableProgress = 0f;
            OnVulnerableEnded?.Invoke();
            Debug.Log("[Enemy] Okno na atak zamknięte.");
        }
    }
}