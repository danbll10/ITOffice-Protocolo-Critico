using UnityEngine;

[CreateAssetMenu(fileName = "MissionDialogueProfile", menuName = "IT Office/Dialogue Profile")]
public class MissionDialogueProfile : ScriptableObject
{
    [Header("Nivel 1 · Diagnóstico de red")]
    [TextArea(2, 4)] public string[] networkDiagnostics = new string[] {
        "Soy Laura, supervisora del área de soporte.",
        "Contabilidad perdió Internet. Reúne cinco evidencias antes de tocar la configuración.",
        "Empieza por lo físico: cableado, energía y luces del router.",
        "Después valida la IP y prueba conectividad. Si responde por IP pero no por nombre, revisa DNS.",
        "Al reunir las evidencias, usa el terminal y sincroniza la señal para recuperar la conexión. Cuidado con los malware-bots."
    };

    [Header("Nivel 2 · Sala de servidores")]
    [TextArea(2, 4)] public string[] serverRecovery = new string[] {
        "El centro de datos está en alerta térmica. Los servicios pueden caerse si no actuamos.",
        "Recoge los sensores, logs, ventilación y respaldo verificado.",
        "No reinicies a ciegas: comunica el cambio y sigue el protocolo de recuperación.",
        "Los bots patrullan el pasillo. Usa Shift para correr, Q para bloquear y F para aturdirlos.",
        "Lleva las evidencias a la terminal y sincroniza las tres señales para estabilizar los servidores."
    };

    [Header("Nivel 3 · Respuesta al incidente")]
    [TextArea(2, 4)] public string[] incidentResponse = new string[] {
        "Detectamos un posible incidente de phishing y una cuenta con acceso anómalo.",
        "No abras los enlaces sospechosos ni compartas credenciales.",
        "Reúne las evidencias, revoca sesiones y protege el acceso con autenticación multifactor.",
        "Documenta el incidente y reporta por el canal institucional.",
        "Cuando estés listo, usa la terminal y sincroniza las señales para aislar el incidente."
    };

    public string[] GetLines(int level)
    {
        if (level == 1) return networkDiagnostics;
        if (level == 2) return serverRecovery;
        return incidentResponse;
    }
}
