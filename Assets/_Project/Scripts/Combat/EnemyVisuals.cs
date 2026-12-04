using System.Collections;
using UnityEngine;
using DirectionalCombat.Core;

namespace DirectionalCombat.Combat
{
    [RequireComponent(typeof(Renderer))]
    public class EnemyVisuals : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EnemyCombat _enemyCombat;

        [Header("Telegraph & Strike Motion")]
        [SerializeField] private float _windUpDistance = 0.65f;
        [SerializeField] private float _windUpPullback = 0.25f;
        [SerializeField, Range(0.5f, 0.9f)] private float _windUpRatio = 0.78f;
        [SerializeField] private float _strikeLungeDistance = 0.9f;
        [SerializeField] private float _strikeDuration = 0.12f;
        [SerializeField, Range(0.3f, 0.8f)] private float _crouchScaleY = 0.55f;
        private Vector3 _initialScale;

        [Header("Colors")]
        [SerializeField] private Color _idleColor = Color.white;
        [SerializeField] private Color _windUpColor = new Color(0.9f, 0.25f, 0.2f);
        [SerializeField] private Color _flashColor = Color.yellow;
        [SerializeField] private Color _strikeColor = Color.red;
        [SerializeField] private Color _vulnerableColor = Color.cyan;
        [SerializeField] private Color _defeatedColor = Color.black;

        private Renderer _renderer;
        private Vector3 _initialPosition;
        private Coroutine _visualRoutine;

        private void Awake()
        {
            if (_enemyCombat == null)
                _enemyCombat = GetComponent<EnemyCombat>();
            _initialScale = transform.localScale;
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

        private void HandleTelegraph(AttackDirection direction, float duration)
        {
            StopVisualRoutine();
            _visualRoutine = StartCoroutine(TelegraphRoutine(direction, duration));
        }

        private void HandleStrike(AttackDirection direction)
        {
            StopVisualRoutine();
            _visualRoutine = StartCoroutine(StrikeRoutine());
        }

        private void HandleVulnerableStarted()
        {
            StopVisualRoutine();
            ResetTransform();
            _renderer.material.color = _vulnerableColor;
        }

        private void HandleVulnerableEnded()
        {
            StopVisualRoutine();
            ResetTransform();   
            _renderer.material.color = _idleColor;
        }

        private void HandleDefeated()
        {
            StopVisualRoutine();
            ResetTransform();
            _renderer.material.color = _defeatedColor;
        }

        private IEnumerator TelegraphRoutine(AttackDirection direction, float totalDuration)
        {
            float windUpTime = totalDuration * _windUpRatio;
            float flashTime = totalDuration - windUpTime;

            Vector3 targetScale = _initialScale;
            Vector3 apexPosition;

            if (direction == AttackDirection.Down)
            {
                targetScale = new Vector3(_initialScale.x * 1.15f, _initialScale.y * _crouchScaleY, _initialScale.z * 1.15f);
                float heightDrop = _initialScale.y - targetScale.y;
                apexPosition = _initialPosition + Vector3.down * heightDrop + Vector3.forward * _windUpPullback;
            }
            else
            {
                apexPosition = _initialPosition
                    + GetOffsetForDirection(direction) * _windUpDistance
                    + Vector3.forward * _windUpPullback;
            }

            _renderer.material.color = _windUpColor;

            float elapsed = 0f;
            while (elapsed < windUpTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / windUpTime));
                transform.position = Vector3.Lerp(_initialPosition, apexPosition, t);
                transform.localScale = Vector3.Lerp(_initialScale, targetScale, t);
                yield return null;
            }

            transform.position = apexPosition;
            transform.localScale = targetScale;
            _renderer.material.color = _flashColor;
            yield return new WaitForSeconds(flashTime);
        }

        private IEnumerator StrikeRoutine()
        {
            // Faza 3: Błyskawiczny wypad w stronę gracza (oś -Z) w klatce obrażeń
            _renderer.material.color = _strikeColor;
            transform.localScale = _initialScale;
            transform.position = _initialPosition + Vector3.back * _strikeLungeDistance;

            yield return new WaitForSeconds(_strikeDuration);

            ResetTransform();
            _renderer.material.color = _idleColor;
        }

        private void StopVisualRoutine()
        {
            if (_visualRoutine != null)
            {
                StopCoroutine(_visualRoutine);
                _visualRoutine = null;
            }
        }
        private void ResetTransform()
        {
            transform.position = _initialPosition;
            transform.localScale = _initialScale;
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