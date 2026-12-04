using UnityEngine;
using DirectionalCombat.Core;

namespace DirectionalCombat.Combat
{
    [RequireComponent(typeof(Renderer))]
    public class EnemyVisuals : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EnemyCombat _enemyCombat;

        [Header("Telegraph Movement")]
        [SerializeField] private float _telegraphOffset = 0.6f;

        [Header("Colors")]
        [SerializeField] private Color _idleColor = Color.white;
        [SerializeField] private Color _telegraphColor = Color.red;
        [SerializeField] private Color _vulnerableColor = Color.yellow;
        [SerializeField] private Color _defeatedColor = Color.black;

        private Renderer _renderer;
        private Vector3 _initialPosition;

        private void Awake()
        {
            // Jeśli nie podpiąłeś wroga w Inspektorze, spróbuje go znaleźć na tym samym obiekcie
            if (_enemyCombat == null)
                _enemyCombat = GetComponent<EnemyCombat>();

            _renderer = GetComponent<Renderer>();
            _initialPosition = transform.position;
        }

        private void OnEnable()
        {
            if (_enemyCombat == null) return;

            _enemyCombat.OnAttackTelegraphed += HandleTelegraph;
            _enemyCombat.OnAttackStrike += HandleStrike;
            _enemyCombat.OnVulnerableStarted += HandleVulnerableStarted;
            _enemyCombat.OnVulnerableEnded += HandleVulnerableEnded;
            _enemyCombat.OnDefeated += HandleDefeated;
        }

        private void OnDisable()
        {
            if (_enemyCombat == null) return;

            _enemyCombat.OnAttackTelegraphed -= HandleTelegraph;
            _enemyCombat.OnAttackStrike -= HandleStrike;
            _enemyCombat.OnVulnerableStarted -= HandleVulnerableStarted;
            _enemyCombat.OnVulnerableEnded -= HandleVulnerableEnded;
            _enemyCombat.OnDefeated -= HandleDefeated;
        }

        private void HandleTelegraph(AttackDirection direction)
        {
            _renderer.material.color = _telegraphColor;
            transform.position = _initialPosition + GetOffsetForDirection(direction) * _telegraphOffset;
        }

        private void HandleStrike(AttackDirection direction)
        {
            _renderer.material.color = _idleColor;
            transform.position = _initialPosition;
        }

        private void HandleVulnerableStarted()
        {
            _renderer.material.color = _vulnerableColor;
            transform.position = _initialPosition;
        }

        private void HandleVulnerableEnded()
        {
            _renderer.material.color = _idleColor;
        }

        private void HandleDefeated()
        {
            _renderer.material.color = _defeatedColor;
            transform.position = _initialPosition;
        }

        private Vector3 GetOffsetForDirection(AttackDirection direction)
        {
            return direction switch
            {
                AttackDirection.Up => Vector3.up,
                AttackDirection.Down => Vector3.down,
                AttackDirection.Left => Vector3.left,
                AttackDirection.Right => Vector3.right,
                _ => Vector3.zero
            };
        }
    }
}