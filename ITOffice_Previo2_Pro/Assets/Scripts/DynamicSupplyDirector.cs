using UnityEngine;
// Replenishes the arena during play, with a cap to prevent excessive clutter.
public class DynamicSupplyDirector : MonoBehaviour {
    float nextDrop = 15f;
    void Update() {
        if (!GameSession.IsRunActive || GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove) return;
        nextDrop -= Time.deltaTime;
        if(nextDrop>0) return;
        nextDrop=Random.Range(16f,24f);
        if(FindObjectsOfType<DynamicSupplyPickup>().Length>=8)return;
        PlayerController player=FindObjectOfType<PlayerController>();
        if(player==null)return;
        for(int i=0;i<35;i++) {
            Vector2 at=(Vector2)player.transform.position+Random.insideUnitCircle*Random.Range(2.5f,6.5f);
            if(Mathf.Abs(at.x)>10.7f || Mathf.Abs(at.y)>5.8f)continue;
            bool blocked=false;
            foreach(var c in Physics2D.OverlapCircleAll(at,.65f)) if(!c.isTrigger) {blocked=true;break;}
            if(blocked)continue;
            float roll=Random.value;
            int type=roll<.38f?0:roll<.68f?1:2; // ammo, healing, weapon
            int rarity=0;
            if(type==2) { float r=Random.value;rarity=r<.50f?1:r<.78f?2:r<.94f?3:4; }
            DynamicSupplyPickup.Spawn(at,type,rarity);
            break;
        }
    }
}
public class DynamicSupplyPickup : MonoBehaviour {
    int type,rarity; bool taken;
    public static void Spawn(Vector2 position,int type,int rarity) {
        Color[] colors={new Color(.2f,.9f,1f),new Color(.2f,1f,.42f),new Color(.3f,.55f,1f),new Color(.8f,.3f,1f),new Color(1f,.72f,.15f),new Color(1f,.2f,.55f)};
        Color color=type==0?colors[0]:type==1?colors[1]:colors[Mathf.Clamp(rarity+1,2,5)];
        GameObject g=MotionDesign.Shape(null,"Supply - "+(type==0?"AMMO":type==1?"HEALTH":"WEAPON"),position,new Vector2(.65f,.65f),color,9,false);
        var circle=g.AddComponent<CircleCollider2D>();circle.isTrigger=true;circle.radius=.65f;
        var pickup=g.AddComponent<DynamicSupplyPickup>();pickup.type=type;pickup.rarity=rarity;
        var textObject=new GameObject("Supply label");textObject.transform.SetParent(g.transform,false);textObject.transform.localPosition=new Vector3(0,.62f,0);
        var text=textObject.AddComponent<TextMesh>();text.text=type==0?"+ MUNICION":type==1?"+ VIDA":new string[]{"","RARA","EPICA","LEGENDARIA","MITICA"}[rarity];text.fontSize=32;text.characterSize=.065f;text.anchor=TextAnchor.MiddleCenter;text.color=color;
        textObject.GetComponent<MeshRenderer>().sortingOrder=15;
        g.AddComponent<FloatingAccent>().amount=.08f;
        Destroy(g,50f);
    }
    void OnTriggerEnter2D(Collider2D other) {
        if(taken || !GameSession.IsRunActive || GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove)return;
        var player=other.GetComponent<PlayerController>();if(player==null)return;
        if(type==1 && GameSession.Lives>=GameSession.MaxLives)return;
        taken=true;
        if(type==0)player.CollectAmmo();
        else if(type==1)player.Heal(1);
        else player.UpgradeWeapon(Random.Range(0,3),rarity);
        PickupSpark.Burst(transform.position,Color.white);
        Destroy(gameObject);
    }
}
