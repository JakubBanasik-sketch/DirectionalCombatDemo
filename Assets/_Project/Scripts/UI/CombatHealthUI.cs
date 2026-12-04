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
                _playerCombat.OnHealthChanged += UpdatePlayerHealth;

            if (_enemyCombat != null)
                _enemyCombat.OnHealthChanged += UpdateEnemyHealth;
        }

        private void OnDisable()
        {
            if (_playerCombat != null)
                _playerCombat.OnHealthChanged -= UpdatePlayerHealth;

            if (_enemyCombat != null)
                _enemyCombat.OnHealthChanged -= UpdateEnemyHealth;
        }

        private void UpdatePlayerHealth(float current, float max)
        {
            if (_playerHealthSlider != null && max > 0f)
                _playerHealthSlider.value = current / max;
        }

        private void UpdateEnemyHealth(float current, float max)
        {
            if (_enemyHealthSlider != null && max > 0f)
                _enemyHealthSlider.value = current / max;
        }
    }
}