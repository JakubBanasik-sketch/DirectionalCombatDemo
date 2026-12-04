using UnityEngine;
using UnityEngine.UI;
using DirectionalCombat.Combat;

namespace DirectionalCombat.UI
{
    public class SweetSpotUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EnemyCombat _enemyCombat;
        [SerializeField] private PlayerCombat _playerCombat;
        [SerializeField] private GameObject _barContainer;
        [SerializeField] private Slider _progressSlider;
        [SerializeField] private RectTransform _sweetSpotZone;

        private bool _isTracking;

        private void Awake()
        {
            if (_playerCombat != null && _sweetSpotZone != null)
            {
                _sweetSpotZone.anchorMin = new Vector2(_playerCombat.SweetSpotMin, 0f);
                _sweetSpotZone.anchorMax = new Vector2(_playerCombat.SweetSpotMax, 1f);
                _sweetSpotZone.offsetMin = Vector2.zero;
                _sweetSpotZone.offsetMax = Vector2.zero;
            }

            if (_barContainer != null)
                _barContainer.SetActive(false);
        }

        private void OnEnable()
        {
            if (_enemyCombat == null) return;

            _enemyCombat.OnVulnerableStarted += HandleVulnerableStarted;
            _enemyCombat.OnVulnerableEnded += HandleVulnerableEnded;
        }

        private void OnDisable()
        {
            if (_enemyCombat == null) return;

            _enemyCombat.OnVulnerableStarted -= HandleVulnerableStarted;
            _enemyCombat.OnVulnerableEnded -= HandleVulnerableEnded;
        }

        private void Update()
        {
            if (!_isTracking || _enemyCombat == null) return;

            _progressSlider.value = _enemyCombat.VulnerableProgress;
        }

        private void HandleVulnerableStarted()
        {
            _isTracking = true;
            _progressSlider.value = 0f;
            _barContainer.SetActive(true);
        }

        private void HandleVulnerableEnded()
        {
            _isTracking = false;
            _barContainer.SetActive(false);
        }
    }
}