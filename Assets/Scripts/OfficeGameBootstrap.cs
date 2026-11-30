using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>Builds a level in the campaign. Each level changes its scene, enemies and evidence.</summary>
public class OfficeGameBootstrap : MonoBehaviour
{
    private static OfficeGameBootstrap instance;
    private static readonly Color Teal = new Color(0.12f, 0.80f, 0.76f);
    private static readonly Color Amber = new Color(1f, 0.72f, 0.22f);
    private static readonly Color Coral = new Color(1f, 0.39f, 0.35f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneBootstrap()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (FindObjectOfType<OfficeGameBootstrap>() != null) return;
        new GameObject("IT Office Campaign").AddComponent<OfficeGameBootstrap>();
    }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        GameSession.BeginLevel();
        BuildLevel();
        BuildInterface();
        ITOfficeAudio.Ensure();
    }

    private void BuildLevel()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cam = cameraObject.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 7.4f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = new Color(0.035f, 0.06f, 0.11f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        if (FindObjectOfType<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

        string background = GameSession.Level == 1 ? "Art/oficina_moderno" : GameSession.Level == 2 ? "Art/sala_servidores" : "Art/centro_ciberseguridad";
        GameObject room = new GameObject("Level " + GameSession.Level + " Environment");
        SpriteRenderer roomRenderer = room.AddComponent<SpriteRenderer>();
        roomRenderer.sprite = GameSession.Level >= 4 ? RuntimeSprite.Rounded : RuntimeSprite.FromResource(background, 64f);
        roomRenderer.sortingOrder = -20;
        Color[] palettes = { Color.white, new Color(.78f,.9f,1), new Color(.9f,.8f,1), new Color(.7f,1,.89f), new Color(1,.78f,.78f), new Color(.75f,.87f,1), new Color(1,.87f,.68f), new Color(.82f,.76f,1), new Color(.74f,1,.92f), new Color(1,.8f,.91f) };
        roomRenderer.color = palettes[Mathf.Clamp(GameSession.Level - 1,0,9)];
        room.transform.localScale = GameSession.Level >= 4 ? new Vector3(25f, 14f, 1f) : new Vector3(1.05f, 1.05f, 1f);
        BuildBackdropCollisions();

        MakeBoundary("North boundary", new Vector2(0, 7.0f), new Vector2(25f, 0.5f));
        MakeBoundary("South boundary", new Vector2(0, -7.0f), new Vector2(25f, 0.5f));
        MakeBoundary("West boundary", new Vector2(-12.45f, 0), new Vector2(0.5f, 14f));
        MakeBoundary("East boundary", new Vector2(12.45f, 0), new Vector2(0.5f, 14f));

        if (GameSession.Level == 1) BuildLevelOne();
        else if (GameSession.Level == 2) BuildLevelTwo();
        else if (GameSession.Level == 3) BuildLevelThree();
        else BuildCampaignLevel();

        CreatePlayer();
        FinalBoss.Spawn();
        LevelPlacement.Arrange();
        new GameObject("Dynamic supply director").AddComponent<DynamicSupplyDirector>();
    }

    private void BuildBackdropCollisions()
    {
        // These invisible colliders follow solid furniture drawn into the background artwork.
        if (GameSession.Level == 1)
        {
            for (int sx=-1;sx<=1;sx+=2) for (int sy=-1;sy<=1;sy+=2)
                MakeBackdropSolid("Office corner planter",new Vector2(sx*10.65f,sy*5.55f),new Vector2(.9f,.9f),true);
        }
        else if (GameSession.Level == 2)
        {
            for (int side=-1;side<=1;side+=2)
                MakeBackdropSolid("Background server rack bank",new Vector2(side*9.7f,0),new Vector2(4.5f,12.2f),false);
        }
        else if (GameSession.Level == 3)
        {
            MakeBackdropSolid("Background upper operations console",new Vector2(0,6.48f),new Vector2(13.8f,.78f),false);
            for (int side=-1;side<=1;side+=2)
            {
                MakeBackdropSolid("Background side operations console",new Vector2(side*9.55f,3.15f),new Vector2(4.6f,2.25f),false);
                MakeBackdropSolid("Background lower operations console",new Vector2(side*9.55f,-4.05f),new Vector2(4.5f,1.65f),false);
            }
        }
    }

    private static void MakeBackdropSolid(string name,Vector2 position,Vector2 size,bool circle)
    {
        GameObject prop=new GameObject(name);prop.transform.position=position;
        if(circle){var c=prop.AddComponent<CircleCollider2D>();c.radius=Mathf.Min(size.x,size.y)*.5f;}
        else prop.AddComponent<BoxCollider2D>().size=size;
    }

    // Each later operation gets its own floor plan, palette, evidence set and hazard layout.
    private void BuildCampaignLevel()
    {
        Color[] accents = { Teal, Amber, Coral, new Color(.35f,.72f,1), new Color(.82f,.42f,1), new Color(.34f,1,.68f), new Color(1,.5f,.32f) };
        Color accent = accents[(GameSession.Level - 4) % accents.Length];
        int layout = GameSession.Level - 4;
        BuildDistinctArena(GameSession.Level, accent);
        string[] consoles={"Nodo de respaldo","Sandbox de análisis","Consola de nube","Panel de firewall","Archivo cifrado","Centro de operaciones","Núcleo de confianza"};
        string[] topics={"Comprueba que la copia se pueda restaurar antes de declarar recuperado el servicio.","Aísla archivos sospechosos en un entorno controlado y registra su huella.","Aplica mínimo privilegio y revisa los registros de acceso a servicios en la nube.","Permite solo el tráfico necesario y documenta cada regla del cortafuegos.","Verifica la identidad y conserva las claves fuera del equipo comprometido.","Prioriza alertas por impacto, alcance y evidencia confirmada.","Valida integridad y firma antes de reiniciar los sistemas críticos."};
        int idx=layout%7;
        MakeWorkstation(consoles[idx],new Vector2(-7.1f,5.3f),accent,"Protocolo de seguridad",topics[idx]);
        MakeWorkstation("Estación de análisis",new Vector2(7.1f,5.3f),accent,"Registro del incidente",topics[(idx+2)%7]);
        MakeNpc(new Vector2(-3.3f,5.5f));
        string[] evidence={"Copia validada","Muestra aislada","Política de acceso","Regla de tráfico","Clave resguardada"};
        string[] notes={"Una copia solo es útil si se ha probado su restauración.","Analiza malware en un entorno aislado para reducir el riesgo.","El mínimo privilegio limita el daño de cuentas comprometidas.","Un firewall debe permitir únicamente conexiones necesarias.","Las claves deben mantenerse separadas del sistema afectado."};
        Vector2[] spots={new Vector2(-7.2f,2.8f),new Vector2(7.2f,2.8f),new Vector2(-7.2f,-3.5f),new Vector2(7.2f,-3.5f),new Vector2(0,-5.8f)};
        for(int i=0;i<5;i++) MakeEvidence(spots[i],evidence[i],notes[(i+idx)%5],accent);
        MakeTerminal(new Vector2(0,5.55f),accent);
        int enemyCount=2+Mathf.Min(3,layout/2);
        for(int i=0;i<enemyCount;i++)
        {
            float x=(i%2==0?-1:1)*(2.3f+(i/2)*2.2f);
            float y=1.7f-(i/2)*2.5f;
            MakeEnemy(new Vector2(x,y),1.65f+GameSession.Level*.07f,2.2f+GameSession.Level*.08f);
        }
    }

    // Seven intentionally different architectural layouts. Obstacles are physical and decorative.
    private void BuildDistinctArena(int level, Color accent)
    {
        string[] themes = {"CENTRO DE RESPALDO", "LABORATORIO SANDBOX", "NUBE DISTRIBUIDA", "BASTION FIREWALL", "BOVEDA CRIPTOGRAFICA", "CENTRO SOC", "NUCLEO ZERO DAY"};
        Color[] floors = {new Color(.10f,.21f,.24f),new Color(.23f,.16f,.22f),new Color(.12f,.18f,.31f),new Color(.27f,.14f,.16f),new Color(.20f,.15f,.30f),new Color(.10f,.23f,.20f),new Color(.24f,.12f,.21f)};
        int i = Mathf.Clamp(level-4,0,6);
        MakeShape(themes[i]+" / Floor", Vector2.zero, new Vector2(24.3f,13.6f), floors[i], -19, RuntimeSprite.Rounded);
        for(int n=-5;n<=5;n++) MakeShape("Floor seam " + n,new Vector2(n*2.05f,0),new Vector2(.025f,13.3f),new Color(accent.r,accent.g,accent.b,.12f),-18,RuntimeSprite.Rounded);
        switch(level)
        {
            case 4: // Backup vault: four storage blocks, wide central cross.
                for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
                    ArenaBlock("Backup archive",new Vector2(x*4.8f,y*2.5f),new Vector2(2.5f,1.5f),accent);
                break;
            case 5: // Sandbox: two containment cells, diagonal access corridors.
                ArenaBlock("Containment A",new Vector2(-4.5f,1.3f),new Vector2(2.4f,4.0f),accent);
                ArenaBlock("Containment B",new Vector2(4.5f,-1.2f),new Vector2(2.4f,4.0f),accent);
                ArenaBlock("Sample station",new Vector2(0,0),new Vector2(1.5f,1.2f),accent);
                break;
            case 6: // Cloud: six isolated data islands.
                for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
                    ArenaBlock("Cloud node",new Vector2(x*5.2f,y*2.2f),new Vector2(1.8f,1.6f),accent);
                ArenaBlock("Central router",new Vector2(0,.1f),new Vector2(2.1f,.85f),accent);
                break;
            case 7: // Firewall: alternating defensive gates, open passages at the ends.
                ArenaBlock("North firewall",new Vector2(-3.8f,2.7f),new Vector2(5.1f,.7f),accent);
                ArenaBlock("South firewall",new Vector2(3.8f,-2.3f),new Vector2(5.1f,.7f),accent);
                ArenaBlock("Firewall relay L",new Vector2(-8f,-.4f),new Vector2(1.5f,2f),accent);
                ArenaBlock("Firewall relay R",new Vector2(8f,.4f),new Vector2(1.5f,2f),accent);
                break;
            case 8: // Cipher: symmetric vault pylons and open center.
                for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
                    ArenaBlock("Cipher pillar",new Vector2(x*4.3f,y*2.35f),new Vector2(1.2f,1.2f),accent);
                ArenaBlock("Encryption vault",new Vector2(0,0),new Vector2(2.5f,.95f),accent);
                break;
            case 9: // SOC: two long monitoring bays with broad central aisle.
                ArenaBlock("West monitoring wall",new Vector2(-5.1f,.4f),new Vector2(1.4f,5.3f),accent);
                ArenaBlock("East monitoring wall",new Vector2(5.1f,.4f),new Vector2(1.4f,5.3f),accent);
                ArenaBlock("Incident desk",new Vector2(0,-2.3f),new Vector2(2.2f,.9f),accent);
                break;
            case 10: // Zero Day: broken ring, four independent reactor cores.
                for(int n=0;n<4;n++){
                    float theta=(n+.5f)*Mathf.PI*.5f;
                    ArenaBlock("Reactor segment",new Vector2(Mathf.Cos(theta)*4.6f,Mathf.Sin(theta)*2.9f),new Vector2(1.8f,1.1f),accent);
                }
                ArenaBlock("Core",new Vector2(0,.3f),new Vector2(1.8f,1.1f),accent);
                break;
        }
    }

    private void ArenaBlock(string name, Vector2 position, Vector2 size, Color accent)
    {
        MakeObstacle(name,position,size,new Color(.07f,.11f,.17f),true);
        MakeShape(name+" indicator",position+new Vector2(0,-size.y*.32f),new Vector2(size.x*.75f,.10f),accent,2,RuntimeSprite.Rounded);
    }

    private void BuildLevelOne()
    {
        MakeDesk("Mesa de soporte", new Vector2(-6.3f, -0.1f), Teal);
        MakeDesk("Puesto de contabilidad", new Vector2(6.3f, -0.1f), Coral);
        MakeMeetingTable(new Vector2(0, 1.15f));
        MakeWorkstation("Panel de red", new Vector2(-8.1f, 2.8f), Teal,
            "Centro de monitoreo de red", "1. Confirma la conexión física.\n2. Revisa indicadores del router.\n3. Comprueba IP y puerta de enlace.\n4. Prueba conectividad.\n5. Si la IP responde pero los sitios no abren, revisa DNS.");
        MakeWorkstation("Equipo de contabilidad", new Vector2(8.1f, 2.7f), Coral,
            "Reporte de contabilidad", "El área perdió acceso a Internet. Reúne evidencias, conversa con Laura y sigue un diagnóstico ordenado.");
        MakeNpc(new Vector2(-8.4f, 4.75f));
        MakeEvidence(new Vector2(-4.4f, 3.75f), "Cable de red", "El cable Ethernet estaba flojo. Una conexión física suelta puede dejar al equipo sin red.", Amber);
        MakeEvidence(new Vector2(-1.3f, 4.0f), "Luces del router", "Las luces de enlace muestran si el router detecta conexión con el módem y el computador.", Amber);
        MakeEvidence(new Vector2(2.1f, 3.8f), "Configuración IP", "Una dirección IP válida permite que el equipo se comunique en la red local.", Amber);
        MakeEvidence(new Vector2(4.5f, -3.3f), "Registro DNS", "El DNS traduce los nombres de los sitios web a direcciones IP.", Amber);
        MakeEvidence(new Vector2(-8.0f, -3.3f), "Resultado de ping", "Ping ayuda a comprobar si hay respuesta entre el equipo y otro dispositivo de la red.", Amber);
        MakeTerminal(new Vector2(0, 5.35f), Teal);
        MakeEnemy(new Vector2(3.5f, 1.5f), 1.55f, 2.15f);
        MakeEnemy(new Vector2(-3.8f, -2.2f), 1.7f, 2.3f);
    }

    private void BuildLevelTwo()
    {
        // Rack colliders match the artwork and leave a dangerous but navigable center lane.
        MakeWorkstation("Panel de temperatura", new Vector2(-5.8f, 4.6f), Teal,
            "Estado térmico", "Comprueba sensores, ventilación y alarmas antes de reiniciar un servidor. Documenta la temperatura inicial y la final.");
        MakeWorkstation("Consola de respaldo", new Vector2(5.8f, 4.6f), Amber,
            "Protocolo de recuperación", "Antes de intervenir, valida copias de seguridad y comunica la ventana de mantenimiento.");
        MakeNpc(new Vector2(-2.8f, 5.25f));
        MakeEvidence(new Vector2(-5.2f, 2.3f), "Sensor térmico A", "La temperatura sostenida por encima del umbral puede producir apagados y daño de hardware.", Teal);
        MakeEvidence(new Vector2(4.6f, 2.1f), "Ventilación", "Verifica ventiladores y flujo de aire. No tapes entradas ni salidas del rack.", Teal);
        MakeEvidence(new Vector2(-4.2f, -3.1f), "Registro de alertas", "Los logs permiten relacionar la falla con la hora y los servicios afectados.", Teal);
        MakeEvidence(new Vector2(4.8f, -3.3f), "Respaldo verificado", "Un respaldo probado reduce el riesgo antes de realizar cambios de configuración.", Teal);
        MakeEvidence(new Vector2(0,-3),"Alimentación UPS","Una UPS mantiene el servicio durante cortes breves; verifica su estado y autonomía antes de intervenir.",Teal);
        MakeTerminal(new Vector2(2.5f, 5.25f), Amber);
        MakeEnemy(new Vector2(-1.5f, 1.2f), 1.85f, 2.55f);
        MakeEnemy(new Vector2(2.0f, -2.0f), 2.0f, 2.7f);
        MakeEnemy(new Vector2(0.0f, -5.0f), 1.7f, 2.35f);
    }

    private void BuildLevelThree()
    {
        for(int side=-1;side<=1;side+=2) {
            MakeObstacle("Sector partition",new Vector2(side*5.3f,-.5f),new Vector2(2.5f,.32f),new Color(.2f,.42f,.48f),true);
        }
        MakeWorkstation("Consola de identidad", new Vector2(-5.8f, 3.9f), Teal,
            "Respuesta de identidad", "Aísla la cuenta comprometida, revoca sesiones activas y restablece acceso mediante un canal verificado.");
        MakeWorkstation("Centro de alertas", new Vector2(5.8f, 3.9f), Coral,
            "Alerta de phishing", "Un mensaje urgente que solicita credenciales puede ser un intento de phishing. No abras enlaces y reporta el mensaje.");
        MakeNpc(new Vector2(-3.0f, 4.7f));
        MakeEvidence(new Vector2(-5.1f, 1.8f), "Correo sospechoso", "Revisa remitente, dominio y enlaces sin abrirlos. Reporta el mensaje al equipo responsable.", Coral);
        MakeEvidence(new Vector2(5.1f, 1.8f), "Acceso anómalo", "La hora, ubicación y dispositivo del acceso ayudan a determinar el alcance del incidente.", Coral);
        MakeEvidence(new Vector2(-4.3f, -3.8f), "Sesión activa", "Revocar sesiones evita que un atacante continúe usando una cuenta comprometida.", Coral);
        MakeEvidence(new Vector2(4.4f, -3.6f), "Segundo factor", "La autenticación multifactor agrega una comprobación adicional al inicio de sesión.", Coral);
        MakeEvidence(new Vector2(0,-3),"Registro del incidente","Documenta evidencias, acciones y responsables para facilitar la recuperación y prevenir nuevos incidentes.",Coral);
        MakeTerminal(new Vector2(2.6f, 4.7f), Coral);
        MakeEnemy(new Vector2(-1.5f, 2.0f), 2.05f, 2.8f);
        MakeEnemy(new Vector2(2.0f, -1.8f), 2.2f, 2.95f);
        MakeEnemy(new Vector2(-1.0f, -5.0f), 2.3f, 3.1f);
        MakeEnemy(new Vector2(4.0f, -0.5f), 1.95f, 2.8f);
    }

    private void CreatePlayer()
    {
        GameObject player = new GameObject("Player - Técnico");
        player.tag = "Player";
        player.transform.position = new Vector3(0, -5.3f, 0);
        SpriteRenderer renderer = player.AddComponent<SpriteRenderer>();
        renderer.sprite = RuntimeSprite.FromResource("Art/tecnico", 420f);
        renderer.sortingOrder = 5;
        player.transform.localScale = new Vector3(0.42f, 0.42f, 1f);
        CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
        collider.direction = CapsuleDirection2D.Vertical;
        collider.size = new Vector2(.42f, .52f);
        collider.offset = new Vector2(0f, -.12f);
        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 0;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        MotionDesign.BuildPlayer(player);
        player.AddComponent<PlayerController>();
        player.AddComponent<PlayerInteraction>();
        GameObject shadow = MakeShape("Player shadow", player.transform.position + new Vector3(0, -0.48f, 0), new Vector2(0.78f, 0.22f), new Color(0.02f, 0.05f, 0.09f, 0.42f), 3, RuntimeSprite.Circle);
        shadow.transform.SetParent(player.transform, true);
    }

    private void BuildInterface()
    {
        GameObject canvasObject = new GameObject("Game Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        GameObject hudObject = new GameObject("HUD Manager");
        hudObject.AddComponent<GameHUDManager>().Initialize(canvasObject.transform);
    }

    private void MakeDesk(string name, Vector2 position, Color accent)
    {
        MakeShape(name + " shadow", position + new Vector2(0.08f, -0.16f), new Vector2(4.2f, 2.15f), new Color(0.03f, 0.07f, 0.12f, 0.35f), -3, RuntimeSprite.Rounded);
        GameObject desk = MakeObstacle(name, position, new Vector2(4f, 1.92f), new Color(0.16f, 0.24f, 0.34f), true);
        MakeShape(name + " accent", position + new Vector2(0, -0.78f), new Vector2(3.86f, 0.15f), accent, 1, RuntimeSprite.Rounded);
        MakeShape(name + " monitor frame", position + new Vector2(0, 0.65f), new Vector2(1.4f, 0.72f), new Color(0.025f, 0.055f, 0.09f), 3, RuntimeSprite.Rounded);
        MakeShape(name + " monitor screen", position + new Vector2(0, 0.66f), new Vector2(1.17f, 0.47f), new Color(0.12f, 0.68f, 0.70f), 4, RuntimeSprite.Rounded);
        MakeShape(name + " screen signal", position + new Vector2(-0.17f, 0.76f), new Vector2(0.56f, 0.045f), Color.white, 5, RuntimeSprite.Rounded);
        MakeShape(name + " keyboard", position + new Vector2(0, -0.35f), new Vector2(1.15f, 0.22f), new Color(0.76f, 0.83f, 0.85f), 2, RuntimeSprite.Rounded);
    }

    private void MakeMeetingTable(Vector2 position)
    {
        MakeShape("Meeting table shadow", position + new Vector2(0.08f, -0.12f), new Vector2(3.6f, 1.5f), new Color(0.03f, 0.07f, 0.12f, 0.3f), -2, RuntimeSprite.Rounded);
        GameObject table = MakeObstacle("Collaborative table", position, new Vector2(3.45f, 1.36f), new Color(0.72f, 0.77f, 0.76f), true);
        MakeShape("Table teal inlay", position, new Vector2(2.95f, 0.12f), Teal, 1, RuntimeSprite.Rounded);
    }

    private void MakeWorkstation(string name, Vector2 position, Color accent, string title, string message)
    {
        GameObject station = MakeShape(name, position, new Vector2(1.55f, 1.0f), new Color(0.07f, 0.14f, 0.22f), 2, RuntimeSprite.Rounded);
        MakeShape(name + " display", position + new Vector2(0, 0.16f), new Vector2(1.17f, 0.61f), accent, 3, RuntimeSprite.Rounded);
        MakeShape(name + " signal", position + new Vector2(-0.26f, 0.18f), new Vector2(0.37f, 0.07f), Color.white, 4, RuntimeSprite.Rounded);
        BoxCollider2D solid = station.AddComponent<BoxCollider2D>(); solid.size=new Vector2(.94f,.85f);
        CircleCollider2D trigger = station.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 1.25f;
        EducationalInteractable interactable = station.AddComponent<EducationalInteractable>();
        station.AddComponent<WorldInteractPrompt>();
        interactable.title = title;
        interactable.message = message;
        GameObject marker=MotionDesign.Shape(station.transform,"Interaction beacon",new Vector2(0,.8f),new Vector2(.13f,.13f),accent,10,false);
        marker.AddComponent<FloatingAccent>().amount=.12f;
    }

    private void MakeNpc(Vector2 position)
    {
        GameObject npc = new GameObject("NPC - Laura, supervisora");
        npc.transform.position = position;
        SpriteRenderer renderer = npc.AddComponent<SpriteRenderer>();
        renderer.sprite = RuntimeSprite.FromResource("Art/laura", 420f);
        renderer.sortingOrder = 4;
        npc.transform.localScale = new Vector3(0.37f, 0.37f, 1f);
        CircleCollider2D trigger = npc.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 1.5f;
        npc.AddComponent<NPCDialogue>();
        npc.AddComponent<WorldInteractPrompt>();
        MakeShape("Laura shadow", position + new Vector2(0, -0.58f), new Vector2(0.72f, 0.22f), new Color(0.03f, 0.07f, 0.11f, 0.28f), 2, RuntimeSprite.Circle);
    }

    private void MakeEvidence(Vector2 position, string title, string note, Color accent)
    {
        GameObject item = new GameObject("Evidence — " + title);
        item.transform.position = position;
        SpriteRenderer root = item.AddComponent<SpriteRenderer>(); root.color = accent;
        MotionDesign.Shape(item.transform,"Halo",Vector2.zero,new Vector2(.95f,.95f),new Color(accent.r,accent.g,accent.b,.18f),2,false);
        MotionDesign.Shape(item.transform,"Token",Vector2.zero,new Vector2(.62f,.62f),accent,4);
        GameObject icon = new GameObject("Item illustration"); icon.transform.SetParent(item.transform,false); icon.transform.localScale=Vector3.one*.58f;
        string key = title.ToLowerInvariant();
        int kind=key.Contains("router")||key.Contains("ventil")?1:key.Contains("registro")||key.Contains("correo")?2:key.Contains("cable")||key.Contains("factor")||key.Contains("sesión")?3:key.Contains("ping")?4:0;
        Color dark=new Color(.04f,.12f,.18f);
        if(kind==0)
        {
            MotionDesign.Shape(icon.transform,"Data chip",Vector2.zero,new Vector2(.62f,.75f),dark,6);
            for(int n=0;n<3;n++) MotionDesign.Shape(icon.transform,"Chip contact",new Vector2(-.2f+n*.2f,-.22f),new Vector2(.09f,.15f),Color.white,7);
        }
        else if(kind==1)
        {
            MotionDesign.Shape(icon.transform,"Router",Vector2.zero,new Vector2(.8f,.4f),dark,6);
            MotionDesign.Shape(icon.transform,"Antenna",new Vector2(.23f,.3f),new Vector2(.08f,.36f),dark,6);
            MotionDesign.Shape(icon.transform,"Status",new Vector2(-.2f,0),new Vector2(.1f,.1f),Color.white,7,false);
        }
        else if(kind==2)
        {
            MotionDesign.Shape(icon.transform,"Log page",Vector2.zero,new Vector2(.65f,.8f),Color.white,6);
            for(int n=0;n<3;n++) MotionDesign.Shape(icon.transform,"Log line",new Vector2(0,.22f-n*.22f),new Vector2(.43f,.06f),dark,7);
        }
        else if(kind==3)
        {
            MotionDesign.Shape(icon.transform,"Key head",new Vector2(0,.2f),new Vector2(.5f,.5f),dark,6,false);
            MotionDesign.Shape(icon.transform,"Key stem",new Vector2(0,-.2f),new Vector2(.14f,.4f),dark,6);
            MotionDesign.Shape(icon.transform,"Key tooth",new Vector2(.12f,-.3f),new Vector2(.22f,.12f),dark,6);
        }
        else for(int n=0;n<4;n++) MotionDesign.Shape(icon.transform,"Signal",new Vector2(-.3f+n*.2f,-.18f+n*.07f),new Vector2(.13f,.2f+n*.16f),dark,6);
        CircleCollider2D trigger=item.AddComponent<CircleCollider2D>(); trigger.isTrigger=true; trigger.radius=.42f;
        CollectibleItem collectible=item.AddComponent<CollectibleItem>(); collectible.itemName=title; collectible.educationalNote=note;
    }

    private void MakeTerminal(Vector2 position, Color accent)
    {
        MakeShape("Terminal light", position + new Vector2(0, 0.69f), new Vector2(0.95f, 0.14f), new Color(accent.r, accent.g, accent.b, 0.2f), 2, RuntimeSprite.Rounded);
        GameObject terminal = MakeShape("Mission terminal", position, new Vector2(1.24f, 0.96f), new Color(0.055f, 0.105f, 0.15f), 5, RuntimeSprite.Rounded);
        MakeShape("Terminal display", position + new Vector2(0, 0.08f), new Vector2(0.93f, 0.56f), accent, 6, RuntimeSprite.Rounded);
        MakeShape("Terminal status line", position + new Vector2(-0.12f, 0.13f), new Vector2(0.52f, 0.06f), new Color(0.95f, 0.98f, 0.95f), 7, RuntimeSprite.Rounded);
        MakeShape("Terminal base", position + new Vector2(0, -0.37f), new Vector2(0.76f, 0.12f), new Color(0.15f, 0.24f, 0.29f), 6, RuntimeSprite.Rounded);
        BoxCollider2D solid=terminal.AddComponent<BoxCollider2D>();solid.size=new Vector2(.9f,.8f);
        BoxCollider2D trigger = terminal.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1.8f, 1.9f);
        terminal.AddComponent<MissionTerminal>();
        terminal.AddComponent<WorldInteractPrompt>();
        GameObject beacon=MotionDesign.Shape(terminal.transform,"Terminal beacon",new Vector2(0,.72f),new Vector2(.22f,.22f),accent,12,false);
        beacon.AddComponent<FloatingAccent>().amount=.10f;
        MakeLabel("E", position + new Vector2(0.55f, 0.48f), 0.32f, Color.white);
    }

    private void MakeEnemy(Vector2 position, float patrolSpeed, float chaseSpeed)
    {
        GameObject enemy = new GameObject("Malware Bot - amenaza");
        enemy.transform.position = position;
        enemy.transform.localScale = new Vector3(0.68f, 0.68f, 1f);
        SpriteRenderer renderer = enemy.AddComponent<SpriteRenderer>();
        renderer.sprite = RuntimeSprite.Rounded;
        renderer.color = new Color(.8f,.18f,.37f);
        renderer.color = chaseSpeed > 2.6f ? new Color(.56f,.24f,.78f) : new Color(.8f,.18f,.37f);
        if(chaseSpeed > 2.6f) renderer.sprite = RuntimeSprite.Circle;
        renderer.sortingOrder = 7;
        renderer.sprite=null;
        CombatArt.Malware(enemy.transform,false);
        CircleCollider2D collider = enemy.AddComponent<CircleCollider2D>();
        collider.radius = 0.78f;
        Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
        body.gravityScale = 0;
        body.freezeRotation = true;
        body.mass = 2f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        MalwareEnemy brain = enemy.AddComponent<MalwareEnemy>();
        brain.patrolSpeed = patrolSpeed;
        brain.chaseSpeed = chaseSpeed;
        GameObject aura = MakeShape("Malware warning aura", position, new Vector2(1.15f, 1.15f), new Color(0.95f, 0.12f, 0.27f, 0.18f), 6, RuntimeSprite.Circle);
        aura.transform.SetParent(enemy.transform, true);
    }

    private GameObject MakeObstacle(string name, Vector2 position, Vector2 size, Color color, bool visible)
    {
        GameObject obstacle = MakeShape(name, position, size, color, 0, RuntimeSprite.Rounded);
        SpriteRenderer renderer = obstacle.GetComponent<SpriteRenderer>();
        renderer.enabled = visible;
        obstacle.AddComponent<BoxCollider2D>();
        return obstacle;
    }

    private void MakeBoundary(string name, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = position;
        wall.AddComponent<BoxCollider2D>().size = size;
    }

    private GameObject MakeShape(string name, Vector2 position, Vector2 size, Color color, int order, Sprite sprite)
    {
        GameObject go = new GameObject(name);
        go.transform.position = new Vector3(position.x, position.y, 0);
        go.transform.localScale = new Vector3(size.x, size.y, 1);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
        return go;
    }

    private void MakeLabel(string label, Vector2 position, float size, Color color)
    {
        GameObject go = new GameObject(label + " label", typeof(TextMesh));
        go.transform.position = new Vector3(position.x, position.y, -1);
        TextMesh mesh = go.GetComponent<TextMesh>();
        mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        mesh.text = label;
        mesh.characterSize = size;
        mesh.fontSize = 42;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
        go.GetComponent<MeshRenderer>().sortingOrder = 10;
    }
}
