using UnityEngine;
public class EquipmentPickup : MonoBehaviour
{
    public int kind; // 0 pistol, 1 shield, 2 EMP, 3 shotgun, 4 rifle, 5 ammo
    private bool taken;
    public static void Spawn(Vector2 position,int kind)
    {
        Color c=kind==0?new Color(1,.75f,.25f):kind==1?Color.cyan:new Color(.7f,.45f,1);
        GameObject g=MotionDesign.Shape(null,"Equipment pickup",position,Vector2.one,c,4,false);
        g.GetComponent<SpriteRenderer>().color=new Color(c.r,c.g,c.b,.15f);
        var icon=MotionDesign.Shape(g.transform,"Equipment",Vector2.zero,(kind==0||kind==3||kind==4)?new Vector2(kind==0?.65f:.85f,.20f):new Vector2(.40f,.5f),c,7);
        if(kind==0||kind==3||kind==4) MotionDesign.Shape(g.transform,"Grip",new Vector2(-.18f,-.18f),new Vector2(.17f,.3f),c,7);
        else if(kind==1) CombatArt.Spike(g.transform,new Vector2(0,-.23f),new Vector2(.4f,.3f),180,c,7);
        else if(kind==5) { for(int n=0;n<3;n++)MotionDesign.Shape(g.transform,"Ammo cartridge",new Vector2(-.15f+n*.15f,0),new Vector2(.08f,.28f),Color.white,8); }
        else CombatArt.Spike(g.transform,Vector2.zero,new Vector2(.2f,.65f),25,Color.white,8);
        var label=new GameObject("Pickup label");label.transform.SetParent(g.transform,false);label.transform.localPosition=new Vector3(0,.65f,0);
        var text=label.AddComponent<TextMesh>();text.text=new string[]{"1 PISTOLA","Q +3","F +2","2 ESCOPETA","3 RIFLE","MUNICIÓN"}[kind];text.fontSize=40;text.characterSize=.075f;text.anchor=TextAnchor.MiddleCenter;text.color=c;
        label.GetComponent<MeshRenderer>().sortingOrder=15;
        var trigger=g.AddComponent<CircleCollider2D>();trigger.isTrigger=true;trigger.radius=.5f;
        g.AddComponent<EquipmentPickup>().kind=kind;g.AddComponent<FloatingAccent>().amount=.07f;
    }
    void OnTriggerEnter2D(Collider2D other) {
        if(taken)return;
        if(GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove) return;
        PlayerController player=other.GetComponent<PlayerController>();if(player==null)return;
        taken=true;
        if(kind==0)player.CollectWeapon(0);else if(kind==1)player.ShieldCharges+=3;else if(kind==2)player.EmpCharges+=2;else if(kind==3)player.CollectWeapon(1);else if(kind==4)player.CollectWeapon(2);else player.CollectAmmo();
        PickupSpark.Burst(transform.position,Color.cyan);Destroy(gameObject);
    }
}
