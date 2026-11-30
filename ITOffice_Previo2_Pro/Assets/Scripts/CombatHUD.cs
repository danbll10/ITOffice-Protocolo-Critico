using UnityEngine;
using UnityEngine.UI;
public class CombatHUD : MonoBehaviour
{
    public static CombatHUD Instance {get;private set;}
    PlayerController player;GameObject panel,lifePanel;Image[] cards=new Image[3],weaponIcons=new Image[3],hearts=new Image[4],edges=new Image[4];
    Text[] ammo=new Text[3];Text shieldCount,empCount;Image shieldIcon,empIcon;RectTransform shieldBar,empBar,stamina;
    float hitTime,blockedTime;static Sprite[] symbols=new Sprite[7];
    public static void Attach(Transform canvas,PlayerController p){var g=new GameObject("Combat HUD driver");g.transform.SetParent(canvas,false);var hud=g.AddComponent<CombatHUD>();hud.player=p;hud.Build(canvas);}
    void Awake(){Instance=this;}
    public void DamagePulse(){hitTime=.65f;}
    public void BlockPulse(){blockedTime=.32f;}
    static Image Rect(Transform parent,string name,Vector2 anchor,Vector2 pivot,Vector2 pos,Vector2 size,Color color){
        var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=anchor;r.pivot=pivot;r.anchoredPosition=pos;r.sizeDelta=size;
        var image=g.GetComponent<Image>();image.sprite=RuntimeSprite.Rounded;image.color=color;image.raycastTarget=false;return image;
    }
    static Text Label(Transform parent,Vector2 pos,Vector2 size,int fontSize,string message,Color color){
        var g=new GameObject("Readout",typeof(RectTransform),typeof(Text));g.transform.SetParent(parent,false);var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=pos;r.sizeDelta=size;
        var t=g.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=fontSize;t.fontStyle=FontStyle.Bold;t.text=message;t.color=color;t.raycastTarget=false;t.alignment=TextAnchor.MiddleCenter;return t;
    }
    static Image Icon(Transform parent,int kind,Vector2 pos,Vector2 size,Color color){var i=Rect(parent,"Symbol",new Vector2(0,1),new Vector2(0,1),pos,size,color);i.sprite=Symbol(kind);i.preserveAspect=true;return i;}
    static Sprite Symbol(int kind){
        if(symbols[kind]!=null)return symbols[kind];var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);texture.filterMode=FilterMode.Bilinear;
        for(int y=0;y<64;y++)for(int x=0;x<64;x++){
            float u=(x+.5f)/64,v=(y+.5f)/64;bool on=false;
            if(kind<=2){
                on=u>.12f&&u<.90f&&v>.48f&&v<.65f;
                on|=u>.22f&&u<.39f&&v>.21f&&v<.52f;
                if(kind==0)on|=u>.17f&&u<.70f&&v>.65f&&v<.74f;
                if(kind==1){on|=u>.35f&&u<.90f&&v>.70f&&v<.78f;on|=u>.05f&&u<.24f&&v>.30f&&v<.57f;}
                if(kind==2){on|=u>.04f&&u<.20f&&v>.37f&&v<.65f;on|=u>.40f&&u<.59f&&v>.26f&&v<.48f;on|=u>.44f&&u<.65f&&v>.67f&&v<.77f;}
            } else if(kind==3){on=v>.13f&&v<.88f&&Mathf.Abs(u-.5f)<(v<.48f?(v-.08f)*.9f:.36f);}
            else if(kind==4){on=Inside(new Vector2(u,v),new[]{new Vector2(.56f,.96f),new Vector2(.17f,.43f),new Vector2(.45f,.43f),new Vector2(.34f,.06f),new Vector2(.83f,.61f),new Vector2(.55f,.61f)});}
            else if(kind==5){float a=(u-.5f)*2.5f,b=(v-.47f)*2.5f;float q=a*a+b*b- .72f;on=q*q*q-a*a*b*b*b<0;}
            else on=u>.33f&&u<.67f&&v>.12f&&v<.74f || v>=.74f&&v<.94f&&Mathf.Abs(u-.5f)<(.94f-v)*.85f;
            texture.SetPixel(x,y,on?Color.white:Color.clear);
        }
        texture.Apply();symbols[kind]=Sprite.Create(texture,new Rect(0,0,64,64),Vector2.one*.5f,64);return symbols[kind];
    }
    static bool Inside(Vector2 point,Vector2[] polygon){bool inside=false;for(int i=0,j=polygon.Length-1;i<polygon.Length;j=i++)if((polygon[i].y>point.y)!=(polygon[j].y>point.y)&&point.x<(polygon[j].x-polygon[i].x)*(point.y-polygon[i].y)/(polygon[j].y-polygon[i].y)+polygon[i].x)inside=!inside;return inside;}
    void Build(Transform canvas){
        panel=Rect(canvas,"Equipment cards",Vector2.one,Vector2.one,new Vector2(-20,-116),new Vector2(252,177),Color.clear).gameObject;
        Color ink=new Color(.025f,.055f,.09f,.86f),teal=new Color(.4f,.95f,.85f);
        for(int n=0;n<3;n++){
            cards[n]=Rect(panel.transform,"Weapon card "+n,new Vector2(0,1),new Vector2(0,1),new Vector2(n*86,0),new Vector2(80,86),ink);
            Label(cards[n].transform,new Vector2(3,-2),new Vector2(15,19),12,(n+1).ToString(),Color.white);
            weaponIcons[n]=Icon(cards[n].transform,n,new Vector2(17,-3),new Vector2(51,33),teal);
            Icon(cards[n].transform,6,new Vector2(8,-43),new Vector2(15,24),new Color(.9f,.77f,.4f));
            ammo[n]=Label(cards[n].transform,new Vector2(25,-35),new Vector2(51,35),27,"—",Color.white);
            Label(cards[n].transform,new Vector2(2,-68),new Vector2(76,14),10,new[]{"PISTOLA","ESCOPETA","RIFLE"}[n],new Color(.68f,.76f,.8f));
        }
        var shield=Rect(panel.transform,"Shield card",new Vector2(0,1),new Vector2(0,1),new Vector2(0,-94),new Vector2(123,57),ink);
        shieldIcon=Icon(shield.transform,3,new Vector2(10,-8),new Vector2(34,34),Color.cyan);shieldCount=Label(shield.transform,new Vector2(46,-7),new Vector2(42,35),27,"0",Color.white);
        Label(shield.transform,new Vector2(94,-6),new Vector2(22,25),15,"Q",teal);
        shieldBar=Rect(shield.transform,"Recharge",new Vector2(0,0),new Vector2(0,0),new Vector2(8,5),new Vector2(107,3),Color.cyan).rectTransform;
        var emp=Rect(panel.transform,"EMP card",new Vector2(0,1),new Vector2(0,1),new Vector2(129,-94),new Vector2(123,57),ink);
        empIcon=Icon(emp.transform,4,new Vector2(10,-8),new Vector2(34,34),new Color(.8f,.55f,1));empCount=Label(emp.transform,new Vector2(46,-7),new Vector2(42,35),27,"0",Color.white);
        Label(emp.transform,new Vector2(94,-6),new Vector2(22,25),15,"F",teal);
        empBar=Rect(emp.transform,"Recharge",new Vector2(0,0),new Vector2(0,0),new Vector2(8,5),new Vector2(107,3),new Color(.8f,.55f,1)).rectTransform;
        Label(panel.transform,new Vector2(0,-155),new Vector2(55,18),10,"SHIFT",teal);
        var track=Rect(panel.transform,"Stamina track",new Vector2(0,1),new Vector2(0,1),new Vector2(60,-162),new Vector2(192,5),ink);
        stamina=Rect(track.transform,"Stamina",new Vector2(0,.5f),new Vector2(0,.5f),Vector2.zero,new Vector2(192,5),teal).rectTransform;
        lifePanel=Rect(canvas,"Health hearts",new Vector2(0,1),new Vector2(0,1),new Vector2(34,-116),new Vector2(132,28),Color.clear).gameObject;
        for(int n=0;n<4;n++)hearts[n]=Icon(lifePanel.transform,5,new Vector2(n*32,0),new Vector2(27,25),new Color(1,.35f,.42f));
        for(int n=0;n<4;n++){
            edges[n]=Rect(canvas,"Damage edge",Vector2.zero,Vector2.zero,Vector2.zero,Vector2.zero,Color.clear);
            var r=edges[n].rectTransform;r.anchorMin=n==0?new Vector2(0,0):n==1?new Vector2(.99f,0):n==2?new Vector2(0,.985f):Vector2.zero;
            r.anchorMax=n==0?new Vector2(.01f,1):n==1?Vector2.one:n==2?Vector2.one:new Vector2(1,.015f);r.offsetMin=r.offsetMax=Vector2.zero;
        }
        panel.SetActive(false);lifePanel.SetActive(false);
    }
    void Update(){
        var hud=GameHUDManager.Instance;bool visible=hud!=null&&hud.GameStarted&&GameSession.IsRunActive;
        panel.SetActive(visible);lifePanel.SetActive(visible);
        hitTime=Mathf.Max(0,hitTime-Time.unscaledDeltaTime);blockedTime=Mathf.Max(0,blockedTime-Time.unscaledDeltaTime);
        foreach(var e in edges)e.color=hitTime>0?new Color(1,.15f,.2f,hitTime/.65f*.7f):new Color(.2f,.9f,1,blockedTime/.32f*.45f);
        if(player==null)return;
        for(int n=0;n<3;n++){
            bool selected=player.HasGun&&player.SelectedWeapon==n;
            cards[n].color=selected?new Color(.055f,.25f,.29f,.95f):new Color(.025f,.055f,.09f,.86f);
            weaponIcons[n].color=player.Unlocked[n]?(selected?new Color(.45f,1,.85f):new Color(.65f,.75f,.8f)):new Color(.25f,.32f,.37f);
            ammo[n].text=player.Unlocked[n]?player.Ammo[n].ToString():"—";
            ammo[n].color=player.Unlocked[n]&&player.Ammo[n]<=5?new Color(1,.35f,.25f):Color.white;
        }
        shieldCount.text=player.ShieldCharges.ToString();empCount.text=player.EmpCharges.ToString();
        shieldIcon.color=player.ShieldActive?Color.white:player.ShieldCharges>0?Color.cyan:new Color(.25f,.35f,.4f);
        empIcon.color=player.EmpCharges>0?new Color(.8f,.55f,1):new Color(.25f,.35f,.4f);
        shieldBar.localScale=new Vector3(player.ShieldCharges>0||player.ShieldActive?1-Mathf.Clamp01(player.ShieldCooldownRemaining/Mathf.Max(.01f,player.shieldCooldown)):0,1,1);
        empBar.localScale=new Vector3(player.EmpCharges>0?1-Mathf.Clamp01(player.EmpCooldownRemaining/Mathf.Max(.01f,player.empCooldown)):0,1,1);
        stamina.localScale=new Vector3(player.Stamina01,1,1);
        for(int n=0;n<4;n++){hearts[n].color=n<GameSession.Lives?new Color(1,.35f,.42f):new Color(.24f,.25f,.3f);hearts[n].transform.localScale=Vector3.one*(1+hitTime*.28f);}
    }
    void OnDestroy(){if(Instance==this)Instance=null;}
}
