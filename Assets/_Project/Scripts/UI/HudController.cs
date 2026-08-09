using ContainmentProtocol.Core;
using ContainmentProtocol.Interaction;
using ContainmentProtocol.Repair;
using UnityEngine;
using UnityEngine.UI;

namespace ContainmentProtocol.UI
{

[DisallowMultipleComponent]
public sealed class HudController : MonoBehaviour
{
    [Header("Labels")]
    [SerializeField] private Text _repairText;
    [SerializeField] private Text _timerText;
    [SerializeField] private Text _promptText;
    [SerializeField] private Text _stateText;
    [SerializeField] private Image _interactionFill;

    private RepairSystem _repairSystem;
    private SterilizationTimer _timer;
    private InteractionSystem _interaction;
    private GameStateController _gameState;

    public void Configure(Text repairText, Text timerText, Text promptText, Text stateText, Image interactionFill)
    {
        _repairText = repairText;
        _timerText = timerText;
        _promptText = promptText;
        _stateText = stateText;
        _interactionFill = interactionFill;
    }

    public void Initialize(RepairSystem repairSystem, SterilizationTimer timer, InteractionSystem interaction, GameStateController gameState)
    {
        _repairSystem = repairSystem;
        _timer = timer;
        _interaction = interaction;
        _gameState = gameState;

        _repairSystem.ProgressChanged += SetRepairProgress;
        _timer.TimeChanged += SetTime;
        _interaction.PromptChanged += SetPrompt;
        _gameState.StateChanged += SetState;

        SetRepairProgress(_repairSystem.ProgressPercent);
        SetTime(_timer.RemainingSeconds);
        SetPrompt(string.Empty, 0f);
        SetState(_gameState.CurrentState);
    }

    private void OnDestroy()
    {
        if (_repairSystem != null) _repairSystem.ProgressChanged -= SetRepairProgress;
        if (_timer != null) _timer.TimeChanged -= SetTime;
        if (_interaction != null) _interaction.PromptChanged -= SetPrompt;
        if (_gameState != null) _gameState.StateChanged -= SetState;
    }

    private void SetRepairProgress(float percent)
    {
        _repairText.text = $"LAB REPAIR: {Mathf.RoundToInt(percent):00}%";
    }

    private void SetTime(float seconds)
    {
        int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(seconds));
        _timerText.text = $"STERILIZATION: {totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private void SetPrompt(string prompt, float progress)
    {
        _promptText.text = prompt;
        _interactionFill.fillAmount = progress;
        _interactionFill.gameObject.SetActive(!string.IsNullOrEmpty(prompt));
    }

    private void SetState(GameState state)
    {
        _stateText.text = state switch
        {
            GameState.LabRepaired => "LAB STABILIZED — CREW SURVIVES",
            GameState.Sterilization => "LOCKDOWN — STERILIZATION ACTIVE",
            GameState.GameOver => "GAME OVER",
            _ => string.Empty
        };
    }
}

}
