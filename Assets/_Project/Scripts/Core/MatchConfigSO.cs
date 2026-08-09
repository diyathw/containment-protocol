using UnityEngine;

namespace ContainmentProtocol.Core
{

[CreateAssetMenu(fileName = "PhaseOneMatchConfig", menuName = "Containment Protocol/Match Config")]
public sealed class MatchConfigSO : ScriptableObject
{
    [Header("Match")]
    [SerializeField, Min(10f)] private float _sterilizationDurationSeconds = 480f;
    [SerializeField, Min(1f)] private float _repairTarget = 100f;

    [Header("Player")]
    [SerializeField, Min(0.1f)] private float _moveSpeed = 5.5f;
    [SerializeField, Min(0f)] private float _rotationSpeed = 14f;
    [SerializeField, Min(0.5f)] private float _interactionRange = 2.4f;

    public float SterilizationDurationSeconds => _sterilizationDurationSeconds;
    public float RepairTarget => _repairTarget;
    public float MoveSpeed => _moveSpeed;
    public float RotationSpeed => _rotationSpeed;
    public float InteractionRange => _interactionRange;
}

}
