using ContainmentProtocol.Interaction;
using UnityEngine;

namespace ContainmentProtocol.Repair
{

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class RepairStation : MonoBehaviour, IInteractable
{
    [Header("Station")]
    [SerializeField] private string _stationName = "Damaged System";
    [SerializeField, Min(0.1f)] private float _interactionDuration = 2.5f;
    [SerializeField, Min(0.1f)] private float _repairContribution = 34f;
    [SerializeField] private Renderer _statusRenderer;

    private RepairSystem _repairSystem;
    private bool _hasBeenRepaired;

    public string Prompt => _hasBeenRepaired ? $"{_stationName}: ONLINE" : $"Hold E — Repair {_stationName}";
    public float InteractionDuration => _interactionDuration;

    public void Configure(RepairSystem repairSystem, string stationName, float repairContribution, Renderer statusRenderer)
    {
        _repairSystem = repairSystem;
        _stationName = stationName;
        _repairContribution = repairContribution;
        _statusRenderer = statusRenderer;
    }

    public bool CanInteract(GameObject actor)
    {
        return !_hasBeenRepaired && _repairSystem != null && !_repairSystem.IsComplete;
    }

    public void CompleteInteraction(GameObject actor)
    {
        if (!CanInteract(actor) || !_repairSystem.TryContribute(_repairContribution))
        {
            return;
        }

        _hasBeenRepaired = true;
        if (_statusRenderer != null)
        {
            _statusRenderer.material.color = new Color(0.2f, 1f, 0.55f);
            _statusRenderer.material.SetColor("_EmissionColor", new Color(0.08f, 0.8f, 0.3f));
        }
    }
}

}
