using UnityEngine;

/// <summary>Builds a distinct silhouette for each campaign boss using runtime vector art.</summary>
public class BossVisual : MonoBehaviour
{
    Transform orbit;
    GameObject phaseAura;
    Color accent;

    public static void Build(Transform root)
    {
        BossVisual visual = root.gameObject.AddComponent<BossVisual>();
        Color[] colors={new Color(.58f,1f,.18f),new Color(.88f,.3f,1f),new Color(1f,.22f,.32f),new Color(.24f,.78f,1f),new Color(1f,.43f,.18f),new Color(.3f,1f,.64f),new Color(1f,.76f,.2f),new Color(.7f,.48f,1f),new Color(.18f,.95f,.9f),new Color(1f,.34f,.68f)};
        visual.accent=colors[Mathf.Clamp(GameSession.Level-1,0,9)];
        visual.DrawForm(root,GameSession.Level);
        GameObject aura=MotionDesign.Shape(root,"Second phase aura",Vector2.zero,new Vector2(3.55f,3.55f),new Color(visual.accent.r,visual.accent.g,visual.accent.b,.14f),9,false);
        visual.phaseAura=aura;aura.SetActive(false);
    }

    GameObject Piece(Transform root,string name,Vector2 pos,Vector2 size,Color color,int order,bool circle=false,float rotation=0f)
    {
        GameObject part=MotionDesign.Shape(root,name,pos,size,color,order,!circle);
        part.transform.localRotation=Quaternion.Euler(0,0,rotation);
        return part;
    }

    void DrawForm(Transform root,int level)
    {
        Color dark=new Color(.045f,.055f,.1f);
        switch(level)
        {
            case 1: // Breach: a singular eye with orbiting shards.
                Piece(root,"Eye outer shell",Vector2.zero,new Vector2(1.75f,1.3f),dark,12,true);
                Piece(root,"Eye iris",Vector2.zero,new Vector2(1.03f,1.03f),accent,14,true);
                Piece(root,"Eye pupil",Vector2.zero,new Vector2(.37f,.78f),new Color(.015f,.02f,.04f),15,true);
                Piece(root,"Eye glint",new Vector2(-.18f,.2f),new Vector2(.19f,.19f),Color.white,16,true);
                orbit=new GameObject("Eye orbit blades").transform;orbit.SetParent(root,false);
                for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var p=Piece(orbit,"Orbit blade",new Vector2(Mathf.Cos(a),Mathf.Sin(a))*1.25f,new Vector2(.34f,.14f),accent,13,false,a*Mathf.Rad2Deg);}
                break;
            case 2: // Lockdown: an armored ransomware vault.
                Piece(root,"Vault body",Vector2.zero,new Vector2(1.65f,1.45f),dark,12);
                Piece(root,"Vault door",Vector2.zero,new Vector2(1.05f,1.05f),accent,13);
                Piece(root,"Vault hub",Vector2.zero,new Vector2(.4f,.4f),dark,15,true);
                for(int i=0;i<4;i++){float a=i*Mathf.PI/2;Piece(root,"Vault bolt",new Vector2(Mathf.Cos(a),Mathf.Sin(a))*.62f,new Vector2(.18f,.18f),Color.white,15,true);}
                Piece(root,"Lock shackle",new Vector2(0,.92f),new Vector2(.62f,.38f),Color.clear,12,false);
                Piece(root,"Lock stem",new Vector2(0,.82f),new Vector2(.20f,.44f),dark,14);
                break;
            case 3: // Sentinel: a spider-like surveillance machine.
                Piece(root,"Sentinel abdomen",new Vector2(0,-.2f),new Vector2(1.08f,1.12f),dark,13,true);
                Piece(root,"Sentinel head",new Vector2(0,.48f),new Vector2(.83f,.72f),accent,14,true);
                for(int side=-1;side<=1;side+=2){Piece(root,"Sensor eye",new Vector2(side*.19f,.52f),new Vector2(.13f,.20f),dark,15,true);}
                for(int side=-1;side<=1;side+=2)for(int i=0;i<3;i++)
                {float y=.28f-i*.43f;float angle=side*(38+i*8);Piece(root,"Spider leg",new Vector2(side*(.85f+i*.05f),y),new Vector2(.95f,.14f),accent,12,false,angle);Piece(root,"Spider claw",new Vector2(side*1.2f,y-.3f),new Vector2(.38f,.11f),dark,13,false,-side*32);}
                break;
            case 4: // Backup guardian: a broad shield with a central checksum.
                Piece(root,"Guardian shield",new Vector2(0,.1f),new Vector2(1.7f,1.7f),accent,13,false,45);
                Piece(root,"Shield core",new Vector2(0,.12f),new Vector2(.92f,.92f),dark,14,false,45);
                Piece(root,"Shield checksum",Vector2.zero,new Vector2(.28f,.78f),Color.white,15);
                Piece(root,"Shield crossbar",Vector2.zero,new Vector2(.78f,.22f),Color.white,15);
                CombatArt.Spike(root,new Vector2(0,-1.0f),new Vector2(.65f,.65f),180,accent,12);
                break;
            case 5: // Chimera: three independently visible malware heads.
                Piece(root,"Chimera center head",Vector2.zero,new Vector2(.9f,.92f),dark,13,true);
                Piece(root,"Chimera left head",new Vector2(-.72f,.18f),new Vector2(.72f,.72f),accent,12,true);
                Piece(root,"Chimera right head",new Vector2(.72f,.18f),new Vector2(.72f,.72f),accent,12,true);
                for(int i=-1;i<=1;i++){Piece(root,"Chimera eye",new Vector2(i*.42f,.22f),new Vector2(.16f,.19f),Color.white,15,true);Piece(root,"Chimera pupil",new Vector2(i*.42f,.2f),new Vector2(.07f,.12f),dark,16,true);}
                for(int side=-1;side<=1;side+=2)CombatArt.Spike(root,new Vector2(side*.95f,-.25f),new Vector2(.46f,.9f),side*30,accent,12);
                break;
            case 6: // Cloud shadow: a floating cloud of connected nodes.
                Piece(root,"Cloud center",Vector2.zero,new Vector2(1.15f,1.12f),dark,13,true);
                Piece(root,"Cloud node left",new Vector2(-.73f,-.05f),new Vector2(.85f,.8f),accent,12,true);
                Piece(root,"Cloud node right",new Vector2(.73f,-.05f),new Vector2(.85f,.8f),accent,12,true);
                Piece(root,"Cloud crown",new Vector2(0,.55f),new Vector2(.8f,.75f),accent,12,true);
                Piece(root,"Cloud eye",new Vector2(0,.04f),new Vector2(.42f,.19f),Color.white,15,true);
                Piece(root,"Cloud pupil",new Vector2(0,.04f),new Vector2(.13f,.21f),dark,16,true);
                for(int i=0;i<5;i++)Piece(root,"Cloud data drop",new Vector2(-.72f+i*.36f,-.82f-Mathf.Abs(i-2)*.08f),new Vector2(.16f,.36f),accent,11,true);
                break;
            case 7: // Firewall: a living segmented gate.
                Piece(root,"Firewall tower",Vector2.zero,new Vector2(1.22f,1.85f),dark,13);
                for(int i=0;i<4;i++)Piece(root,"Firewall armor plate",new Vector2(0,.63f-i*.42f),new Vector2(1.12f,.31f),i%2==0?accent:new Color(.28f,.32f,.46f),14);
                Piece(root,"Firewall status slit",new Vector2(0,.1f),new Vector2(.13f,.52f),Color.white,15);
                for(int side=-1;side<=1;side+=2)for(int i=0;i<3;i++)CombatArt.Spike(root,new Vector2(side*.78f,.55f-i*.55f),new Vector2(.37f,.68f),side*90,accent,12);
                break;
            case 8: // Cipher serpent: a winding chain with a distinct head.
                for(int i=0;i<5;i++){float x=-.9f+i*.45f;float y=Mathf.Sin(i*.9f)*.48f;Piece(root,"Cipher coil",new Vector2(x,y),new Vector2(.62f,.62f),i==4?accent:dark,13,true);Piece(root,"Cipher scale",new Vector2(x,y),new Vector2(.26f,.26f),accent,14,true);}
                Piece(root,"Cipher eye",new Vector2(1.02f,.12f),new Vector2(.16f,.16f),Color.white,16,true);
                CombatArt.Spike(root,new Vector2(1.42f,-.1f),new Vector2(.48f,.38f),90,accent,13);
                break;
            case 9: // SOC drone: a floating four-arm security sensor.
                Piece(root,"SOC drone chassis",Vector2.zero,new Vector2(1.05f,.88f),dark,13);
                Piece(root,"SOC sensor",Vector2.zero,new Vector2(.55f,.48f),accent,14,true);
                Piece(root,"SOC lens",Vector2.zero,new Vector2(.21f,.21f),Color.white,15,true);
                for(int side=-1;side<=1;side+=2)for(int vertical=-1;vertical<=1;vertical+=2)
                {Piece(root,"Drone arm",new Vector2(side*.78f,vertical*.58f),new Vector2(.72f,.12f),accent,12,false,vertical*side*35);Piece(root,"Drone rotor",new Vector2(side*1.08f,vertical*.82f),new Vector2(.30f,.3f),dark,13,true);}
                Piece(root,"Drone antenna",new Vector2(0,.7f),new Vector2(.1f,.55f),accent,12);
                break;
            default: // Zero Day: a dark eclipse surrounded by broken rings.
                Piece(root,"Eclipse shadow",Vector2.zero,new Vector2(1.65f,1.65f),dark,13,true);
                Piece(root,"Eclipse core",new Vector2(.18f,.08f),new Vector2(.94f,1.08f),accent,14,true);
                Piece(root,"Eclipse void",new Vector2(.38f,.1f),new Vector2(.55f,.75f),dark,15,true);
                orbit=new GameObject("Broken eclipse ring").transform;orbit.SetParent(root,false);
                for(int i=0;i<6;i++){float a=i*Mathf.PI/3;Piece(orbit,"Eclipse fragment",new Vector2(Mathf.Cos(a),Mathf.Sin(a))*1.18f,new Vector2(.5f,.16f),accent,12,false,a*Mathf.Rad2Deg);}
                break;
        }
    }

    public void EnterPhaseTwo()
    {
        if(phaseAura!=null)phaseAura.SetActive(true);
        for(int i=0;i<8;i++){float a=i*Mathf.PI/4;CombatArt.Spike(transform,new Vector2(Mathf.Cos(a),Mathf.Sin(a))*1.4f,new Vector2(.42f,.78f),a*Mathf.Rad2Deg,accent,17);}
    }

    void Update()
    {
        if(FinalBoss.Instance==null||FinalBoss.Instance.Defeated)return;
        if(orbit!=null)orbit.Rotate(0,0,Time.deltaTime*(FinalBoss.Instance.IsPhaseTwo?78f:24f));
        if(phaseAura!=null&&phaseAura.activeSelf){float pulse=1f+Mathf.Sin(Time.time*7f)*.07f;phaseAura.transform.localScale=Vector3.one*(3.55f*pulse);}
    }
}
