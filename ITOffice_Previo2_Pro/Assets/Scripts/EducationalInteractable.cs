using UnityEngine;

public class EducationalInteractable : MonoBehaviour, IInteractable
{
    public string title = "Información";
    [TextArea(3, 8)] public string message = "Información educativa.";
    public string Prompt { get { return "Presiona E para interactuar"; } }

    public void Interact()
    {
        if (GameHUDManager.Instance != null)
            GameHUDManager.Instance.ShowModal(title, message, "Cerrar", null);
    }

    public void StopInteraction() { }
}
