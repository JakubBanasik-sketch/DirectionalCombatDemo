using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DirectionalCombat.Combat;

namespace DirectionalCombat.UI
{
    public class MatchEndUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerCombat _playerCombat;
        [SerializeField] private EnemyCombat _enemyCombat;

        [Header("UI Elements")]
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private Button _restartButton;

        [Header("Display Settings")]
        [SerializeField] private string _victoryMessage = "VICTORY";
        [SerializeField] private string _defeatMessage = "DEFEAT";
        [SerializeField] private Color _victoryColor = Color.green;
        [SerializeField] private Color _defeatColor = Color.red;

        private bool _isMatchEnded;

        private void Awake()
        {
            if (_panel != null)
                _panel.SetActive(false);

            if (_restartButton != null)
                _restartButton.onClick.AddListener(RestartMatch);
        }

        private void OnEnable()
        {
            if (_enemyCombat != null)
                _enemyCombat.OnDefeated += HandleVictory;

            if (_playerCombat != null)
                _playerCombat.OnDefeated += HandleDefeat;
        }

        private void OnDisable()
        {
            if (_enemyCombat != null)
                _enemyCombat.OnDefeated -= HandleVictory;

            if (_playerCombat != null)
                _playerCombat.OnDefeated -= HandleDefeat;
        }

        private void OnDestroy()
        {
            if (_restartButton != null)
                _restartButton.onClick.RemoveListener(RestartMatch);
        }

        private void HandleVictory()
        {
            ShowEndScreen(_victoryMessage, _victoryColor);
        }

        private void HandleDefeat()
        {
            ShowEndScreen(_defeatMessage, _defeatColor);
        }

        private void ShowEndScreen(string message, Color color)
        {
            if (_isMatchEnded) return;
            _isMatchEnded = true;

            _enemyCombat?.StopCombat();
            _playerCombat?.StopCombat();

            if (_resultText != null)
            {
                _resultText.text = message;
                _resultText.color = color;
            }

            if (_panel != null)
                _panel.SetActive(true);

            // Allows confirming restart with a gamepad without a mouse
            if (_restartButton != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_restartButton.gameObject);
        }

        public static void RestartMatch()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}