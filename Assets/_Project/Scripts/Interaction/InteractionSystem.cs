using System;
using ContainmentProtocol.Core;
using UnityEngine;

namespace ContainmentProtocol.Interaction
{

[DisallowMultipleComponent]
public sealed class InteractionSystem : MonoBehaviour
{
    private const int ColliderBufferSize = 16;

    public event Action<string, float> PromptChanged;

    private readonly Collider[] _colliderBuffer = new Collider[ColliderBufferSize];
    private GameStateController _gameState;
    private IInteractable _current;
    private float _interactionRange;
    private float _heldTime;

    public void Initialize(MatchConfigSO config, GameStateController gameState)
    {
        _interactionRange = config.InteractionRange;
        _gameState = gameState;
    }

    private void Update()
    {
        if (_gameState == null || _gameState.CurrentState != GameState.Active)
        {
            ClearInteraction();
            return;
        }

        IInteractable nearest = FindNearestInteractable();
        if (!ReferenceEquals(nearest, _current))
        {
            _current = nearest;
            _heldTime = 0f;
        }

        if (_current == null)
        {
            PromptChanged?.Invoke(string.Empty, 0f);
            return;
        }

        if (Input.GetKey(KeyCode.E))
        {
            _heldTime += Time.deltaTime;
            if (_heldTime >= _current.InteractionDuration)
            {
                _current.CompleteInteraction(gameObject);
                _heldTime = 0f;
                _current = null;
            }
        }
        else
        {
            _heldTime = 0f;
        }

        float progress = _current == null ? 0f : Mathf.Clamp01(_heldTime / _current.InteractionDuration);
        PromptChanged?.Invoke(_current?.Prompt ?? string.Empty, progress);
    }

    private IInteractable FindNearestInteractable()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, _interactionRange, _colliderBuffer);
        IInteractable nearest = null;
        float nearestDistanceSquared = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider candidateCollider = _colliderBuffer[i];
            MonoBehaviour[] behaviours = candidateCollider.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour is not IInteractable candidate || !candidate.CanInteract(gameObject))
                {
                    continue;
                }

                float distanceSquared = (candidateCollider.ClosestPoint(transform.position) - transform.position).sqrMagnitude;
                if (distanceSquared < nearestDistanceSquared)
                {
                    nearestDistanceSquared = distanceSquared;
                    nearest = candidate;
                }
            }
        }

        return nearest;
    }

    private void ClearInteraction()
    {
        _current = null;
        _heldTime = 0f;
        PromptChanged?.Invoke(string.Empty, 0f);
    }
}

}
