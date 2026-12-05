using UnityEngine;
using DirectionalCombat.Combat;
using DirectionalCombat.Core;

namespace DirectionalCombat.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class CombatAudioController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerCombat _playerCombat;
        [SerializeField] private EnemyCombat _enemyCombat;

        [Header("Combat Clips")]
        [SerializeField] private AudioClip _telegraphClip;
        [SerializeField] private AudioClip _blockSuccessClip;
        [SerializeField] private AudioClip _dodgeSuccessClip;
        [SerializeField] private AudioClip _playerDamagedClip;
        [SerializeField] private AudioClip _enemyHitNormalClip;
        [SerializeField] private AudioClip _enemyHitCriticalClip;

        [Header("Match End Clips")]
        [SerializeField] private AudioClip _victoryClip;
        [SerializeField] private AudioClip _defeatClip;

        [Header("Settings")]
        [SerializeField, Range(0f, 1f)] private float _volume = 0.8f;
        [SerializeField, Range(0f, 0.2f)] private float _pitchVariance = 0.06f;

        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        private void OnEnable()
        {
            if (_playerCombat != null)
            {
                _playerCombat.OnBlockSucceeded += HandleBlockSucceeded;
                _playerCombat.OnDodgeSucceeded += HandleDodgeSucceeded;
                _playerCombat.OnDamaged += HandlePlayerDamaged;
                _playerCombat.OnAttackLanded += HandleAttackLanded;
                _playerCombat.OnDefeated += HandleDefeat;
            }

            if (_enemyCombat != null)
            {
                _enemyCombat.OnAttackTelegraphed += HandleAttackTelegraphed;
                _enemyCombat.OnDefeated += HandleVictory;
            }
        }

        private void OnDisable()
        {
            if (_playerCombat != null)
            {
                _playerCombat.OnBlockSucceeded -= HandleBlockSucceeded;
                _playerCombat.OnDodgeSucceeded -= HandleDodgeSucceeded;
                _playerCombat.OnDamaged -= HandlePlayerDamaged;
                _playerCombat.OnAttackLanded -= HandleAttackLanded;
                _playerCombat.OnDefeated -= HandleDefeat;
            }

            if (_enemyCombat != null)
            {
                _enemyCombat.OnAttackTelegraphed -= HandleAttackTelegraphed;
                _enemyCombat.OnDefeated -= HandleVictory;
            }
        }

        private void HandleAttackTelegraphed(AttackDirection _, float __) => PlayClip(_telegraphClip);
        private void HandleBlockSucceeded() => PlayClip(_blockSuccessClip);
        private void HandleDodgeSucceeded() => PlayClip(_dodgeSuccessClip);
        private void HandlePlayerDamaged() => PlayClip(_playerDamagedClip);
        private void HandleAttackLanded(bool isCritical) => PlayClip(isCritical ? _enemyHitCriticalClip : _enemyHitNormalClip);
        private void HandleVictory() => PlayClip(_victoryClip, randomizePitch: false);
        private void HandleDefeat() => PlayClip(_defeatClip, randomizePitch: false);

        private void PlayClip(AudioClip clip, bool randomizePitch = true)
        {
            if (clip == null) return;

            _audioSource.pitch = randomizePitch
                ? 1f + Random.Range(-_pitchVariance, _pitchVariance)
                : 1f;

            _audioSource.PlayOneShot(clip, _volume);
        }
    }
}