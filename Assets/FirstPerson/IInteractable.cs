using UnityEngine;

namespace CBD.FirstPerson
{
    public interface IInteractable
    {
        bool CanInteract(GameObject player);
        void Interact(GameObject player);
    }
}
