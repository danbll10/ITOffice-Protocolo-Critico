using UnityEngine;
public class BossLaser : MonoBehaviour
{
    Vector2 origin,direction;float elapsed,length=22;LineRenderer line;bool hit;
    public static void Spawn(Vector2 at,Vector2 aim){
        var g=new GameObject("Telegraphed boss laser");var b=g.AddComponent<BossLaser>();b.origin=at;b.direction=aim.normalized;
        b.line=g.AddComponent<LineRenderer>();b.line.material=new Material(Shader.Find("Sprites/Default"));b.line.positionCount=2;b.line.sortingOrder=23;b.line.useWorldSpace=true;
        foreach(var h in Physics2D.RaycastAll(at,b.direction,22))if(!h.collider.isTrigger && h.collider.GetComponent<PlayerController>()==null && h.collider.GetComponent<MalwareEnemy>()==null)b.length=Mathf.Min(b.length,h.distance);
        b.line.SetPosition(0,at);b.line.SetPosition(1,at+b.direction*b.length);b.Visual(false);
    }
    void Visual(bool active){line.startWidth=line.endWidth=active?.25f:.045f;line.startColor=line.endColor=active?new Color(1,.3f,.45f):new Color(1,.65f,.2f,.6f);}
    void Update(){
        if(FinalBoss.Instance==null || FinalBoss.Instance.Defeated){Destroy(gameObject);return;}
        if(GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove)return;
        elapsed+=Time.deltaTime;bool active=elapsed>=.95f;Visual(active);
        if(active && !hit){
            var p=FindObjectOfType<PlayerController>();if(p!=null){Vector2 delta=(Vector2)p.transform.position-origin;float along=Vector2.Dot(delta,direction);
                if(along>=0 && along<=length && (delta-direction*along).magnitude<.4f){p.TakeHit(origin);hit=true;}
            }
        }
        if(elapsed>1.45f)Destroy(gameObject);
    }
    void OnDestroy(){if(line!=null && line.sharedMaterial!=null)Destroy(line.sharedMaterial);}
}
