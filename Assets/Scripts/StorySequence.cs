using System;
using UnityEngine;
using UnityEngine.UI;
public class StorySequence : MonoBehaviour
{
    Action finished; int page; Text title,body,chapter,buttonText;RectTransform illustration;float elapsed;RawImage scene;
    string[][] pages;
    static GameObject Box(string name,Transform parent,Vector2 min,Vector2 max,Color color) {
        var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);
        var r=g.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;
        g.GetComponent<Image>().color=color;return g;
    }
    static Text TextBox(Transform parent,Vector2 min,Vector2 max,int size,Color color) {
        var g=new GameObject("Story text",typeof(RectTransform),typeof(Text));g.transform.SetParent(parent,false);
        var r=g.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;
        var t=g.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=size;t.color=color;t.raycastTarget=false;t.verticalOverflow=VerticalWrapMode.Overflow;return t;
    }
    public static void Show(Transform canvas,Action done){
        var panel=Box("Operation briefing",canvas,Vector2.zero,Vector2.one,new Color(.018f,.03f,.055f));
        var story=panel.AddComponent<StorySequence>();story.finished=done;story.Build();
    }
    void Build(){
        pages=GameSession.Level==1?new string[][] {
            new[]{"08:17 / UNA RED EN SILENCIO","La oficina dejó de responder. Contabilidad no puede acceder a sus servicios y Laura recibe alertas de varios equipos a la vez."},
            new[]{"UN MENSAJE FALSO","Una persona abrió un enlace que imitaba al soporte técnico. Se sospecha una infección, pero también hay que descartar fallas de cableado, IP y DNS. No cambies configuraciones sin evidencias."},
            new[]{"TU PRIMERA INTERVENCIÓN","Eres el agente de soporte. Habla con Laura, consulta los equipos y reúne evidencias. Neutraliza a Breach y calibra la red. El combate representa las amenazas digitales."}
        }:GameSession.Level==2?new string[][] {
            new[]{"08:42 / EL SERVICIO REGRESA","La red vuelve a responder, pero el incidente no terminó. El centro de datos registra temperatura elevada y archivos que ya no pueden abrirse."},
            new[]{"LOCKDOWN","El ransomware intenta bloquear la recuperación. Antes de reiniciar equipos, revisa sensores, ventilación, registros y un respaldo verificado."},
            new[]{"RECUPERAR SIN PERDER DATOS","Laura autoriza la intervención. Reúne evidencias, elimina a Lockdown y reproduce la secuencia visual de recuperación. Busca cobertura cuando aparezca el rayo."}
        }:GameSession.Level==3?new string[][] {
            new[]{"09:06 / EL ACCESO OCULTO","Los servicios se estabilizan. Los registros revelan que una sesión comprometida sigue activa: restaurar la red no expulsó al intruso."},
            new[]{"EL CENTINELA","Un rootkit intenta mantener el acceso. Debes revisar el correo sospechoso, las sesiones abiertas y el segundo factor de autenticación."},
            new[]{"UNA PUERTA AL INTERIOR","Al aislar al Centinela descubres un proceso que se replica dentro del sistema. Laura prepara una consola de análisis: la siguiente operación no será en la oficina, sino dentro de una representación digital del equipo infectado."}
        }:new string[][][] {
            new string[][] {
                new[]{"09:28 / INMERSIÓN DIGITAL","Laura conecta la consola de diagnóstico al equipo afectado. La interfaz representa archivos, procesos y servicios como un mundo transitable: has entrado en el interior lógico del PC."},
                new[]{"SECTOR 04 / RESPALDOS","El Guardián Backup ha separado las copias de seguridad de los servicios originales. Las paredes luminosas representan permisos y particiones aisladas."},
                new[]{"VERIFICAR ANTES DE RESTAURAR","Recupera evidencias, supera al Guardián y usa la terminal para comprobar la integridad de una copia antes de reactivar el servicio."}
            },
            new string[][] {
                new[]{"09:41 / ARCHIVOS EN CUARENTENA","El acceso a los respaldos revela un ejecutable que cambia de nombre para evadir las defensas. La consola abre un laboratorio virtual de muestras."},
                new[]{"SECTOR 05 / SANDBOX","El jefe de este sector protege el malware y libera procesos señuelo. Aquí nada debe ejecutarse directamente sobre el sistema real."},
                new[]{"ANALIZAR SIN CONTAGIAR","Reúne indicadores, derrota al guardián y decide cómo aislar y analizar una muestra sospechosa en un entorno seguro."}
            },
            new string[][] {
                new[]{"09:56 / RUTA HACIA LA NUBE","Los registros de la muestra señalan conexiones a una cuenta remota. El problema ya no está encerrado en un solo computador."},
                new[]{"SECTOR 06 / PERMISOS","En la simulación, cada plataforma representa un servicio y cada barrera un permiso. El intruso intenta aprovechar una cuenta con privilegios excesivos."},
                new[]{"EL MÍNIMO ACCESO","Desactiva la amenaza, recoge evidencias y configura el permiso mínimo necesario para impedir que el ataque se propague."}
            },
            new string[][] {
                new[]{"10:12 / EL MURO DE PAQUETES","Tras restringir las cuentas, Laura detecta tráfico extraño que sigue cruzando el perímetro. La consola te lleva al cortafuegos del sistema."},
                new[]{"SECTOR 07 / FIREWALL","Los corredores simbolizan reglas de entrada y salida. El jefe intenta abrir rutas de comunicación para que el malware reciba órdenes externas."},
                new[]{"CERRAR LA BRECHA","Enfrenta al guardián, examina el tráfico y aplica una regla de red específica, sin bloquear indiscriminadamente los servicios legítimos."}
            },
            new string[][] {
                new[]{"10:27 / LA BÓVEDA DE CLAVES","El tráfico malicioso conduce a una bóveda cifrada. Allí se guardan credenciales que el atacante quiere utilizar para recuperar el control."},
                new[]{"SECTOR 08 / CIFRADO","La bóveda representa secretos y certificados. El jefe protege claves comprometidas y trata de impedir su revocación."},
                new[]{"ROTAR Y PROTEGER","Recoge evidencias, supera al guardián y decide cómo revocar claves comprometidas desde un canal confiable."}
            },
            new string[][] {
                new[]{"10:43 / ALERTAS EN CADENA","El sistema está casi contenido, pero miles de eventos llegan al centro de operaciones. Entre ellos se oculta la señal del atacante principal."},
                new[]{"SECTOR 09 / CENTRO SOC","Cada destello representa una alerta. El jefe intenta saturar la consola para que ignores la intrusión real."},
                new[]{"PRIORIZAR EL INCIDENTE","Defiende el centro de monitoreo, preserva registros y prioriza la alerta de acceso administrativo no autorizado."}
            },
            new string[][] {
                new[]{"11:00 / EL NÚCLEO ZERO DAY","Las evidencias de los nueve sectores apuntan a un proceso central. El malware ha intentado mantener persistencia desde el primer correo falso."},
                new[]{"SECTOR 10 / CONFIANZA CERO","En el núcleo virtual, ninguna conexión es confiable por defecto. El último jefe reúne las tácticas que has aprendido a reconocer."},
                new[]{"ÚLTIMO PROTOCOLO","Derrota al núcleo, verifica identidad y permisos, y aplica controles continuos. Solo entonces Laura podrá recuperar el equipo y cerrar el incidente."}
            }
        }[Mathf.Clamp(GameSession.Level-4,0,6)];
        chapter=TextBox(transform,new Vector2(.05f,.88f),new Vector2(.95f,.95f),19,new Color(.3f,.9f,.85f));
        var window=Box("Briefing illustration",transform,new Vector2(.045f,.18f),new Vector2(.58f,.84f),Color.black);window.AddComponent<RectMask2D>();
        var image=new GameObject("Animated scene",typeof(RectTransform),typeof(RawImage));image.transform.SetParent(window.transform,false);illustration=image.GetComponent<RectTransform>();illustration.anchorMin=Vector2.zero;illustration.anchorMax=Vector2.one;illustration.offsetMin=illustration.offsetMax=Vector2.zero;
        scene=image.GetComponent<RawImage>();scene.texture=Resources.Load<Texture2D>("Art/"+(GameSession.Level==1?"oficina_moderno":GameSession.Level==2?"sala_servidores":"centro_ciberseguridad"));scene.color=new Color(.8f,.85f,1);scene.raycastTarget=false;
        var badge=TextBox(window.transform,new Vector2(.04f,.04f),new Vector2(.96f,.14f),20,Color.white);badge.text=GameSession.Level>=4?"CONSOLA VIRTUAL / INTERIOR DEL SISTEMA":"TRANSMISIÓN / LAURA · SOPORTE";
        title=TextBox(transform,new Vector2(.62f,.64f),new Vector2(.95f,.82f),29,new Color(.4f,.92f,.87f));title.fontStyle=FontStyle.Bold;
        body=TextBox(transform,new Vector2(.62f,.27f),new Vector2(.95f,.63f),22,new Color(.9f,.93f,.96f));
        var button=Box("Continue story",transform,new Vector2(.65f,.13f),new Vector2(.92f,.21f),new Color(.07f,.42f,.42f));button.AddComponent<Button>().onClick.AddListener(Next);
        buttonText=TextBox(button.transform,Vector2.zero,Vector2.one,19,Color.white);buttonText.alignment=TextAnchor.MiddleCenter;
        var hint=TextBox(transform,new Vector2(.05f,.06f),new Vector2(.60f,.13f),16,new Color(.6f,.7f,.8f));hint.text="ESPACIO o clic para continuar · El tiempo aún no corre";
        Display();
    }
    void Display(){elapsed=0;chapter.text="EXPEDIENTE 0"+GameSession.Level+"  /  "+(page+1)+" DE 3";title.text=pages[page][0];body.text=pages[page][1];buttonText.text=page==2?"INICIAR OPERACIÓN":"CONTINUAR";}
    void Next(){page++;if(page<3){Display();return;}var done=finished;finished=null;Destroy(gameObject);if(done!=null)done();}
    void Update(){elapsed+=Time.unscaledDeltaTime;illustration.localScale=Vector3.one*(1.04f+Mathf.Min(elapsed,12)*.003f);illustration.anchoredPosition=new Vector2(Mathf.Sin(elapsed*.25f+page)*9,Mathf.Cos(elapsed*.2f)*5);if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return))Next();}
}
