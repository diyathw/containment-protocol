using ContainmentProtocol.Interaction;
using ContainmentProtocol.Player;
using ContainmentProtocol.Repair;
using ContainmentProtocol.UI;
using UnityEngine;

namespace ContainmentProtocol.Core
{

[DefaultExecutionOrder(-10000)]
[DisallowMultipleComponent]
public sealed class GameBootstrap : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private MatchConfigSO _config;

    [Header("Systems")]
    [SerializeField] private GameStateController _gameState;
    [SerializeField] private RepairSystem _repairSystem;
    [SerializeField] private SterilizationTimer _timer;
    [SerializeField] private LockdownPresenter _lockdown;
    [SerializeField] private HudController _hud;

    [Header("Player")]
    [SerializeField] private PlayerController _player;
    [SerializeField] private InteractionSystem _interaction;
    [SerializeField] private FollowCamera _followCamera;

    public void Configure(
        MatchConfigSO config,
        GameStateController gameState,
        RepairSystem repairSystem,
        SterilizationTimer timer,
        LockdownPresenter lockdown,
        HudController hud,
        PlayerController player,
        InteractionSystem interaction,
        FollowCamera followCamera)
    {
        _config = config;
        _gameState = gameState;
        _repairSystem = repairSystem;
        _timer = timer;
        _lockdown = lockdown;
        _hud = hud;
        _player = player;
        _interaction = interaction;
        _followCamera = followCamera;
    }

    private void Awake()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        _gameState.Initialize();
        _repairSystem.Initialize(_config, _gameState);
        _timer.Initialize(_config, _gameState);
        _interaction.Initialize(_config, _gameState);
        _player.Initialize(_config, _gameState, _followCamera.transform);
        _lockdown.Initialize();
        _hud.Initialize(_repairSystem, _timer, _interaction, _gameState);
    }

    private bool ValidateReferences()
    {
        bool valid = _config != null && _gameState != null && _repairSystem != null && _timer != null &&
                     _lockdown != null && _hud != null && _player != null && _interaction != null &&
                     _followCamera != null;
        if (!valid)
        {
            Debug.LogError("GameBootstrap is missing one or more required Phase 1 references.", this);
        }

        return valid;
    }
}

}
