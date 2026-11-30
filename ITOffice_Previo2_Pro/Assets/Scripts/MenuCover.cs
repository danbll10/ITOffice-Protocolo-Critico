using UnityEngine;
using UnityEngine.UI;
public class MenuCover : MonoBehaviour
{
    float elapsed;
    public static void Attach(Transform parent){
        var texture=Resources.Load<Texture2D>("Art/portada_ia");if(texture==null)return;
        var go=new GameObject("Illustrated cover",typeof(RectTransform),typeof(RawImage));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;
        var image=go.GetComponent<RawImage>();image.texture=texture;image.raycastTarget=false;
        var fit=go.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=(float)texture.width/texture.height;
        go.AddComponent<MenuCover>();
    }
    void Update(){elapsed+=Time.unscaledDeltaTime;transform.localScale=Vector3.one*(1.015f+.008f*Mathf.Sin(elapsed*.20f));}
}
