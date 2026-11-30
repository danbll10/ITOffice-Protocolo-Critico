using UnityEngine;
public class FinalBoss : MonoBehaviour
{
    public static FinalBoss Instance {get;private set;}
    public int health, maxHealth;
    float cycle, flash, elapsed, angle, laserHold, dashTimer, dashCooldown; Vector2 dashDirection; int volleys; Vector2 home;
    Transform player; SpriteRenderer core; BossVisual visual; bool phaseTwo;
    public bool Defeated {get{return health<=0;}}
    public bool IsPhaseTwo {get{return phaseTwo;}}
    public float Health01 {get{return maxHealth==0?0:(float)health/maxHealth;}}
    static readonly string[] Names={"GUSANO / BREACH","RANSOMWARE / LOCKDOWN","CENTINELA / ROOTKIT","GUARDIÁN / BACKUP","QUIMERA / SANDBOX","NUBE SOMBRA / ACCESS","MURALLA / FIREWALL","CRIPTO / CIPHER","ORÁCULO / SOC","NÚCLEO / ZERO DAY"};
    public string BossName {get{return Names[Mathf.Clamp(GameSession.Level-1,0,Names.Length-1)];}}
    public string Status {get{return BossName+(Defeated?"  — ELIMINADO":phaseTwo?"  ·  FASE II  ·  "+health+" / "+maxHealth:"  ·  "+health+" / "+maxHealth);}}
    public static void Spawn() {
        var g=new GameObject("Malware boss - " + GameSession.Level);g.transform.position=new Vector3(0,GameSession.Level==1?4:2.8f,0);
        var b=g.AddComponent<FinalBoss>();b.maxHealth=70+GameSession.Level*24;b.health=b.maxHealth;
        b.core=MotionDesign.Shape(g.transform,"Core glow",Vector2.zero,Vector2.one*2,new Color(.8f,.1f,.2f,.35f),10,false).GetComponent<SpriteRenderer>();
        BossVisual.Build(g.transform);
        b.visual=g.GetComponent<BossVisual>();
        var c=g.AddComponent<CircleCollider2D>();c.radius=.8f;c.isTrigger=true;
    }
    void Awake(){Instance=this;}
    void Start(){home=transform.position;var p=GameObject.FindGameObjectWithTag("Player");if(p!=null)player=p.transform;}
    void Update() {
        if(Defeated || player==null || GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove)return;
        elapsed+=Time.deltaTime;
        laserHold-=Time.deltaTime;
        // Each boss has a distinct movement identity; dash attacks use a short tell.
        int lv=GameSession.Level;
        dashCooldown-=Time.deltaTime;
        Vector2 current=transform.position;
        Vector2 target=home;
        float speed=phaseTwo?3.7f:2.5f;
        switch(lv)
        {
            case 1: target=home+new Vector2(Mathf.Sin(elapsed*1.1f)*2.1f,0);break;
            case 2: target=home+new Vector2(Mathf.Sin(elapsed*.7f)*1.2f,Mathf.Cos(elapsed*.9f)*.8f);break;
            case 3: target=home+new Vector2(Mathf.Sin(elapsed*2.2f)*3.1f,Mathf.Cos(elapsed*1.5f)*1.1f);speed*=1.25f;break;
            case 4: target=home+new Vector2(Mathf.Sin(elapsed*.6f)*1.0f,0);speed*=.7f;break;
            case 5: target=home+new Vector2(Mathf.Sin(elapsed*2.3f)*3.6f,Mathf.Sin(elapsed*1.3f)*1.3f);speed*=1.4f;break;
            case 6: target=(Vector2)player.position+new Vector2(Mathf.Sin(elapsed)*2.5f,2.7f);speed*=.85f;break;
            case 7: target=home+new Vector2(Mathf.Sin(elapsed*1.7f)*4.0f,Mathf.Cos(elapsed*.5f)*.5f);break;
            case 8: target=home+new Vector2(Mathf.Cos(elapsed*1.4f)*3.0f,Mathf.Sin(elapsed*1.4f)*2.1f);speed*=1.2f;break;
            case 9: target=(Vector2)player.position+new Vector2(Mathf.Sin(elapsed*1.9f)*2.0f,3.0f);speed*=1.15f;break;
            case 10: target=home+new Vector2(Mathf.Sin(elapsed*2.0f)*4.0f,Mathf.Cos(elapsed*1.3f)*1.8f);speed*=1.45f;break;
        }
        bool dashingBoss=(lv==3||lv==5||lv==7||lv==9||lv==10);
        if(dashingBoss&&dashCooldown<=0&&dashTimer<=0&&Vector2.Distance(current,player.position)<9f)
        {
            dashDirection=((Vector2)player.position-current).normalized;
            dashTimer=phaseTwo?.40f:.28f;
            dashCooldown=phaseTwo?3.2f:4.8f;
            flash=.3f;
        }
        if(dashTimer>0){dashTimer-=Time.deltaTime;target=current+dashDirection*7f;speed=phaseTwo?13f:10f;}
        if(laserHold<=0)
        {
            Vector2 next=Vector2.MoveTowards(current,target,Time.deltaTime*speed);
            bool blocked=false;
            foreach(var wall in Physics2D.OverlapCircleAll(next,.86f))
                if(!wall.isTrigger && wall.GetComponent<PlayerController>()==null && wall.GetComponent<MalwareEnemy>()==null)blocked=true;
            if(!blocked)transform.position=next;
        }
        cycle+=Time.deltaTime;flash-=Time.deltaTime;
        float period=Mathf.Clamp(2.55f-GameSession.Level*.07f,1.75f,2.5f)*(phaseTwo ? .72f : 1f);
        core.color=flash>0?Color.white:cycle>period-.7f?new Color(1,.75f,.2f,.8f):phaseTwo?new Color(.95f,.18f,.55f,.65f):new Color(.8f,.1f,.2f,.35f);
        core.transform.localScale=Vector3.one*(2+Mathf.Sin(Time.time*5)*.12f);
        if(cycle<period)return;cycle=0;
        Vector2 aim=((Vector2)player.position-(Vector2)transform.position).normalized;
        float a=Mathf.Atan2(aim.y,aim.x);
        volleys++;
        Attack(a);
    }
    void Attack(float aim)
    {
        int level=GameSession.Level;
        bool useLaser=(level==2||level==4||level==7||level==10)?volleys%2==0:phaseTwo&&volleys%3==0;
        if(useLaser&&laserHold<=0)
        {
            laserHold=phaseTwo?1.1f:1.5f;
            if(level==7||level==10){BossLaser.Spawn(transform.position,Vector2.up);BossLaser.Spawn(transform.position,Vector2.down);}
            else BossLaser.Spawn(transform.position,new Vector2(Mathf.Cos(aim),Mathf.Sin(aim)));
            if(phaseTwo&&level>=3){BossLaser.Spawn(transform.position,new Vector2(Mathf.Cos(aim+.42f),Mathf.Sin(aim+.42f)));BossLaser.Spawn(transform.position,new Vector2(Mathf.Cos(aim-.42f),Mathf.Sin(aim-.42f)));}
        }
        switch(level)
        {
            case 1: // Eye: precise fan aimed at the technician.
                int fan=phaseTwo?5:3;for(int i=0;i<fan;i++)Fire(aim+(i-(fan-1)*.5f)*.18f,phaseTwo?3.9f:3.2f);
                if(phaseTwo)DangerZone.Spawn(player.position);break;
            case 2: // Vault: four-way locking cross.
                angle+=phaseTwo?Mathf.PI/4:0;for(int i=0;i<4;i++)Fire(angle+i*Mathf.PI/2,3.0f);
                if(phaseTwo){for(int i=0;i<4;i++)Fire(angle+i*Mathf.PI/2+.22f,3.4f);DangerZone.Spawn(player.position);}break;
            case 3: // Spider: web spokes followed by a target burst.
                angle+=.2f;for(int i=0;i<8;i++)Fire(angle+i*Mathf.PI/4,2.7f);
                if(phaseTwo)for(int i=-1;i<=1;i++)Fire(aim+i*.14f,4.2f);break;
            case 4: // Shield: two narrow, deliberate shield-shaped fans.
                for(int i=-2;i<=2;i++)Fire(aim+i*(phaseTwo ? .12f : .18f),3.7f);
                if(phaseTwo){Fire(aim+.34f,3.2f);Fire(aim-.34f,3.2f);}break;
            case 5: // Chimera: three heads target three slightly different lanes.
                for(int i=-1;i<=1;i++)Fire(aim+i*(phaseTwo ? .34f : .22f),3.3f+i*.15f);
                if(phaseTwo)DangerZone.Spawn(player.position);break;
            case 6: // Cloud: slow drifting radial data nodes.
                angle+=.31f;for(int i=0;i<7;i++)Fire(angle+i*Mathf.PI*2/7,phaseTwo?3.1f:2.35f);
                if(phaseTwo)Fire(aim,4.3f);break;
            case 7: // Firewall: vertical and horizontal gate volleys.
                for(int i=0;i<5;i++)Fire(aim+(i-2)*.28f,3.4f);
                if(phaseTwo){for(int i=0;i<4;i++)Fire(i*Mathf.PI/2,3.2f);DangerZone.Spawn(player.position);}break;
            case 8: // Serpent: rotating spiral that changes angle each volley.
                angle+=phaseTwo ? .62f : .34f;for(int i=0;i<9;i++)Fire(angle+i*Mathf.PI*2/9,3.0f);
                if(phaseTwo)Fire(aim,4.1f);break;
            case 9: // Drone: a hexagonal pulse followed by tracking pings.
                angle+=Mathf.PI/6;for(int i=0;i<6;i++)Fire(angle+i*Mathf.PI/3,3.2f);
                if(phaseTwo)for(int i=-1;i<=1;i++)Fire(aim+i*.09f,4.5f);break;
            default: // Eclipse: paired rotating rings, then a broad second-phase burst.
                angle+=.24f;int count=phaseTwo?14:10;for(int i=0;i<count;i++)Fire(angle+i*Mathf.PI*2/count,3.1f);
                if(phaseTwo){for(int i=0;i<10;i++)Fire(-angle+i*Mathf.PI/5,2.8f);DangerZone.Spawn(player.position);}break;
        }
    }
    void OnTriggerStay2D(Collider2D other){if(GameHUDManager.Instance==null||!GameHUDManager.Instance.CanMove||Defeated)return;var p=other.GetComponent<PlayerController>();if(p!=null)p.TakeHit(transform.position);}
    void Fire(float a,float speed){BossProjectile.Spawn(transform.position,new Vector2(Mathf.Cos(a),Mathf.Sin(a)),speed);}
    public void Pulse(Vector2 origin,float radius){if(Vector2.Distance(origin,transform.position)<=radius+.65f)Damage(8);}
    public void Damage(int amount){
        if(Defeated)return;
        float before=Health01;health=Mathf.Max(0,health-amount);flash=.12f;
        if(!phaseTwo&&before>.5f&&Health01<=.5f)
        {
            phaseTwo=true;cycle=0;laserHold=0;
            if(visual!=null)visual.EnterPhaseTwo();
            if(GameHUDManager.Instance!=null)GameHUDManager.Instance.AnnounceBossPhaseTwo(BossName);
        }
        if(!Defeated)return;
        ITOfficeAudio.Sfx("boss_down");
        GameSession.Score+=750*GameSession.Level;
        foreach(var s in FindObjectsOfType<BossProjectile>())Destroy(s.gameObject);
        foreach(var ray in FindObjectsOfType<BossLaser>())Destroy(ray.gameObject);
        foreach(var z in FindObjectsOfType<DangerZone>())Destroy(z.gameObject);
        PickupSpark.Burst(transform.position,Color.red);
        foreach(var r in GetComponentsInChildren<SpriteRenderer>())r.color=new Color(.3f,.85f,.65f,.2f);
        GameHUDManager.Instance.ShowModal("AMENAZA ELIMINADA",BossName+" ha caído. Recoge las evidencias pendientes y calibra la terminal para avanzar.","CONTINUAR",null);
    }
}
