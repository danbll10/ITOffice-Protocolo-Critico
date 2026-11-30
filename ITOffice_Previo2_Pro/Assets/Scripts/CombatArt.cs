using UnityEngine;
public static class CombatArt
{
    static Sprite triangle;
    public static GameObject Spike(Transform parent, Vector2 pos, Vector2 size, float angle, Color color, int order)
    {
        if(triangle==null) {
            Texture2D t=new Texture2D(64,64); t.filterMode=FilterMode.Bilinear;
            for(int y=0;y<64;y++) for(int x=0;x<64;x++) t.SetPixel(x,y,Mathf.Abs(x-31.5f)<(64-y)*.5f?Color.white:Color.clear);
            t.Apply(); triangle=Sprite.Create(t,new Rect(0,0,64,64),Vector2.one*.5f,64);
        }
        GameObject g=MotionDesign.Shape(parent,"Corruption spike",pos,size,color,order);
        g.GetComponent<SpriteRenderer>().sprite=triangle; g.transform.localRotation=Quaternion.Euler(0,0,angle); return g;
    }
    public static void Malware(Transform root, bool boss)
    {
        Color red=new Color(1,.13f,.24f), dark=new Color(.13f,.035f,.12f);
        if(boss && GameSession.Level==1)red=new Color(.55f,1,.15f);
        if(boss && GameSession.Level==2)red=new Color(.85f,.15f,1);
        float scale=boss?(GameSession.Level==1?1.25f:GameSession.Level==2?1.45f:1.7f):1;
        GameObject rig=new GameObject("Malware carapace");rig.transform.SetParent(root,false);rig.transform.localScale=Vector3.one*scale;
        MotionDesign.Shape(rig.transform,"Armored skull",Vector2.zero,new Vector2(.96f,.88f),dark,12);
        for(int side=-1;side<=1;side+=2) {
            Spike(rig.transform,new Vector2(side*.35f,.54f),new Vector2(.30f,.65f),side*-25,red,11);
            var eye=MotionDesign.Shape(rig.transform,"Angry eye",new Vector2(side*.22f,.12f),new Vector2(.30f,.10f),red,14);
            eye.transform.localRotation=Quaternion.Euler(0,0,side*22);
            for(int n=0;n<3;n++) {
                var claw=Spike(rig.transform,new Vector2(side*(.64f+n*.07f),.25f-n*.3f),new Vector2(.18f,.60f),side*(55+n*20),red,11);
                claw.AddComponent<FloatingAccent>().amount=.025f;
            }
        }
        MotionDesign.Shape(rig.transform,"Mouth",new Vector2(0,-.23f),new Vector2(.56f,.17f),Color.black,13);
        for(int n=0;n<5;n++) Spike(rig.transform,new Vector2(-.22f+n*.11f,-.23f),new Vector2(.08f,.13f),180,new Color(1,.82f,.70f),14);
        rig.AddComponent<FloatingAccent>().amount=boss?.045f:.025f;
        if(!boss)root.gameObject.AddComponent<MalwareAnimation>();
    }
}
