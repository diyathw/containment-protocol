using UnityEngine;

namespace ContainmentProtocol.Player
{

[DisallowMultipleComponent]
public sealed class ScientistPresentation : MonoBehaviour
{
    [SerializeField] private float _breathingAmount = 0.012f;
    [SerializeField] private float _walkingBobAmount = 0.035f;
    [SerializeField] private float _walkingSwayDegrees = 2.5f;

    private Vector3 _baseLocalPosition;
    private Quaternion _baseLocalRotation;
    private Vector3 _lastParentPosition;
    private float _phase;

    private void Awake()
    {
        _baseLocalPosition = transform.localPosition;
        _baseLocalRotation = transform.localRotation;
        _lastParentPosition = transform.parent != null ? transform.parent.position : transform.position;
        _phase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void LateUpdate()
    {
        Vector3 parentPosition = transform.parent != null ? transform.parent.position : transform.position;
        float speed = Time.deltaTime > 0f ? Vector3.Distance(parentPosition, _lastParentPosition) / Time.deltaTime : 0f;
        _lastParentPosition = parentPosition;

        _phase += Time.deltaTime * Mathf.Lerp(1.8f, 8f, Mathf.Clamp01(speed / 3f));
        float breathing = Mathf.Sin(_phase) * _breathingAmount;
        float movementWeight = Mathf.Clamp01(speed / 0.5f);
        float bob = Mathf.Abs(Mathf.Sin(_phase)) * _walkingBobAmount * movementWeight;
        float sway = Mathf.Sin(_phase) * _walkingSwayDegrees * movementWeight;

        transform.localPosition = _baseLocalPosition + Vector3.up * (breathing + bob);
        transform.localRotation = _baseLocalRotation * Quaternion.Euler(0f, 0f, sway);
    }
}

}
