using UnityEngine;

/// <summary>Run-wide state that survives scene reloads when advancing or restarting a level.</summary>
public static class GameSession
{
    public static int Level = 1;
    // Reanudar un checkpoint no debe repetir las páginas de historia.
    public static bool SkipStoryOnce;
    const string CheckpointKey = "ITOfficeCheckpoint";
    public static int SavedLevel { get { return Mathf.Clamp(PlayerPrefs.GetInt(CheckpointKey,1),1,MaxLevels); } }
    public static void SaveCheckpoint(int nextLevel) { PlayerPrefs.SetInt(CheckpointKey,Mathf.Clamp(nextLevel,1,MaxLevels));PlayerPrefs.Save(); }
    public static void ContinueFromCheckpoint() { NewRun();Level=SavedLevel;SkipStoryOnce = false; }
    public static int Score;
    public const int MaxLives = 4;
    public static int Lives = MaxLives;
    public static int Collected;
    public static bool IsRunActive;

    public const int MaxLevels = 10;
    public static int RequiredClues { get { return 5; } }
    public static float TimeLimit { get { return 210f + Mathf.Min(Level - 1, 9) * 18f; } }

    public static string LevelName
    {
        get
        {
            string[] names = { "Diagnóstico de red", "Sala de servidores", "Respuesta al incidente", "Centro de respaldo", "Laboratorio de malware", "Nube corporativa", "Cortafuegos perimetral", "Archivo cifrado", "Centro de operaciones", "Núcleo seguro" };
            return names[Mathf.Clamp(Level - 1, 0, names.Length - 1)];
        }
    }

    public static void NewRun()
    {
        Level = 1;
        SaveCheckpoint(1);
        SkipStoryOnce = false;
        Score = 0;
        Lives = MaxLives;
        Collected = 0;
        IsRunActive = true;
    }

    public static void BeginLevel()
    {
        Collected = 0;
    }
}
