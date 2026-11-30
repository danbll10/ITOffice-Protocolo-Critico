using UnityEngine;
/// <summary>Legacy soundtrack disabled. ITOfficeAudio is the sole music controller to prevent competing audio sources.</summary>
public class SmoothAmbientMusic : MonoBehaviour
{
    public static void EnsurePlaying() { ITOfficeAudio.Ensure(); }
    private void Awake() { Destroy(this); }
}
