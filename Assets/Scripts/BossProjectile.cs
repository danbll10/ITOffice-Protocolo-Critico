using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    private Vector2 direction; private float speed, life=7f;
    public static void Spawn(Vector2 origin, Vector2 direction, float speed)
    {
        Color[] colors={new Color(.62f,1f,.2f),new Color(.9f,.3f,1f),new Color(1f,.25f,.32f),new Color(.25f,.8f,1f),new Color(1f,.46f,.18f),new Color(.32f,1f,.68f),new Color(1f,.78f,.22f),new Color(.72f,.46f,1f),new Color(.2f,.92f,1f),new Color(1f,.32f,.66f)};
        int style=Mathf.Clamp(GameSession.Level-1,0,9);
        Color tint=colors[style];
        float angle=Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg;
        GameObject go=(style==2||style==7)
            ? CombatArt.Spike(null,origin,new Vector2(.35f,.22f),angle,tint,15)
            : MotionDesign.Shape(null,"Corrupt packet",origin,style==6?new Vector2(.38f,.12f):new Vector2(.25f,.25f),tint,15,style!=0);
        if(style==3||style==8)go.transform.rotation=Quaternion.Euler(0,0,45f);
        BossProjectile shot=go.AddComponent<BossProjectile>(); shot.direction=direction; shot.speed=speed;
        CircleCollider2D c=go.AddComponent<CircleCollider2D>(); c.isTrigger=true; c.radius=.5f;
        Rigidbody2D b=go.AddComponent<Rigidbody2D>(); b.gravityScale=0; b.isKinematic=true;
    }
    void Update()
    {
        if(GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove) return;
        transform.position+=(Vector3)(direction*speed*Time.deltaTime);
        life-=Time.deltaTime;
        if(life<=0) Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove) return;
        if(other.CompareTag("Player"))
        {
            PlayerController p=other.GetComponent<PlayerController>(); if(p!=null) p.TakeHit(transform.position);
            Destroy(gameObject);
        }
        else if(!other.isTrigger && other.GetComponent<MalwareEnemy>()==null) Destroy(gameObject);
    }
}
