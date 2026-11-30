using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>ESC pauses gameplay, its clock, physics and all audio. Uses unscaled UI input.</summary>
public class PauseMenuController : MonoBehaviour
{
    public bool IsPaused { get; private set; }
    private GameObject overlay, chapterPanel, buttonPanel;
    private Func<bool> canPause;
    private Action<int> selectChapter;
    private Action returnToMenu;
    private static readonly Color Teal = new Color(.29f,.89f,.82f);

    public void Initialize(Transform canvas, Func<bool> allowed, Action<int> select, Action menu)
    {
        canPause = allowed;
        selectChapter = select;
        returnToMenu = menu;
        overlay = new GameObject("ESC Pause Menu",typeof(RectTransform),typeof(Image));
        overlay.transform.SetParent(canvas,false);
        RectTransform root = overlay.GetComponent<RectTransform>();
        root.anchorMin=Vector2.zero;root.anchorMax=Vector2.one;root.offsetMin=root.offsetMax=Vector2.zero;
        overlay.GetComponent<Image>().color=new Color(.005f,.02f,.04f,.91f);
        buttonPanel=Container(overlay.transform,"Pause actions",new Vector2(.24f,.16f),new Vector2(.76f,.84f));
        Text(buttonPanel.transform,"PROTOCOLO EN PAUSA",new Vector2(0,.82f),new Vector2(1,1),32,Teal);
        Text(buttonPanel.transform,"Pulsa ESC para reanudar",new Vector2(0,.72f),new Vector2(1,.82f),16,Color.white);
        Button(buttonPanel.transform,"REANUDAR PARTIDA",.53f,.68f,Resume);
        Button(buttonPanel.transform,"SELECCIONAR CAPÍTULO",.33f,.48f,ShowChapters);
        Button(buttonPanel.transform,"VOLVER AL MENÚ PRINCIPAL",.13f,.28f,GoToMenu);
        chapterPanel=Container(overlay.transform,"Chapter selection",new Vector2(.13f,.08f),new Vector2(.87f,.92f));
        Text(chapterPanel.transform,"SELECCIONAR CAPÍTULO",new Vector2(0,.84f),new Vector2(1,1),28,Teal);
        Text(chapterPanel.transform,"Selecciona el nivel al que quieres ir",new Vector2(0,.76f),new Vector2(1,.86f),16,Color.white);
        for(int i=0;i<10;i++)
        {
            int chapter=i+1;
            int row=i/5,col=i%5;
            float left=.025f+col*.195f;
            float top=.72f-row*.30f;
            Button(chapterPanel.transform,"CAPÍTULO "+chapter,top-.23f,top,()=>ChangeChapter(chapter),left,left+.17f);
        }
        Button(chapterPanel.transform,"VOLVER",.015f,.12f,()=>{chapterPanel.SetActive(false);buttonPanel.SetActive(true);},.32f,.68f);
        overlay.SetActive(false);
    }

    private void Update()
    {
        if(!Input.GetKeyDown(KeyCode.Escape)) return;
        if(IsPaused) { if(chapterPanel.activeSelf) {chapterPanel.SetActive(false);buttonPanel.SetActive(true);} else Resume(); }
        else if(canPause!=null && canPause()) Open();
    }
    private void Open()
    {
        if(IsPaused)return;
        IsPaused=true;
        buttonPanel.SetActive(true);chapterPanel.SetActive(false);
        overlay.SetActive(true);overlay.transform.SetAsLastSibling();
        Time.timeScale=0f;
        AudioListener.pause=true;
    }
    private void Resume()
    {
        if(!IsPaused)return;
        Time.timeScale=1f;
        AudioListener.pause=false;
        IsPaused=false;
        overlay.SetActive(false);
    }
    private void ShowChapters(){ITOfficeAudio.Sfx("menu_click");buttonPanel.SetActive(false);chapterPanel.SetActive(true);}
    private void ChangeChapter(int chapter){Resume();ITOfficeAudio.Sfx("menu_click");selectChapter?.Invoke(chapter);}
    private void GoToMenu(){Resume();ITOfficeAudio.Sfx("menu_click");returnToMenu?.Invoke();}
    private void OnDestroy(){if(IsPaused)Resume();Time.timeScale=1f;AudioListener.pause=false;}
    private static GameObject Container(Transform parent,string name,Vector2 min,Vector2 max)
    {
        var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;
        return go;
    }
    private static void Text(Transform parent,string message,Vector2 min,Vector2 max,int size,Color color)
    {
        var go=Container(parent,"Text",min,max);var t=go.AddComponent<Text>();
        t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=message;t.fontSize=size;t.color=color;
        t.fontStyle=FontStyle.Bold;t.alignment=TextAnchor.MiddleCenter;t.resizeTextForBestFit=true;t.resizeTextMinSize=10;t.resizeTextMaxSize=size;
    }
    private static void Button(Transform parent,string label,float bottom,float top,Action action,float left=.12f,float right=.88f)
    {
        var go=Container(parent,label,new Vector2(left,bottom),new Vector2(right,top));
        var bg=go.AddComponent<Image>();bg.sprite=RuntimeSprite.Rounded;bg.color=new Color(.055f,.38f,.41f);
        var button=go.AddComponent<Button>();button.targetGraphic=bg;button.onClick.AddListener(()=>action());
        Text(go.transform,label,Vector2.zero,Vector2.one,18,Color.white);
    }
}
