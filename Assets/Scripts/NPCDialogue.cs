using UnityEngine;

public class NPCDialogue : MonoBehaviour, IInteractable
{
    private string[] lines;
    private int lineIndex;
    private bool talking;

    public string Prompt { get { return "Presiona E para hablar con Laura"; } }

    private void Awake()
    {
        MissionDialogueProfile profile = Resources.Load<MissionDialogueProfile>("MissionDialogueProfile");
        if (profile != null) lines = profile.GetLines(GameSession.Level);
        if (lines == null || lines.Length == 0) lines = new string[] { "Habla con el equipo y reúne las evidencias de la misión." };
    }

    public void Interact()
    {
        if (GameHUDManager.Instance == null) return;
        if (!talking) { talking = true; lineIndex = 0; }
        ShowLine();
    }

    private void ShowLine()
    {
        GameHUDManager.Instance.ShowModal("Laura  ·  Supervisora", lines[lineIndex], "Siguiente", NextLine);
    }

    private void NextLine()
    {
        lineIndex++;
        if (lineIndex >= lines.Length)
        {
            talking = false;
            if (GameHUDManager.Instance != null) GameHUDManager.Instance.HideModal();
            return;
        }
        ShowLine();
    }

    public void StopInteraction() { }
}
