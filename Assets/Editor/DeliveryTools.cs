#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
public static class DeliveryTools
{
    [MenuItem("IT Office/Crear build Windows")]
    public static void BuildWindows(){
        if(EditorApplication.isPlaying){Debug.LogWarning("Detén Play antes de crear el build.");return;}
        string folder=Path.GetFullPath("Entrega/BuildWindows");Directory.CreateDirectory(folder);
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/OficinaScene.unity"},Path.Combine(folder,"ITOffice.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result==BuildResult.Succeeded){Debug.Log("Build creado. Prueba ITOffice.exe y comprime TODA la carpeta BuildWindows.");EditorUtility.RevealInFinder(folder);}
        else Debug.LogError("El build no terminó correctamente. Revisa la Console y el módulo Windows Build Support.");
    }
    [MenuItem("IT Office/Guardar captura del juego")]
    public static void Screenshot(){
        if(!EditorApplication.isPlaying){Debug.LogWarning("Inicia Play y muestra la evidencia antes de capturar.");return;}
        string folder=Path.GetFullPath("Entrega/Capturas");Directory.CreateDirectory(folder);
        string file=Path.Combine(folder,"Evidencia_"+System.DateTime.Now.ToString("yyyyMMdd_HHmmss")+".png");
        ScreenCapture.CaptureScreenshot(file);Debug.Log("Captura solicitada: "+file);
    }
}
#endif
