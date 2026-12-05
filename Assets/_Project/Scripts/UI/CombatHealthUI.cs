using UnityEngine;
using UnityEngine.UI;
using DirectionalCombat.Combat;

namespace DirectionalCombat.UI
{
    public class CombatHealthUI : MonoBehaviour
    {
        [Header("Combat References")]
        [SerializeField] private PlayerCombat _playerCombat;
        [SerializeField] private EnemyCombat _enemyCombat;

        [Header("UI Sliders")]
        [SerializeField] private Slider _playerHealthSlider;
        [SerializeField] private Slider _enemyHealthSlider;

        private void OnEnable()
        {
            if (_playerCombat != null)
                _playerCombat.OnHealthChanged += HandlePlayerHealthChanged;

            if (_enemyCombat != null)
                _enemyCombat.OnHealthChanged += HandleEnemyHealthChanged;
        }

        private void OnDisable()
        {
            if (_playerCombat != null)
                _playerCombat.OnHealthChanged -= HandlePlayerHealthChanged;

            if (_enemyCombat != null)
                _enemyCombat.OnHealthChanged -= HandleEnemyHealthChanged;
        }

        private void HandlePlayerHealthChanged(float current, float max)
        {
            if (_playerHealthSlider != null && max > 0f)
                _playerHealthSlider.value = current / max;
        }

        private void HandleEnemyHealthChanged(float current, float max)
        {
            if (_enemyHealthSlider != null && max > 0f)
                _enemyHealthSlider.value = current / max;
        }
    }
}