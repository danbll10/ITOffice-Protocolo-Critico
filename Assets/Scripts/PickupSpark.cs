using UnityEngine;
using UnityEngine.UI;

// Articulated vector characters: animation changes the artwork, never the physics root.
public class PickupSpark : MonoBehaviour
{
    private Vector2 velocity; private float life=.55f; private SpriteRenderer visual;
    public static void Burst(Vector2 at, Color color)
    {
        for(int i=0;i<10;i++)
        {
            float a=i*Mathf.PI*.2f;
            GameObject go=MotionDesign.Shape(null,"Data spark",at,new Vector2(.08f,.08f),color,18,false);
            PickupSpark spark=go.AddComponent<PickupSpark>(); spark.velocity=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*2;
            spark.visual=go.GetComponent<SpriteRenderer>();
        }
    }
    void Update()
    {
        life-=Time.deltaTime; transform.position+=(Vector3)(velocity*Time.deltaTime);
        if(visual!=null) {Color c=visual.color;c.a=Mathf.Clamp01(life/.55f);visual.color=c;}
        if(life<=0) Destroy(gameObject);
    }
}
