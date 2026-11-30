using UnityEngine;
using UnityEngine.UI;

// Articulated vector characters: animation changes the artwork, never the physics root.
public class MotionDesign : MonoBehaviour
{
    public Transform leftArm, rightArm, leftLeg, rightLeg, torso;
    private Vector3 lastPosition;
    private float gait, hurt;
    private float hitSide;
    private Color[] originalColors;
    public void ReactToHit(Vector2 source) {hurt=.48f;hitSide=source.x<transform.position.x?-1:1;}
    private SpriteRenderer[] art;
    private SpriteRenderer flashSource;
    public static GameObject Shape(Transform parent, string name, Vector2 pos, Vector2 size, Color color, int order, bool round = true)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1);
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = round ? RuntimeSprite.Rounded : RuntimeSprite.Circle;
        r.color = color; r.sortingOrder = order;
        return go;
    }
    public static void BuildPlayer(GameObject player)
    {
        // Keep an empty root renderer for the damage flash controller.
        player.GetComponent<SpriteRenderer>().sprite = null;
        GameObject rig = new GameObject("Animated agent");
        rig.transform.SetParent(player.transform, false);
        rig.transform.localScale = Vector3.one * 2.1f;
        MotionDesign anim = player.AddComponent<MotionDesign>();
        Color ink = new Color(.07f,.12f,.19f), suit = new Color(.13f,.65f,.65f);
        anim.leftLeg = Shape(rig.transform,"Left boot",new Vector2(-.17f,-.45f),new Vector2(.18f,.47f),ink,6).transform;
        anim.rightLeg = Shape(rig.transform,"Right boot",new Vector2(.17f,-.45f),new Vector2(.18f,.47f),ink,6).transform;
        anim.torso = Shape(rig.transform,"Jacket",Vector2.zero,new Vector2(.51f,.67f),suit,7).transform;
        Shape(rig.transform,"Vest",new Vector2(0,.03f),new Vector2(.27f,.52f),ink,8);
        Shape(rig.transform,"Badge",new Vector2(.21f,.14f),new Vector2(.10f,.14f),Color.white,9);
        anim.leftArm = Shape(rig.transform,"Left sleeve",new Vector2(-.33f,-.06f),new Vector2(.16f,.43f),suit,7).transform;
        anim.rightArm = Shape(rig.transform,"Right sleeve",new Vector2(.33f,-.06f),new Vector2(.16f,.43f),suit,7).transform;
        Shape(rig.transform,"Head",new Vector2(0,.49f),new Vector2(.40f,.48f),new Color(.90f,.67f,.47f),9,false);
        Shape(rig.transform,"Hair",new Vector2(-.02f,.69f),new Vector2(.43f,.17f),ink,10);
        Shape(rig.transform,"Backpack",new Vector2(-.24f,.05f),new Vector2(.2f,.52f),new Color(.06f,.14f,.23f),5);
        Shape(rig.transform,"Utility belt",new Vector2(0,-.25f),new Vector2(.53f,.09f),new Color(.09f,.12f,.17f),10);
        Shape(rig.transform,"Belt buckle",new Vector2(.02f,-.25f),new Vector2(.09f,.075f),new Color(.8f,.8f,.65f),11);
        Shape(rig.transform,"Shoulder armor",new Vector2(-.33f,.12f),new Vector2(.23f,.20f),new Color(.12f,.24f,.34f),10);
        Shape(rig.transform,"Orange insignia",new Vector2(-.33f,.14f),new Vector2(.15f,.04f),new Color(1,.55f,.2f),11);
        Color skin=new Color(.90f,.67f,.47f);
        Shape(rig.transform,"Neck",new Vector2(0,.29f),new Vector2(.16f,.18f),skin,8);
        Shape(anim.leftArm,"Left hand",new Vector2(0,-.53f),new Vector2(.9f,.35f),skin,9,false);
        Shape(anim.rightArm,"Right hand",new Vector2(0,-.53f),new Vector2(.9f,.35f),skin,9,false);
        for(int side=-1;side<=1;side+=2) {
            Shape(rig.transform,"Ear",new Vector2(side*.21f,.48f),new Vector2(.09f,.13f),skin,9,false);
            Shape(rig.transform,"Eye",new Vector2(side*.09f,.52f),new Vector2(.045f,.055f),ink,11,false);
            Shape(rig.transform,"Brow",new Vector2(side*.09f,.58f),new Vector2(.09f,.025f),ink,11);
        }
        Shape(rig.transform,"Nose",new Vector2(0,.46f),new Vector2(.045f,.07f),new Color(.73f,.47f,.32f),11);
        Shape(rig.transform,"Mouth",new Vector2(0,.38f),new Vector2(.11f,.025f),new Color(.45f,.24f,.20f),11);
        Shape(rig.transform,"Headset",new Vector2(.23f,.52f),new Vector2(.08f,.22f),ink,12);
        Shape(rig.transform,"Microphone",new Vector2(.17f,.37f),new Vector2(.17f,.025f),ink,12);
    }
    void Start() { lastPosition = transform.position; flashSource=GetComponent<SpriteRenderer>(); art=torso.parent.GetComponentsInChildren<SpriteRenderer>(); originalColors=new Color[art.Length];for(int i=0;i<art.Length;i++)originalColors[i]=art[i].color; }
    void LateUpdate()
    {
        if (torso == null) return;
        hurt=Mathf.Max(0,hurt-Time.unscaledDeltaTime);
        float recoil=hurt/.48f;
        torso.parent.localRotation=Quaternion.Euler(0,0,hitSide*18*recoil);
        torso.parent.localScale=new Vector3(2.1f*(1+.15f*recoil),2.1f*(1-.12f*recoil),2.1f);
        for(int i=0;i<art.Length;i++) {
            art[i].enabled=true;
            Color c=Color.Lerp(originalColors[i],hurt>.32f?Color.white:new Color(1,.16f,.22f),recoil);
            c.a=flashSource.enabled?1:.42f;art[i].color=c;
        }
        float speed = (transform.position-lastPosition).magnitude / Mathf.Max(Time.deltaTime,.001f);
        lastPosition = transform.position;
        bool moving = speed > .12f && GameHUDManager.Instance != null && GameHUDManager.Instance.CanMove;
        gait += Time.deltaTime * (moving ? 13f + speed : 2f);
        float swing = moving ? Mathf.Sin(gait) : 0f;
        leftLeg.localRotation = Quaternion.Euler(0,0,swing*25f);
        rightLeg.localRotation = Quaternion.Euler(0,0,-swing*25f);
        leftArm.localRotation = Quaternion.Euler(0,0,-swing*24f-50*recoil);
        rightArm.localRotation = Quaternion.Euler(0,0,swing*24f+50*recoil);
        torso.localPosition = new Vector3(0, moving ? Mathf.Abs(swing)*.055f : Mathf.Sin(gait)*.018f,0);
    }
}

