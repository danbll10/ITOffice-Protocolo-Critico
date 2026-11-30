using UnityEngine;
public class ImpactText : MonoBehaviour
{
    float remaining=.85f;TextMesh label;
    public static void Spawn(Vector2 at,string message,Color color){
        var g=new GameObject("Impact feedback");g.transform.position=(Vector3)at+Vector3.up*.85f;
        var effect=g.AddComponent<ImpactText>();effect.label=g.AddComponent<TextMesh>();
        effect.label.text=message;effect.label.fontSize=64;effect.label.characterSize=.10f;effect.label.anchor=TextAnchor.MiddleCenter;effect.label.fontStyle=FontStyle.Bold;effect.label.color=color;
        g.GetComponent<MeshRenderer>().sortingOrder=45;
    }
    void Update(){remaining-=Time.unscaledDeltaTime;transform.position+=Vector3.up*Time.unscaledDeltaTime*.75f;var c=label.color;c.a=Mathf.Clamp01(remaining*2);label.color=c;if(remaining<=0)Destroy(gameObject);}
}
