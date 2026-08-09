using System;
using UnityEngine;

namespace ContainmentProtocol.Core
{

[DisallowMultipleComponent]
public sealed class SterilizationTimer : MonoBehaviour
{
    private const float SterilizationSequenceDuration = 3f;

    public event Action<float> TimeChanged;

    public float RemainingSeconds => _model?.RemainingSeconds ?? 0f;

    private CountdownModel _model;
    private GameStateController _gameState;
    private int _lastDisplayedSecond = -1;
    private float _sterilizationElapsed;

    public void Initialize(MatchConfigSO config, GameStateController gameState)
    {
        _model = new CountdownModel(config.SterilizationDurationSeconds);
        _gameState = gameState;
        PublishTime(force: true);
    }

    private void Update()
    {
        if (_model == null || _gameState == null)
        {
            return;
        }

        if (_gameState.CurrentState == GameState.Sterilization)
        {
            _sterilizationElapsed += Time.deltaTime;
            if (_sterilizationElapsed >= SterilizationSequenceDuration)
            {
                _gameState.TrySetState(GameState.GameOver);
            }
            return;
        }

        if (_gameState.CurrentState != GameState.Active)
        {
            return;
        }

        bool expiredNow = _model.Tick(Time.deltaTime);
        PublishTime(force: expiredNow);

        if (expiredNow)
        {
            _gameState.TrySetState(GameState.Sterilization);
        }
    }

    private void PublishTime(bool force)
    {
        int displayedSecond = Mathf.CeilToInt(RemainingSeconds);
        if (!force && displayedSecond == _lastDisplayedSecond)
        {
            return;
        }

        _lastDisplayedSecond = displayedSecond;
        TimeChanged?.Invoke(RemainingSeconds);
    }
}

}
