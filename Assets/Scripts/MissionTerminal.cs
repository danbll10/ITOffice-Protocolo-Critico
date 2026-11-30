using UnityEngine;

/// <summary>Starts a signal-timing calibration after the required evidence is collected.</summary>
public class MissionTerminal : MonoBehaviour, IInteractable
{
    public string Prompt { get { return GameSession.Collected >= GameSession.RequiredClues ? (GameSession.Level==1?"Presiona E para sincronizar la red":GameSession.Level==2?"Presiona E para recuperar los servicios":"Presiona E para analizar el incidente") : "Reúne las evidencias para activar el terminal"; } }

    public void Interact()
    {
        if (GameHUDManager.Instance == null) return;
        if (GameSession.Collected < GameSession.RequiredClues)
        {
            GameHUDManager.Instance.ShowModal("TERMINAL BLOQUEADA", "Registro de misión: " + GameSession.Collected + " / " + GameSession.RequiredClues + " evidencias. Completa el registro para activar el protocolo.", "ENTENDIDO", null);
            return;
        }
        if (FinalBoss.Instance != null && !FinalBoss.Instance.Defeated)
        {
            GameHUDManager.Instance.ShowModal("JEFE ACTIVO", "Recoge la pistola y dispara con clic izquierdo. Derrota al jefe de este sector antes de calibrar. El EMP F también le hace daño; Q consume una carga de escudo.", "CONTINUAR", null);
            return;
        }
        GameHUDManager.Instance.BeginCalibration();
    }

    public void StopInteraction() { }
}
