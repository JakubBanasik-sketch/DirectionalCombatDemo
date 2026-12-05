using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DirectionalCombat.Combat;
using DirectionalCombat.Core;

namespace DirectionalCombat.UI
{
    public class CombatTutorialController : MonoBehaviour
    {
        private static bool _tutorialCompleted;

        [Header("References")]
        [SerializeField] private PlayerCombat _playerCombat;
        [SerializeField] private EnemyCombat _enemyCombat;

        [Header("UI Elements")]
        [SerializeField] private GameObject _tutorialPanel;
        [SerializeField] private TMP_Text _checklistText;
        [SerializeField] private Button _skipButton;

        private readonly HashSet<AttackDirection> _testedDirections = new();
        private bool _hasBlocked;
        private bool _hasDodged;
        private bool _isListening;

        // Resetuje flagę w Edytorze Unity, jeśli masz wyłączony Domain Reload
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState() => _tutorialCompleted = false;

        private void Awake()
        {
            if (_skipButton != null)
                _skipButton.onClick.AddListener(CompleteTutorial);
        }

        private void Start()
        {
            if (_tutorialCompleted)
            {
                if (_tutorialPanel != null) _tutorialPanel.SetActive(false);
                _enemyCombat?.StartCombat();
                return;
            }

            if (_tutorialPanel != null) _tutorialPanel.SetActive(true);
            Subscribe();
            UpdateChecklistUI();
        }

        private void OnDestroy()
        {
            Unsubscribe();

            if (_skipButton != null)
                _skipButton.onClick.RemoveListener(CompleteTutorial);
        }

        private void Subscribe()
        {
            if (_isListening || _playerCombat == null) return;

            _playerCombat.OnDirectionChanged += HandleDirectionChanged;
            _playerCombat.OnBlockStarted += HandleBlockStarted;
            _playerCombat.OnDodgeStarted += HandleDodgeStarted;
            _isListening = true;
        }

        private void Unsubscribe()
        {
            if (!_isListening || _playerCombat == null) return;

            _playerCombat.OnDirectionChanged -= HandleDirectionChanged;
            _playerCombat.OnBlockStarted -= HandleBlockStarted;
            _playerCombat.OnDodgeStarted -= HandleDodgeStarted;
            _isListening = false;
        }

        private void HandleDirectionChanged(AttackDirection direction)
        {
            if (direction == AttackDirection.None) return;

            if (_testedDirections.Add(direction))
                CheckProgress();
        }

        private void HandleBlockStarted(AttackDirection _)
        {
            if (_hasBlocked) return;

            _hasBlocked = true;
            CheckProgress();
        }

        private void HandleDodgeStarted(AttackDirection _)
        {
            if (_hasDodged) return;

            _hasDodged = true;
            CheckProgress();
        }

        private void CheckProgress()
        {
            UpdateChecklistUI();

            if (_testedDirections.Count == 4 && _hasBlocked && _hasDodged)
            {
                CompleteTutorial();
            }
        }

        private void CompleteTutorial()
        {
            _tutorialCompleted = true;
            Unsubscribe();

            if (_tutorialPanel != null)
                _tutorialPanel.SetActive(false);

            _enemyCombat?.StartCombat();
        }

        private void UpdateChecklistUI()
        {
            if (_checklistText == null) return;

            var sb = new StringBuilder();
            sb.AppendLine("<b>TRAINING</b>");
            sb.AppendLine();
            sb.AppendLine(FormatTask($"Lean all 4 directions: WASD / L-Stick ({_testedDirections.Count}/4)", _testedDirections.Count == 4));
            sb.AppendLine(FormatTask("Block: Dir + [K] / X (Square)", _hasBlocked));
            sb.AppendLine(FormatTask("Dodge: Dir + [Space] / A (Cross)", _hasDodged));
            sb.AppendLine();
            sb.AppendLine("<color=#CCCCCC><size=85%>Defend on enemy FLASH.</size></color>");
            sb.AppendLine("<color=#CCCCCC><size=85%>Attack ([J] / RT) when vulnerable (Sweet Spot = Crit).</size></color>");
            _checklistText.text = sb.ToString();
        }

        private static string FormatTask(string label, bool done)
        {
            return done
                ? $"<color=#66FF66>[OK] {label}</color>"
                : $"<color=#FFFFFF>[ ] {label}</color>";
        }
    }
}