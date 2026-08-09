using UnityEngine;

namespace ContainmentProtocol.Player
{

[DisallowMultipleComponent]
public sealed class ScientistLabel : MonoBehaviour
{
    private void LateUpdate()
    {
        Camera camera = Camera.main;
        if (camera != null)
        {
            transform.rotation = camera.transform.rotation;
        }
    }
}

}
