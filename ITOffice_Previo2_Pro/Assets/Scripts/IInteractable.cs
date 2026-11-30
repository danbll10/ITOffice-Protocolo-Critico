public interface IInteractable
{
    string Prompt { get; }
    void Interact();
    void StopInteraction();
}
