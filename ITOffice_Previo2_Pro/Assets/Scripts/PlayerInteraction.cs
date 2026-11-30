using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private IInteractable target;

    private void Update()
    {
        var hud = GameHUDManager.Instance;
        if (hud == null || !hud.GameStarted) return;
        if (hud.IsModalOpen)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)) hud.AdvanceModal();
            return;
        }
        if (target != null && Input.GetKeyDown(KeyCode.E)) target.Interact();
        if (target != null && !hud.IsModalOpen) hud.ShowPrompt(target.Prompt);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var candidate = other.GetComponent<IInteractable>();
        if (candidate == null) return;
        target = candidate;
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.ShowPrompt(candidate.Prompt);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var candidate = other.GetComponent<IInteractable>();
        if (candidate == null || candidate != target) return;
        candidate.StopInteraction();
        target = null;
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.HidePrompt();
    }
}
