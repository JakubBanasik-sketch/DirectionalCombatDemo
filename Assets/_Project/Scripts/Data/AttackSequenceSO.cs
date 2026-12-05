using System.Collections.Generic;
using UnityEngine;
using DirectionalCombat.Core;

namespace DirectionalCombat.Data
{
    [CreateAssetMenu(fileName = "NewAttackSequence", menuName = "DirectionalCombat/Attack Sequence")]
    public class AttackSequenceSO : ScriptableObject
    {
        [Header("Sequence")]
        [SerializeField]
        private AttackDirection[] _attacks =
        {
            AttackDirection.Up,
            AttackDirection.Down,
            AttackDirection.Right,
            AttackDirection.Left
        };

        [Header("Damage")]
        [SerializeField, Min(0f)] private float _damage = 15f;

        public float Damage => _damage;

        [Header("Timings (seconds)")]
        [SerializeField, Min(0.1f)] private float _telegraphDuration = 0.6f;
        [SerializeField, Min(0f)] private float _delayBetweenAttacks = 0.4f;
        [SerializeField, Min(0.1f)] private float _vulnerableWindowDuration = 1.5f;
        [SerializeField, Min(0f)] private float _postVulnerableDelay = 0.5f;

        public IReadOnlyList<AttackDirection> Attacks => _attacks;
        public float TelegraphDuration => _telegraphDuration;
        public float DelayBetweenAttacks => _delayBetweenAttacks;
        public float VulnerableWindowDuration => _vulnerableWindowDuration;
        public float PostVulnerableDelay => _postVulnerableDelay;
    }
}