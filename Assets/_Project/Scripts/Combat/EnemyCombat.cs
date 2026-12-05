using System;
using System.Collections;
using UnityEngine;
using DirectionalCombat.Core;
using DirectionalCombat.Data;

namespace DirectionalCombat.Combat
{
    [Serializable]
    public struct WeightedAttackSequence
    {
        public AttackSequenceSO Sequence;
        [Min(0.01f)] public float Weight;
    }

    public class EnemyCombat : MonoBehaviour, IDamageable
    {
        [Header("Data")]
        [SerializeField] private WeightedAttackSequence[] _attackSequences;
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField, Min(0f)] private float _initialStartDelay = 1.5f;
        [SerializeField] private bool _autoStartOnPlay = false;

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
            if (_autoStartOnPlay)
            {
                StartCombat();
            }
        }

        public void StartCombat()
        {
            if (_combatLoop != null || IsDead) return;

            if (!HasValidSequences())
            {
                Debug.LogError("Brak przypisanych sekwencji AttackSequenceSO na wrogu!", this);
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
            if (_initialStartDelay > 0f)
            {
                yield return new WaitForSeconds(_initialStartDelay);
            }
            while (!IsDead)
            {
                AttackSequenceSO currentSequence = SelectNextSequence();

                // 1. Sekwencja ataków z wylosowanego ScriptableObject
                foreach (AttackDirection direction in currentSequence.Attacks)
                {
                    Debug.Log($"[Enemy] Sygnalizacja ataku: {direction}");
                    OnAttackTelegraphed?.Invoke(direction, currentSequence.TelegraphDuration);
                    yield return new WaitForSeconds(currentSequence.TelegraphDuration);

                    Debug.Log($"[Enemy] UDERZENIE: {direction}!");
                    OnAttackStrike?.Invoke(direction);
                    yield return new WaitForSeconds(currentSequence.DelayBetweenAttacks);
                }

                // 2. Okno podatności (Sweet Spot dla gracza)
                yield return StartCoroutine(VulnerableWindowRoutine(currentSequence.VulnerableWindowDuration));

                // 3. Opcjonalne okienko oddechu przed kolejną sekwencją
                if (!IsDead && currentSequence.PostVulnerableDelay > 0f)
                {
                    yield return new WaitForSeconds(currentSequence.PostVulnerableDelay);
                }
            }
        }

        private IEnumerator VulnerableWindowRoutine(float duration)
        {
            IsVulnerable = true;
            VulnerableProgress = 0f;
            OnVulnerableStarted?.Invoke();
            Debug.Log("[Enemy] ODSŁONIĘTY! Okno na atak otwarte.");

            float elapsed = 0f;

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

        private bool HasValidSequences()
        {
            if (_attackSequences == null || _attackSequences.Length == 0) return false;

            foreach (WeightedAttackSequence entry in _attackSequences)
            {
                if (entry.Sequence != null && entry.Weight > 0f) return true;
            }

            return false;
        }

        private AttackSequenceSO SelectNextSequence()
        {
            float totalWeight = 0f;
            foreach (WeightedAttackSequence entry in _attackSequences)
            {
                if (entry.Sequence != null && entry.Weight > 0f)
                    totalWeight += entry.Weight;
            }

            float roll = UnityEngine.Random.Range(0f, totalWeight);
            float cumulative = 0f;

            foreach (WeightedAttackSequence entry in _attackSequences)
            {
                if (entry.Sequence == null || entry.Weight <= 0f) continue;

                cumulative += entry.Weight;
                if (roll <= cumulative)
                    return entry.Sequence;
            }

            // Zabezpieczenie na wypadek błędu zaokrąglenia float
            for (int i = _attackSequences.Length - 1; i >= 0; i--)
            {
                if (_attackSequences[i].Sequence != null && _attackSequences[i].Weight > 0f)
                    return _attackSequences[i].Sequence;
            }

            return null;
        }
        public void StopCombat()
        {
            if (_combatLoop != null)
            {
                StopCoroutine(_combatLoop);
                _combatLoop = null;
            }

            if (IsVulnerable)
            {
                IsVulnerable = false;
                VulnerableProgress = 0f;
                OnVulnerableEnded?.Invoke();
            }
        }
    }
}