using System;
using ContainmentProtocol.Core;
using UnityEngine;

namespace ContainmentProtocol.Repair
{

[DisallowMultipleComponent]
public sealed class RepairSystem : MonoBehaviour
{
    public event Action<float> ProgressChanged;
    public event Action Completed;

    public float ProgressPercent => _model == null ? 0f : _model.Normalized * 100f;
    public bool IsComplete => _model != null && _model.IsComplete;

    private RepairProgressModel _model;
    private GameStateController _gameState;

    public void Initialize(MatchConfigSO config, GameStateController gameState)
    {
        _model = new RepairProgressModel(config.RepairTarget);
        _gameState = gameState;
        ProgressChanged?.Invoke(ProgressPercent);
    }

    public bool TryContribute(float amount)
    {
        if (_model == null || _gameState.CurrentState != GameState.Active || _model.IsComplete)
        {
            return false;
        }

        float applied = _model.Add(amount);
        if (applied <= 0f)
        {
            return false;
        }

        ProgressChanged?.Invoke(ProgressPercent);
        if (_model.IsComplete)
        {
            _gameState.TrySetState(GameState.LabRepaired);
            Completed?.Invoke();
        }

        return true;
    }
}

}
