using UnityEngine;
using UnityEngine.UI;

// Articulated vector characters: animation changes the artwork, never the physics root.
public class PanelEntrance : MonoBehaviour
{
    private CanvasGroup group; private float progress;
    void OnEnable()
    {
        group=GetComponent<CanvasGroup>(); if(group==null) group=gameObject.AddComponent<CanvasGroup>();
        progress=0; group.alpha=0;
    }
    void Update() { progress=Mathf.Min(1,progress+Time.unscaledDeltaTime*5f); group.alpha=1-Mathf.Pow(1-progress,3); }
}

