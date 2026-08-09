using UnityEngine;

namespace ContainmentProtocol.Player
{

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _offset = new(0f, 5.6f, -5.8f);
    [SerializeField, Min(0.01f)] private float _smoothTime = 0.12f;

    private Vector3 _velocity;

    public void Configure(Transform target)
    {
        _target = target;
        transform.position = target.position + _offset;
        transform.LookAt(target.position + Vector3.up * 1.05f);
    }

    private void LateUpdate()
    {
        if (_target == null)
        {
            return;
        }

        Vector3 desiredPosition = _target.position + _offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _velocity, _smoothTime);
        transform.LookAt(_target.position + Vector3.up * 1.05f);
    }
}

}
