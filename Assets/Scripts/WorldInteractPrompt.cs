using UnityEngine;
public class WorldInteractPrompt : MonoBehaviour
{
    Transform player;GameObject label;Collider2D[] zones;
    void Start(){
        var p=GameObject.FindGameObjectWithTag("Player");if(p!=null)player=p.transform;zones=GetComponents<Collider2D>();
        label=new GameObject("Floating interaction prompt");label.transform.position=transform.position+Vector3.up*1.1f;
        var t=label.AddComponent<TextMesh>();t.text="E · INTERACTUAR";t.fontSize=40;t.characterSize=.065f;t.anchor=TextAnchor.MiddleCenter;t.color=new Color(.65f,1,.9f);label.GetComponent<MeshRenderer>().sortingOrder=30;label.SetActive(false);
    }
    void Update(){if(label==null)return;bool near=false;if(player!=null)foreach(var c in zones)if(c.isTrigger && c.OverlapPoint(player.position))near=true;label.SetActive(near && GameHUDManager.Instance!=null && GameHUDManager.Instance.CanMove);label.transform.position=transform.position+Vector3.up*(1.1f+Mathf.Sin(Time.time*2)*.04f);}
    void OnDestroy(){if(label!=null)Destroy(label);}
}
