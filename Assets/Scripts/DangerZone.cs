using UnityEngine;
public class DangerZone : MonoBehaviour
{
    float elapsed;SpriteRenderer art;
    public static void Spawn(Vector2 at){var g=MotionDesign.Shape(null,"Lockdown warning",at,Vector2.one*2.2f,new Color(1,.2f,.2f,.25f),3,false);g.AddComponent<DangerZone>().art=g.GetComponent<SpriteRenderer>();}
    void Update(){
        if(GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove)return;
        elapsed+=Time.deltaTime;art.color=new Color(1,.2f,.2f,.18f+Mathf.PingPong(elapsed*2,.35f));
        if(elapsed<1.35f)return;
        var player=FindObjectOfType<PlayerController>();if(player!=null && Vector2.Distance(player.transform.position,transform.position)<1.1f)player.TakeHit(transform.position);
        PickupSpark.Burst(transform.position,Color.red);Destroy(gameObject);
    }
}
