using UnityEngine;
using DirectionalCombat.Core;

namespace DirectionalCombat.Combat
{
    [RequireComponent(typeof(PlayerCombat), typeof(Renderer))]
    public class PlayerVisuals : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveDistance = 0.7f;
        [SerializeField] private float _moveSpeed = 12f;

        [Header("Colors")]
        [SerializeField] private Color _idleColor = Color.white;
        [SerializeField] private Color _blockColor = Color.blue;
        [SerializeField] private Color _dodgeColor = Color.green;

        private PlayerCombat _playerCombat;
        private Renderer _renderer;
        private Vector3 _initialPosition;
        private Vector3 _targetPosition;

        private void Awake()
        {
            _playerCombat = GetComponent<PlayerCombat>();
            _renderer = GetComponent<Renderer>();
            _initialPosition = transform.position;
            _targetPosition = _initialPosition;
        }

        private void OnEnable()
        {
            _playerCombat.OnBlockStarted += HandleBlockStarted;
            _playerCombat.OnDodgeStarted += HandleDodgeStarted;
            _playerCombat.OnDefenseEnded += HandleDefenseEnded;
        }

        private void OnDisable()
        {
            _playerCombat.OnBlockStarted -= HandleBlockStarted;
            _playerCombat.OnDodgeStarted -= HandleDodgeStarted;
            _playerCombat.OnDefenseEnded -= HandleDefenseEnded;
        }

        private void Update()
        {
            // Gładkie przesuwanie sześcianu w stronę pozycji docelowej
            transform.position = Vector3.Lerp(transform.position, _targetPosition, Time.deltaTime * _moveSpeed);
        }

        private void HandleBlockStarted(AttackDirection direction)
        {
            _renderer.material.color = _blockColor;
            _targetPosition = _initialPosition + GetMoveOffset(direction) * _moveDistance;
        }

        private void HandleDodgeStarted(AttackDirection direction)
        {
            _renderer.material.color = _dodgeColor;
            _targetPosition = _initialPosition + GetMoveOffset(direction) * _moveDistance;
        }

        private void HandleDefenseEnded()
        {
            _renderer.material.color = _idleColor;
            _targetPosition = _initialPosition;
        }

        private Vector3 GetMoveOffset(AttackDirection direction)
        {
            return direction switch
            {
                AttackDirection.Up => Vector3.forward,
                AttackDirection.Down => Vector3.back,
                AttackDirection.Left => Vector3.left,
                AttackDirection.Right => Vector3.right,
                _ => Vector3.zero
            };
        }
    }
}