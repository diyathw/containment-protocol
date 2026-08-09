using UnityEngine;

namespace ContainmentProtocol.Core
{

[DisallowMultipleComponent]
public sealed class LockdownPresenter : MonoBehaviour
{
    [SerializeField] private GameObject[] _securityDoors = System.Array.Empty<GameObject>();
    [SerializeField] private Light[] _normalLights = System.Array.Empty<Light>();
    [SerializeField] private Light[] _emergencyLights = System.Array.Empty<Light>();

    [SerializeField] private GameStateController _gameState;

    public void Configure(GameStateController gameState, GameObject[] securityDoors, Light[] normalLights, Light[] emergencyLights)
    {
        _gameState = gameState;
        _securityDoors = securityDoors;
        _normalLights = normalLights;
        _emergencyLights = emergencyLights;
    }

    public void Initialize()
    {
        _gameState.StateChanged += HandleStateChanged;
        SetLockdownActive(false);
    }

    private void OnDestroy()
    {
        if (_gameState != null)
        {
            _gameState.StateChanged -= HandleStateChanged;
        }
    }

    private void HandleStateChanged(GameState state)
    {
        if (state == GameState.Sterilization)
        {
            SetLockdownActive(true);
        }
    }

    private void SetLockdownActive(bool active)
    {
        foreach (GameObject door in _securityDoors)
        {
            if (door != null)
            {
                door.SetActive(active);
            }
        }

        foreach (Light normalLight in _normalLights)
        {
            if (normalLight != null)
            {
                normalLight.enabled = !active;
            }
        }

        foreach (Light emergencyLight in _emergencyLights)
        {
            if (emergencyLight != null)
            {
                emergencyLight.enabled = active;
            }
        }
    }
}

}
