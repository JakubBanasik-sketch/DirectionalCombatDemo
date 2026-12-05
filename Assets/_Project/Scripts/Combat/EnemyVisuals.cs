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
        [SerializeField, Range(0.2f, 0.6f)] private float _poseSnapRatio = 0.35f;
        [SerializeField] private float _flashDuration = 0.22f;
        [SerializeField] private float _chargeShakeIntensity = 0.04f;
        [SerializeField] private float _flashScalePunch = 1.18f;
        [SerializeField] private float _strikeLungeDistance = 0.9f;
        [SerializeField] private float _strikeDuration = 0.12f;
        [SerializeField, Range(0.3f, 0.8f)] private float _crouchScaleY = 0.55f;

        [Header("Colors")]
        [SerializeField] private Color _idleColor = Color.white;
        [SerializeField] private Color _windUpColor = new Color(0.95f, 0.25f, 0.15f);
        [SerializeField] private Color _flashColor = Color.yellow;
        [SerializeField] private Color _strikeColor = Color.red;
        [SerializeField] private Color _vulnerableColor = Color.cyan;
        [SerializeField] private Color _defeatedColor = Color.black;

        private Renderer _renderer;
        private Vector3 _initialPosition;
        private Vector3 _initialScale;
        private Coroutine _visualRoutine;

        private void Awake()
        {
            if (_enemyCombat == null)
                _enemyCombat = GetComponent<EnemyCombat>();

            _renderer = GetComponent<Renderer>();
            _initialPosition = transform.position;
            _initialScale = transform.localScale;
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
            // Stałe okno reakcji (Flash), zabezpieczone na wypadek bardzo krótkich ataków
            float flashTime = Mathf.Min(_flashDuration, totalDuration * 0.45f);
            float windUpTime = totalDuration - flashTime;
            float snapTime = windUpTime * _poseSnapRatio;
            float holdTime = windUpTime - snapTime;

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

            // Faza 1a: Szybkie wejście w pozę kierunkową
            float elapsed = 0f;
            while (elapsed < snapTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / snapTime));
                transform.position = Vector3.Lerp(_initialPosition, apexPosition, t);
                transform.localScale = Vector3.Lerp(_initialScale, targetScale, t);
                _renderer.material.color = Color.Lerp(_idleColor, _windUpColor, t * 0.4f);
                yield return null;
            }

            // Faza 1b: Zatrzymanie w napięciu (narastający kolor + drżenie)
            elapsed = 0f;
            while (elapsed < holdTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / holdTime);

                Vector3 shake = Random.insideUnitSphere * (_chargeShakeIntensity * t);
                transform.position = apexPosition + shake;
                transform.localScale = targetScale;
                _renderer.material.color = Color.Lerp(_idleColor, _windUpColor, 0.4f + t * 0.6f);
                yield return null;
            }

            // Faza 2: FLASH
            transform.position = apexPosition;
            _renderer.material.color = _flashColor;
            Vector3 punchedScale = targetScale * _flashScalePunch;

            elapsed = 0f;
            while (elapsed < flashTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / flashTime);
                transform.localScale = Vector3.Lerp(punchedScale, targetScale, t);
                yield return null;
            }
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