using UnityEngine;
public class PlayerShot : MonoBehaviour
{
    Vector2 direction;float life=2;int damage=1;bool spent;
    public static void Fire(Vector2 at,Vector2 direction,int damage=1,float lifetime=2) {
        var g=MotionDesign.Shape(null,"Antivirus round",at,new Vector2(.28f,.10f),Color.cyan,20);
        g.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);
        var shot=g.AddComponent<PlayerShot>();shot.direction=direction;shot.damage=damage;shot.life=lifetime;
    }
    void Update() {
        if(GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove)return;
        float distance=14*Time.deltaTime;
        // Swept query prevents fast bullets passing through thin walls.
        var hits=Physics2D.CircleCastAll(transform.position,.07f,direction,distance);
        foreach(var hit in hits) {
            if(hit.collider.GetComponent<PlayerController>()!=null)continue;
            var enemy=hit.collider.GetComponent<MalwareEnemy>();var boss=hit.collider.GetComponent<FinalBoss>();
            if(enemy!=null){enemy.Damage(damage);spent=true;}
            else if(boss!=null){boss.Damage(damage);spent=true;}
            else if(!hit.collider.isTrigger)spent=true;
            if(spent){PickupSpark.Burst(hit.point,Color.cyan);Destroy(gameObject);return;}
        }
        transform.position+=(Vector3)(direction*distance);life-=Time.deltaTime;if(life<=0)Destroy(gameObject);
    }
}
