using UnityEngine;

namespace ContainmentProtocol.Interaction
{

public interface IInteractable
{
    string Prompt { get; }
    float InteractionDuration { get; }
    bool CanInteract(GameObject actor);
    void CompleteInteraction(GameObject actor);
}

}
