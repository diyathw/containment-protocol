using System;
using UnityEngine;

namespace ContainmentProtocol.Core
{

[DisallowMultipleComponent]
public sealed class GameStateController : MonoBehaviour
{
    public event Action<GameState> StateChanged;

    public GameState CurrentState { get; private set; } = GameState.Lobby;

    public void Initialize()
    {
        SetState(GameState.Starting);
        SetState(GameState.Active);
    }

    public bool TrySetState(GameState nextState)
    {
        if (CurrentState == GameState.GameOver || CurrentState == nextState)
        {
            return false;
        }

        SetState(nextState);
        return true;
    }

    private void SetState(GameState nextState)
    {
        CurrentState = nextState;
        StateChanged?.Invoke(CurrentState);
    }
}

}
