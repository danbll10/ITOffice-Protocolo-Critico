using System;
using UnityEngine;
using UnityEngine.UI;
public class TerminalMinigame : MonoBehaviour
{
    Action<int> completed;Action cancelled;bool closed,showing;int round,step,mistakes,found;float playback;
    int[] sequence;Button[] pads;Image[] padImages;Text status,feedback;Button isolate;Button[] emailButtons=new Button[6];bool[] marked=new bool[6];
    Button[] challengeButtons;Text[] challengeLabels;int challengeStep,challengeMisses,challengeCorrect;
    static readonly Color Ink=new Color(.045f,.08f,.13f),Teal=new Color(.25f,.9f,.77f);
    static GameObject Panel(Transform parent,string name,Vector2 min,Vector2 max,Color color){
        var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var r=g.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;var image=g.GetComponent<Image>();image.color=color;return g;
    }
    static Text Label(Transform parent,string text,Vector2 min,Vector2 max,int size,Color color){
        var g=new GameObject("Label",typeof(RectTransform),typeof(Text));g.transform.SetParent(parent,false);var r=g.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;
        var t=g.GetComponent<Text>();t.text=text;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=size;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;return t;
    }
    static Button Button(Transform parent,string text,Vector2 min,Vector2 max,Action click){
        var g=Panel(parent,"Control",min,max,new Color(.1f,.22f,.29f));var b=g.AddComponent<Button>();b.targetGraphic=g.GetComponent<Image>();b.onClick.AddListener(()=>click());
        Label(g.transform,text,new Vector2(.03f,.05f),new Vector2(.97f,.95f),19,Color.white);return b;
    }
    public static void Open(Transform canvas,Action<int> success,Action cancel){
        var g=Panel(canvas,"Terminal operation",Vector2.zero,Vector2.one,new Color(.015f,.03f,.055f,.98f));var game=g.AddComponent<TerminalMinigame>();game.completed=success;game.cancelled=cancel;game.Build();
    }
    void Build(){
        if(GameSession.Level>=4){BuildCampaignChallenge();return;}
        bool recovery=GameSession.Level==2;
        Label(transform,recovery?"RECUPERACIÓN / SECUENCIA DE SERVICIOS":"ANÁLISIS / CORREO SOSPECHOSO",new Vector2(.08f,.85f),new Vector2(.92f,.95f),29,Teal);
        Label(transform,recovery?"Observa los módulos y repite su secuencia con clics. Completa tres rondas.":"Inspecciona el mensaje: marca tres señales de phishing y después aísla el incidente.",new Vector2(.08f,.76f),new Vector2(.92f,.84f),20,Color.white);
        status=Label(transform,"",new Vector2(.08f,.68f),new Vector2(.92f,.75f),20,Teal);
        feedback=Label(transform,"",new Vector2(.08f,.16f),new Vector2(.92f,.26f),18,new Color(.85f,.9f,.94f));
        Button(transform,"VOLVER AL MAPA",new Vector2(.05f,.04f),new Vector2(.25f,.11f),()=>Close(false));
        Label(transform,"El reloj de la misión está pausado",new Vector2(.29f,.04f),new Vector2(.70f,.11f),15,new Color(.6f,.7f,.8f));
        if(recovery){
            pads=new Button[4];padImages=new Image[4];
            for(int i=0;i<4;i++){int id=i;float x=.14f+(i%2)*.38f,y=.30f+(1-i/2)*.18f;
                pads[i]=Button(transform,new[]{"01  ENERGÍA UPS","02  RESPALDO","03  BASE DE DATOS","04  APLICACIONES"}[i],new Vector2(x,y),new Vector2(x+.34f,y+.15f),()=>PressModule(id));padImages[i]=pads[i].GetComponent<Image>();
                // Explicit colors remain legible during playback; avoid Button tint overriding them.
                pads[i].transition=Selectable.Transition.None;
            }
            NewRound();
        }else BuildEmail();
    }
    void BuildCampaignChallenge()
    {
        int id=GameSession.Level-4;
        string[] titles={"RESTAURACIÓN / PRUEBA DE RESPALDO","SANDBOX / CLASIFICACIÓN","NUBE / ACCESO MÍNIMO","FIREWALL / REGLA SEGURA","CIFRADO / GESTIÓN DE CLAVES","SOC / PRIORIZAR ALERTAS","NÚCLEO / CONFIANZA CERO"};
        string[] prompts={
            "El servidor crítico cayó. ¿Qué paso reduce el riesgo antes de restaurar?",
            "Un archivo adjunto parece malicioso. ¿Dónde lo analizas?",
            "Una cuenta temporal necesita consultar un informe. ¿Qué permiso otorgas?",
            "El servicio solo necesita recibir HTTPS. ¿Qué regla aplicas?",
            "El equipo comprometido guarda las claves de cifrado. ¿Qué haces primero?",
            "Una alerta confirma acceso no autorizado a una cuenta administrativa. ¿Qué atiendes primero?",
            "Un dispositivo interno solicita entrar a un servicio sensible. ¿Qué decisión tomas?"
        };
        string[][] choices={
            new[]{"Probar la copia en un entorno aislado","Restaurar sin revisar la copia","Desactivar todos los registros","Usar la copia más reciente aunque falle"},
            new[]{"En una máquina de producción","En un entorno aislado","En el correo del remitente","En una carpeta compartida"},
            new[]{"Administrador permanente","Solo lectura al informe necesario","Acceso a toda la nube","Compartir una contraseña"},
            new[]{"Permitir cualquier puerto","Permitir HTTPS entrante y registrar la regla","Desactivar el firewall","Permitir todo el tráfico saliente y entrante"},
            new[]{"Copiar las claves al mismo equipo","Revocar o rotar las claves desde un canal confiable","Publicar las claves para respaldo","Reiniciar sin preservar evidencia"},
            new[]{"Cambiar el color del panel","Contener la cuenta y revocar sesiones","Archivar la alerta","Esperar a que se repita"},
            new[]{"Confiar por estar dentro de la oficina","Verificar identidad, dispositivo y permiso","Dar acceso permanente","Omitir autenticación multifactor"}
        };
        Label(transform,titles[id],new Vector2(.08f,.85f),new Vector2(.92f,.95f),28,Teal);
        Label(transform,"Resuelve el protocolo de este sector. Necesitas dos decisiones correctas seguidas.",new Vector2(.08f,.77f),new Vector2(.92f,.84f),19,Color.white);
        status=Label(transform,"",new Vector2(.08f,.68f),new Vector2(.92f,.75f),20,Teal);
        feedback=Label(transform,prompts[id],new Vector2(.1f,.57f),new Vector2(.9f,.65f),20,new Color(.9f,.94f,.96f));
        challengeButtons=new Button[4];challengeLabels=new Text[4];
        for(int i=0;i<4;i++){int answer=i;float y=.44f-i*.09f;challengeButtons[i]=Button(transform,choices[id][i],new Vector2(.16f,y),new Vector2(.84f,y+.075f),()=>AnswerChallenge(answer,id));challengeLabels[i]=challengeButtons[i].GetComponentInChildren<Text>();}
        Button(transform,"VOLVER AL MAPA",new Vector2(.05f,.04f),new Vector2(.25f,.11f),()=>Close(false));
        Label(transform,"El reloj de la misión está pausado",new Vector2(.29f,.04f),new Vector2(.70f,.11f),15,new Color(.6f,.7f,.8f));
        status.text="DECISIÓN 1 / 2";
    }
    void AnswerChallenge(int answer,int id)
    {
        if(closed)return;
        int[] firstCorrect={0,1,1,1,1,1,1};
        int[] secondCorrect={1,2,0,2,0,1,2};
        if(answer!=(challengeStep==0?firstCorrect[id]:secondCorrect[id])){challengeMisses++;status.text="PROTOCOLO INCORRECTO · INTÉNTALO DE NUEVO";feedback.text="Revisa el principio de seguridad del caso y elige otra vez.";return;}
        challengeCorrect++;
        if(challengeCorrect>=2){Close(true);return;}
        challengeStep++;status.text="DECISIÓN 2 / 2";
        string[] followups={"La restauración terminó. ¿Qué confirmas antes de reabrir el servicio?","La muestra fue aislada. ¿Qué haces con el resultado del análisis?","El acceso fue limitado. ¿Qué evidencia revisas después?","La regla quedó aplicada. ¿Qué verificas antes de cerrar?","Las claves se rotaron. ¿Qué compruebas ahora?","La cuenta quedó contenida. ¿Qué preservas para investigar?","La identidad fue verificada. ¿Qué control aplicas continuamente?"};
        feedback.text=followups[id];
        string[][] secondChoices={
            new[]{"Borrar los registros", "Comprobar integridad y acceso al servicio", "Abrir el servidor sin pruebas", "Desactivar el monitoreo"},
            new[]{"Ejecutar la muestra en el PC real", "Compartirla por correo", "Registrar indicadores y mantener aislamiento", "Ignorar el resultado"},
            new[]{"Revisar registros de acceso", "Dar permisos de administrador", "Desactivar alertas", "Compartir la cuenta"},
            new[]{"Permitir todo el tráfico", "Apagar los registros", "Verificar puertos, servicio y registros", "Desactivar el firewall"},
            new[]{"Confirmar revocación y accesos autorizados", "Reutilizar claves antiguas", "Guardar claves en texto plano", "Publicar las claves"},
            new[]{"Eliminar toda la evidencia", "Preservar registros y línea de tiempo", "Compartir contraseñas", "Desactivar auditoría"},
            new[]{"Conceder permisos globales", "Omitir la validación del equipo", "Revalidar sesión y privilegios", "Confiar para siempre"}
        };
        for(int i=0;i<4;i++)challengeLabels[i].text=secondChoices[id][i];
    }
    void NewRound(){
        sequence=new int[3+round];for(int i=0;i<sequence.Length;i++){sequence[i]=UnityEngine.Random.Range(0,4);if(i>0&&sequence[i]==sequence[i-1])sequence[i]=(sequence[i]+1)%4;}
        Replay();
    }
    void Replay(){step=0;playback=-.7f;showing=true;status.text="RONDA "+(round+1)+" / 3 · OBSERVA";feedback.text="La consola muestra una clave visual de recuperación. No representa un orden técnico universal.";foreach(var b in pads)b.interactable=false;}
    void Update(){
        if(!showing||closed)return;playback+=Time.unscaledDeltaTime;
        int index=Mathf.FloorToInt(playback/.85f);
        for(int i=0;i<4;i++)padImages[i].color=index>=0&&index<sequence.Length&&sequence[index]==i&&playback% .85f<.55f?Teal:Ink;
        if(index>=sequence.Length){showing=false;foreach(var b in pads)b.interactable=true;status.text="RONDA "+(round+1)+" / 3 · REPITE 0 / "+sequence.Length;feedback.text="Haz clic en los módulos en el orden que viste.";}
    }
    void PressModule(int id){
        if(showing||closed)return;
        if(id!=sequence[step]){mistakes++;Replay();feedback.text="Secuencia incorrecta. Observa de nuevo; la ronda se conserva.";return;}
        step++;status.text="RONDA "+(round+1)+" / 3 · REPITE "+step+" / "+sequence.Length;
        if(step<sequence.Length)return;round++;if(round==3){Close(true);return;}NewRound();
    }
    void BuildEmail(){
        string[] rows={"De: Soporte <mesa@soporte-empresa-seguro.example>","Fecha: 18 de octubre · 08:12","URGENTE: tu cuenta será cerrada en 10 minutos","Envía tu contraseña y el código de verificación para evitarlo","Referencia de solicitud: INC-2048","Firma: Mesa de ayuda"};
        for(int i=0;i<6;i++){int id=i;float y=.60f-i*.057f;emailButtons[i]=Button(transform,rows[i],new Vector2(.12f,y),new Vector2(.88f,y+.05f),()=>Inspect(id));}
        status.text="Dominio oficial de esta simulación: empresa.example · SEÑALES 0 / 3";
        feedback.text="Es un mensaje simulado: inspeccionarlo no abre enlaces. La fecha o una firma por sí solas no demuestran fraude.";
        isolate=Button(transform,"AISLAR Y REPORTAR",new Vector2(.72f,.04f),new Vector2(.95f,.11f),()=>{if(found==3)Close(true);});isolate.interactable=false;
    }
    void Inspect(int id){
        if(closed||marked[id])return;
        bool suspicious=id==0||id==2||id==3;
        if(!suspicious){mistakes++;feedback.text="Ese dato por sí solo no confirma phishing. Compara el dominio y revisa qué te están pidiendo.";return;}
        marked[id]=true;found++;
        emailButtons[id].GetComponent<Image>().color=new Color(.08f,.45f,.32f);emailButtons[id].transition=Selectable.Transition.None;
        feedback.text=id==0?"El remitente no usa empresa.example. Verifica por un canal oficial independiente.":id==2?"La amenaza de cierre inmediato busca que actúes sin verificar.":"Nunca compartas contraseñas ni códigos de verificación por correo.";
        status.text="SEÑALES IDENTIFICADAS "+found+" / 3";isolate.interactable=found==3;
        if(found==3)feedback.text="Evidencias reunidas. Aísla la cuenta, revoca sesiones y reporta por el canal institucional.";
    }
    void Close(bool success){if(closed)return;closed=true;gameObject.SetActive(false);Destroy(gameObject);if(success)completed(Mathf.Max(200,500-mistakes*25));else cancelled();}
}
