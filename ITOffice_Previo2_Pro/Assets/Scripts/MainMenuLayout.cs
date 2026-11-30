using System;
using UnityEngine;
using UnityEngine.UI;
public class MainMenuLayout : MonoBehaviour
{
    RectTransform area,column;Image shade;Vector2 lastSize;
    public static void Create(Transform parent,Action start, Action<int> selectChapter){
        var g=new GameObject("Responsive menu",typeof(RectTransform));g.transform.SetParent(parent,false);
        var r=g.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
        var m=g.AddComponent<MainMenuLayout>();m.area=r;m.Build(start,selectChapter);
    }
    static RectTransform Region(Transform parent,string name,Vector2 min,Vector2 max){
        var g=new GameObject(name,typeof(RectTransform));g.transform.SetParent(parent,false);var r=g.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;return r;
    }
    static Text Text(Transform parent,string content,float bottom,float top,int size,Color color){
        var r=Region(parent,"Menu text",new Vector2(0,bottom),new Vector2(1,top));var t=r.gameObject.AddComponent<Text>();
        t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=content;t.fontSize=size;t.color=color;t.fontStyle=FontStyle.Bold;t.alignment=TextAnchor.MiddleLeft;
        t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;t.resizeTextForBestFit=true;t.resizeTextMinSize=10;t.resizeTextMaxSize=size;t.raycastTarget=false;return t;
    }
    void Build(Action start, Action<int> selectChapter){
        shade=Region(transform,"Contrast layer",Vector2.zero,Vector2.one).gameObject.AddComponent<Image>();shade.raycastTarget=false;
        column=Region(transform,"Vertical menu column",new Vector2(.075f,.07f),new Vector2(.43f,.93f));
        Color teal=new Color(.4f,.92f,.85f);
        Text(column,"AVENTURA DE CIBERSEGURIDAD\nTRES SECTORES · UNA MISIÓN",.89f,1,14,teal);
        Text(column,"IT\nOFFICE",.59f,.87f,64,Color.white);
        Text(column,"PROTOCOLO\nCRÍTICO",.44f,.58f,25,teal);
        var intro=Text(column,"La red ha caído.\nTú eres la última defensa.",.30f,.43f,20,new Color(.87f,.92f,.96f));intro.fontStyle=FontStyle.Normal;
        var b=Region(column,"Start campaign",new Vector2(0,.205f),new Vector2(.90f,.29f));var bg=b.gameObject.AddComponent<Image>();bg.sprite=RuntimeSprite.Rounded;bg.color=new Color(.04f,.5f,.45f);
        var button=b.gameObject.AddComponent<Button>();button.targetGraphic=bg;button.onClick.AddListener(()=>{ITOfficeAudio.Sfx("menu_click");start();});
        var label=Text(b,"JUGAR / CONTINUAR",.05f,.95f,18,Color.white);label.alignment=TextAnchor.MiddleCenter;
        var chapterArea=Region(column,"Chapter selection button",new Vector2(0,.075f),new Vector2(.90f,.16f));
        var chapterBg=chapterArea.gameObject.AddComponent<Image>();chapterBg.sprite=RuntimeSprite.Rounded;chapterBg.color=new Color(.07f,.17f,.25f);
        var chapterButton=chapterArea.gameObject.AddComponent<Button>();chapterButton.targetGraphic=chapterBg;
        chapterButton.onClick.AddListener(()=>{ITOfficeAudio.Sfx("menu_click");ShowChapterPicker(selectChapter);});
        var chapterLabel=Text(chapterArea,"SELECCIONAR CAPÍTULO  1–10",0,1,16,Color.white);chapterLabel.alignment=TextAnchor.MiddleCenter;
        var controls=Text(column,"WASD mover · SHIFT correr\nRATÓN disparar · 1/2/3 armas\nQ escudo · F EMP · E interactuar",0,.14f,13,new Color(.68f,.78f,.84f));controls.fontStyle=FontStyle.Normal;
        Layout();
    }
    void ShowChapterPicker(Action<int> onSelect){
        var overlay=Region(area,"Chapter picker overlay",Vector2.zero,Vector2.one);
        var dark=overlay.gameObject.AddComponent<Image>();dark.color=new Color(.01f,.025f,.05f,.97f);
        var panel=Region(overlay,"Chapter picker panel",new Vector2(.15f,.09f),new Vector2(.85f,.91f));
        var title=Text(panel,"ELIGE TU CAPÍTULO",.88f,.99f,30,new Color(.4f,.92f,.85f));title.alignment=TextAnchor.MiddleCenter;
        var hint=Text(panel,"Acceso libre a los 10 capítulos · La historia aparece antes del combate",.78f,.88f,16,Color.white);hint.alignment=TextAnchor.MiddleCenter;
        for(int i=0;i<GameSession.MaxLevels;i++){
            int chapter=i+1;
            int row=i/5,col=i%5;
            float x0=.025f+col*.195f;
            float y1=.74f-row*.29f;
            var slot=Region(panel,"Chapter "+chapter,new Vector2(x0,y1-.23f),new Vector2(x0+.17f,y1));
            var bg=slot.gameObject.AddComponent<Image>();bg.sprite=RuntimeSprite.Rounded;bg.color=new Color(.04f,.30f,.34f);
            var button=slot.gameObject.AddComponent<Button>();button.targetGraphic=bg;
            button.onClick.AddListener(()=>{ITOfficeAudio.Sfx("menu_click");onSelect(chapter);});
            var label=Text(slot,"NIVEL\n"+chapter,0,1,20,Color.white);label.alignment=TextAnchor.MiddleCenter;
        }
        var back=Region(panel,"Back",new Vector2(.32f,.015f),new Vector2(.68f,.12f));
        var backBg=back.gameObject.AddComponent<Image>();backBg.sprite=RuntimeSprite.Rounded;backBg.color=new Color(.22f,.27f,.34f);
        var backButton=back.gameObject.AddComponent<Button>();backButton.targetGraphic=backBg;backButton.onClick.AddListener(()=>{ITOfficeAudio.Sfx("menu_click");Destroy(overlay.gameObject);});
        var backLabel=Text(back,"VOLVER",0,1,16,Color.white);backLabel.alignment=TextAnchor.MiddleCenter;
    }
    void LateUpdate(){if(area.rect.size!=lastSize)Layout();}
    void Layout(){
        if(column==null)return;lastSize=area.rect.size;if(lastSize.x<1||lastSize.y<1)return;
        bool narrow=lastSize.x/lastSize.y<1.4f;
        float left=narrow?.10f:.075f;float width=narrow?.80f:.36f;
        // Use actual Canvas coordinates and anchors; never Screen pixels for UI widths.
        width=Mathf.Min(width,460f/lastSize.x);
        if(narrow)left=(1-width)*.5f;
        column.anchorMin=new Vector2(left,.07f);column.anchorMax=new Vector2(left+width,.93f);
        shade.color=new Color(.01f,.025f,.05f,narrow?.68f:.12f);
    }
}
