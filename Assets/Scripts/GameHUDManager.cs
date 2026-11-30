using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>Compact mission HUD, dialogue panels and a non-quiz signal-timing finale.</summary>
public class GameHUDManager : MonoBehaviour
{
    public static GameHUDManager Instance { get; private set; }

    private Text levelText, objectiveText, objectiveHintText, counterText, inventoryText, livesText;
    private Text timerText, scoreText, abilityText, feedbackText, promptText, bossText;
    private Image[] evidenceIcons=new Image[5];
    private Transform canvasRoot;
    private RectTransform bossFill;
    private Image bossFillImage;
    private GameObject bossBar, bossGlow;
    private Text modalTitle, modalBody, modalButtonText;
    private Text calibrationTitle, calibrationHelp, calibrationStepText, calibrationResultText, countdownText;
    private GameObject menuPanel, hudPanel, modalPanel, calibrationPanel, countdownPanel;
    private PauseMenuController pauseMenu;
    private GameObject calibrationTarget, calibrationMarker;
    private Button modalButton;
    private Action modalAction;
    private PlayerController player;
    private float timeRemaining, nextTimerRefresh, nextAbilityRefresh;
    private float markerPosition, markerDirection = 1f, markerSpeed, safeCenter, safeWidth;
    private int calibrationStep;
    private bool gameStarted, calibrating, countdownActive, alternatePuzzle;
    private float countdownRemaining;

    public bool GameStarted { get { return gameStarted; } }
    public bool IsModalOpen { get { return (modalPanel != null && modalPanel.activeSelf) || calibrating || countdownActive || alternatePuzzle; } }
    public bool CanMove { get { return gameStarted && GameSession.IsRunActive && !IsModalOpen && (pauseMenu == null || !pauseMenu.IsPaused); } }

    public void Initialize(Transform canvas)
    {
        Instance = this;
        ITOfficeAudio.Ensure();
        canvasRoot=canvas;
        player = FindObjectOfType<PlayerController>();
        GameSession.BeginLevel();
        BuildUI(canvas);
        CombatHUD.Attach(canvas,player);
        pauseMenu = new GameObject("IT Office Pause Controller").AddComponent<PauseMenuController>();
        pauseMenu.Initialize(canvas, () => gameStarted && GameSession.IsRunActive && !IsModalOpen, PauseSelectChapter, PauseReturnToMenu);
        if (GameSession.IsRunActive) StartLevelUI();
        else UpdateHUD();
    }

    private void Update()
    {
        if (pauseMenu != null && pauseMenu.IsPaused) return;
        if (countdownActive)
        {
            countdownRemaining -= Time.unscaledDeltaTime;
            if (countdownRemaining <= 0f)
            {
                countdownActive = false;
                if (countdownPanel != null) countdownPanel.SetActive(false);
                gameStarted = true;
                timeRemaining = GameSession.TimeLimit;
                nextTimerRefresh = 0f;
                UpdateHUD();
                ShowFeedback("OPERACIÓN EN CURSO", 1.4f);
            }
            else if (countdownText != null) countdownText.text = Mathf.CeilToInt(countdownRemaining).ToString();
            return;
        }

        if (calibrating)
        {
            UpdateCalibrationMarker();
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) TryCalibration();
        }

        if (calibrating || alternatePuzzle) return;
        if (!gameStarted || !GameSession.IsRunActive || (modalPanel != null && modalPanel.activeSelf)) return;
        timeRemaining -= Time.deltaTime;
        if (Time.time >= nextTimerRefresh)
        {
            nextTimerRefresh = Time.time + 0.1f;
            if (timerText != null) timerText.text = FormatTime(timeRemaining);
            UpdateAbilityHUD();
            if(bossBar!=null){bossBar.SetActive(gameStarted);bossFill.localScale=new Vector3(FinalBoss.Instance!=null?FinalBoss.Instance.Health01:0,1,1);if(bossFillImage!=null)bossFillImage.color=FinalBoss.Instance!=null&&FinalBoss.Instance.IsPhaseTwo?new Color(1f,.48f,.12f):new Color(1f,.20f,.31f);}
            if(bossGlow!=null)bossGlow.SetActive(gameStarted);
            if(bossText!=null) bossText.text=FinalBoss.Instance!=null ? FinalBoss.Instance.Status : "";
        }
        if (timeRemaining <= 0f)
        {
            GameSession.Lives = Mathf.Max(0, GameSession.Lives - 1);
            if (GameSession.Lives <= 0) GameOver("Se agotó el tiempo. Reinicia la campaña y usa el escudo y el pulso para abrirte paso.");
            else
            {
                ShowModal("TIEMPO AGOTADO", "Se perdió una oportunidad. El nivel volverá a comenzar.", "REINTENTAR NIVEL", RestartLevel);
                UpdateHUD();
            }
        }
    }

    private void BuildUI(Transform canvas)
    {
        // The campaign menu uses a restrained, editorial layout with the illustrated scene behind it.
        menuPanel = Panel("Campaign Menu", canvas, new Color(0.025f, 0.055f, 0.09f, 1f), true);
        Stretch(menuPanel);
        MenuCover.Attach(menuPanel.transform);
        MainMenuLayout.Create(menuPanel.transform,StartRun,StartSelectedChapter);

        hudPanel = Panel("Mission HUD", canvas, new Color(0.025f, 0.055f, 0.09f, 0f), true);
        Anchor(hudPanel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -18), new Vector2(310, 115));
        hudPanel.GetComponent<RectTransform>().pivot = new Vector2(0, 1);
        levelText = AddText(hudPanel.transform, "01  /  OPERACIÓN", 13, new Color(0.40f, 0.86f, 0.80f), new Vector2(0.5f, 0.84f), new Vector2(0.91f, 0.13f), TextAnchor.MiddleLeft, FontStyle.Bold);
        objectiveText = AddText(hudPanel.transform, "DIAGNÓSTICO DE RED", 17, Color.white, new Vector2(0.5f, 0.66f), new Vector2(0.91f, 0.18f), TextAnchor.MiddleLeft, FontStyle.Bold);
        counterText = AddText(hudPanel.transform, "EVIDENCIAS    0 / 5", 16, new Color(1f, 0.78f, 0.36f), new Vector2(0.5f, 0.45f), new Vector2(0.91f, 0.14f), TextAnchor.MiddleLeft, FontStyle.Bold);
        inventoryText = AddText(hudPanel.transform, "○   ○   ○   ○   ○", 18, new Color(0.80f, 0.88f, 0.91f), new Vector2(0.5f, 0.28f), new Vector2(0.91f, 0.14f), TextAnchor.MiddleLeft, FontStyle.Bold);
        inventoryText.gameObject.SetActive(false);
        for(int i=0;i<5;i++) {
            var icon=MakeRect("Evidence chip "+i,hudPanel.transform,new Vector2(.1f+i*.12f,.28f),new Vector2(23,16),Vector2.zero);
            evidenceIcons[i]=icon.GetComponent<Image>();evidenceIcons[i].sprite=RuntimeSprite.Rounded;
            for(int k=0;k<3;k++){
                var pin=MakeRect("Chip contact",icon.transform,new Vector2(.25f+k*.25f,.2f),new Vector2(2,4),Vector2.zero);pin.GetComponent<Image>().color=new Color(.03f,.1f,.12f);
            }
        }
        livesText = AddText(hudPanel.transform, "OPORTUNIDADES  ● ● ● ●", 14, new Color(1f, 0.57f, 0.49f), new Vector2(0.5f, 0.11f), new Vector2(0.91f, 0.13f), TextAnchor.MiddleLeft, FontStyle.Bold);
        livesText.gameObject.SetActive(false);
        AddText(canvas, "PUNTAJE", 12, new Color(0.71f, 0.82f, 0.86f), new Vector2(0.84f, 0.965f), new Vector2(0.19f, 0.035f), TextAnchor.MiddleRight, FontStyle.Bold);
        scoreText = AddText(canvas, "000000", 21, Color.white, new Vector2(0.84f, 0.925f), new Vector2(0.19f, 0.045f), TextAnchor.MiddleRight, FontStyle.Bold);
        timerText = AddText(canvas, "02:00", 22, new Color(0.94f, 0.97f, 0.98f), new Vector2(0.5f, 0.955f), new Vector2(0.18f, 0.05f), TextAnchor.MiddleCenter, FontStyle.Bold);
        abilityText = AddText(canvas, "Q  ESCUDO  LISTO\nF  PULSO EMP  LISTO", 14, new Color(0.72f, 0.94f, 0.90f), new Vector2(0.84f, 0.84f), new Vector2(0.25f, 0.09f), TextAnchor.MiddleRight, FontStyle.Bold);
        feedbackText = AddText(canvas, "", 16, Color.white, new Vector2(0.5f, 0.18f), new Vector2(0.72f, 0.09f), TextAnchor.MiddleCenter, FontStyle.Bold);
        promptText = AddText(canvas, "", 17, Color.white, new Vector2(0.5f, 0.095f), new Vector2(0.70f, 0.06f), TextAnchor.MiddleCenter, FontStyle.Bold);
        objectiveHintText = AddText(canvas, "", 14, new Color(0.88f, 0.93f, 0.94f), new Vector2(0.5f, 0.035f), new Vector2(0.82f, 0.04f), TextAnchor.MiddleCenter, FontStyle.Bold);
        promptText.gameObject.SetActive(false);
        hudPanel.SetActive(false);
        abilityText.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(false);
        timerText.gameObject.SetActive(false);
        objectiveHintText.gameObject.SetActive(false);

        bossGlow=MakeRect("Boss bar glow",canvas,new Vector2(.5f,.86f),new Vector2(530,30),Vector2.zero);
        bossGlow.GetComponent<Image>().color=new Color(.15f,.75f,1f,.20f);bossGlow.GetComponent<Image>().raycastTarget=false;
        bossGlow.SetActive(false);
        bossText = AddText(canvas, "", 20, new Color(1f,.78f,.34f),new Vector2(.5f,.90f),new Vector2(.62f,.035f),TextAnchor.MiddleCenter,FontStyle.Bold);
        bossBar=MakeRect("Boss health track",canvas,new Vector2(.5f,.86f),new Vector2(480,14),Vector2.zero);
        bossBar.GetComponent<Image>().color=new Color(.17f,.025f,.055f,.96f);bossBar.GetComponent<Image>().raycastTarget=false;
        var fill=MakeRect("Boss health",bossBar.transform,new Vector2(0,.5f),new Vector2(480,14),Vector2.zero);
        bossFill=fill.GetComponent<RectTransform>();bossFill.pivot=new Vector2(0,.5f);bossFillImage=fill.GetComponent<Image>();bossFillImage.color=new Color(1f,.20f,.31f);bossFillImage.raycastTarget=false;bossBar.SetActive(false);
        BuildModal(canvas);
        BuildCalibration(canvas);
        menuPanel.transform.SetAsLastSibling();
    }

    private void BuildMenuDecoration(Transform parent)
    {
        for(int n=0;n<18;n++) {
            GameObject trace=MakeRect("Circuit trace",parent,new Vector2(n%2==0?.08f:.92f,.08f+n*.05f),new Vector2(100+(n%4)*22,2),Vector2.zero);
            trace.GetComponent<Image>().color=new Color(.12f,.65f,.65f,.22f);trace.transform.localRotation=Quaternion.Euler(0,0,n%2==0?35:-35);
        }
        for(int side=0;side<2;side++)
        {
            GameObject orbit = new GameObject("Signal constellation", typeof(RectTransform));
            orbit.transform.SetParent(parent,false);
            RectTransform r=orbit.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=new Vector2(side==0?.08f:.92f,.56f);r.sizeDelta=new Vector2(260,260);
            orbit.AddComponent<MenuOrbit>().speed=side==0?8f:-6f;
            for(int i=0;i<16;i++)
            {
                float a=i*Mathf.PI*2/16;
                GameObject node=MakeRect("Signal node",orbit.transform,new Vector2(.5f,.5f),new Vector2(i%4==0?14:5,i%4==0?14:5),new Vector2(Mathf.Cos(a),Mathf.Sin(a))*128f);
                Image im=node.GetComponent<Image>();im.sprite=RuntimeSprite.Circle;im.color=side==0?new Color(.2f,.8f,.75f,.5f):new Color(.85f,.25f,.4f,.5f);im.raycastTarget=false;
            }
        }
        GameObject line=MakeRect("Menu divider",parent,new Vector2(.5f,.38f),new Vector2(520,2),Vector2.zero);
        line.GetComponent<Image>().color=new Color(.2f,.8f,.75f,.35f);
    }

    private void BuildModal(Transform canvas)
    {
        modalPanel = Panel("Dialogue Overlay", canvas, new Color(0.01f, 0.025f, 0.045f, 0.72f), false);
        Stretch(modalPanel);
        GameObject card = Panel("Dialogue Card", modalPanel.transform, new Color(0.055f, 0.095f, 0.13f, 0.99f), true);
        Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(790, 420));
        AddImage(MakeRect("Accent", card.transform, new Vector2(0, 0.5f), new Vector2(5, 420), Vector2.zero), new Color(0.29f, 0.82f, 0.75f));
        modalTitle = AddText(card.transform, "", 24, new Color(0.47f, 0.89f, 0.82f), new Vector2(0.5f, 0.78f), new Vector2(0.84f, 0.16f), TextAnchor.MiddleLeft, FontStyle.Bold);
        modalBody = AddText(card.transform, "", 20, new Color(0.94f, 0.96f, 0.97f), new Vector2(0.5f, 0.48f), new Vector2(0.84f, 0.42f), TextAnchor.MiddleLeft, FontStyle.Normal);
        modalButton = MakeButton(card.transform, "CONTINUAR", new Vector2(0.5f, 0.15f), new Vector2(0.28f, 0.14f), new Color(0.08f, 0.55f, 0.51f), AdvanceModal);
        modalButtonText = modalButton.GetComponentInChildren<Text>();
        modalPanel.SetActive(false);
    }

    private void BuildCalibration(Transform canvas)
    {
        calibrationPanel = Panel("Signal Calibration", canvas, new Color(0.01f, 0.025f, 0.045f, 0.79f), false);
        Stretch(calibrationPanel);
        GameObject card = Panel("Calibration Card", calibrationPanel.transform, new Color(0.055f, 0.095f, 0.13f, 0.99f), true);
        Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 390));
        calibrationTitle = AddText(card.transform, "RESTAURAR SISTEMA", 25, new Color(0.47f, 0.89f, 0.82f), new Vector2(0.5f, 0.84f), new Vector2(0.86f, 0.14f), TextAnchor.MiddleCenter, FontStyle.Bold);
        calibrationHelp = AddText(card.transform, "Pulsa ESPACIO cuando la señal cruce la zona verde.", 18, Color.white, new Vector2(0.5f, 0.70f), new Vector2(0.88f, 0.10f), TextAnchor.MiddleCenter, FontStyle.Normal);
        calibrationStepText = AddText(card.transform, "SINCRONIZACIÓN  1 / 3", 15, new Color(0.75f, 0.84f, 0.87f), new Vector2(0.5f, 0.56f), new Vector2(0.84f, 0.08f), TextAnchor.MiddleCenter, FontStyle.Bold);
        AddText(card.transform, "SEÑAL EN MOVIMIENTO  /  VENTANA SEGURA EN VERDE", 13, new Color(0.69f, 0.80f, 0.83f), new Vector2(0.5f, 0.49f), new Vector2(0.84f, 0.06f), TextAnchor.MiddleCenter, FontStyle.Bold);
        GameObject track = MakeRect("Signal Track", card.transform, new Vector2(0.5f, 0.42f), new Vector2(620, 34), Vector2.zero);
        AddImage(track, new Color(0.17f, 0.27f, 0.32f));
        for (int i = 1; i < 10; i++)
        {
            GameObject tick = MakeRect("Scale mark " + i, track.transform, new Vector2(i / 10f, 0.5f), new Vector2(2, 22), Vector2.zero);
            AddImage(tick, new Color(0.82f, 0.91f, 0.92f, 0.42f));
        }
        calibrationTarget = MakeRect("Safe Window", track.transform, Vector2.zero, new Vector2(100, 40), Vector2.zero);
        AddImage(calibrationTarget, new Color(0.22f, 0.94f, 0.57f, 1f));
        calibrationMarker = MakeRect("Signal Marker", track.transform, Vector2.zero, new Vector2(7, 54), Vector2.zero);
        AddImage(calibrationMarker, new Color(0.96f, 1f, 1f));
        calibrationMarker.transform.SetAsLastSibling();
        calibrationResultText = AddText(card.transform, "", 15, new Color(0.86f, 0.91f, 0.93f), new Vector2(0.5f, 0.27f), new Vector2(0.86f, 0.09f), TextAnchor.MiddleCenter, FontStyle.Bold);
        AddText(card.transform, "El pulso EMP y el escudo siguen disponibles durante la misión.", 13, new Color(0.61f, 0.71f, 0.75f), new Vector2(0.5f, 0.13f), new Vector2(0.86f, 0.08f), TextAnchor.MiddleCenter, FontStyle.Normal);
        calibrationPanel.SetActive(false);

        countdownPanel = Panel("Level Start Countdown", canvas, new Color(0.015f, 0.035f, 0.055f, 0.52f), false);
        Stretch(countdownPanel);
        countdownText = AddText(countdownPanel.transform, "3", 104, Color.white, new Vector2(0.5f, 0.56f), new Vector2(0.30f, 0.25f), TextAnchor.MiddleCenter, FontStyle.Bold);
        AddText(countdownPanel.transform, "PREPÁRATE  /  " + GameSession.LevelName.ToUpper(), 18, new Color(0.48f, 0.92f, 0.85f), new Vector2(0.5f, 0.39f), new Vector2(0.72f, 0.07f), TextAnchor.MiddleCenter, FontStyle.Bold);
        AddText(countdownPanel.transform, "Observa el área. La misión inicia en tres segundos.", 15, new Color(0.85f, 0.90f, 0.92f), new Vector2(0.5f, 0.32f), new Vector2(0.72f, 0.06f), TextAnchor.MiddleCenter, FontStyle.Normal);
        countdownPanel.SetActive(false);
    }

    private void PauseSelectChapter(int chapter)
    {
        GameSession.Level = Mathf.Clamp(chapter, 1, GameSession.MaxLevels);
        GameSession.IsRunActive = true;
        GameSession.Lives = GameSession.MaxLives;
        GameSession.Collected = 0;
        GameSession.SkipStoryOnce = false;
        GameSession.SaveCheckpoint(GameSession.Level);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void PauseReturnToMenu()
    {
        // Preserve the last checkpoint when leaving a game in progress.
        GameSession.IsRunActive = false;
        GameSession.SkipStoryOnce = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void StartRun()
    {
        GameSession.NewRun();
        StartLevelUI();
    }

    private void StartSelectedChapter(int chapter)
    {
        GameSession.NewRun();
        GameSession.Level = Mathf.Clamp(chapter,1,GameSession.MaxLevels);
        GameSession.SaveCheckpoint(GameSession.Level);
        // Reload to rebuild the correct arena, enemies and boss for the chosen chapter.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void StartLevelUI()
    {
        gameStarted=false;
        menuPanel.SetActive(false);
        // Siempre presentar la historia del nivel antes del combate,
        // tanto en una partida nueva como al reanudar un checkpoint.
        GameSession.SkipStoryOnce = false;
        StorySequence.Show(canvasRoot, BeginCountdown);
    }
    private void BeginCountdown()
    {
        gameStarted = false;
        countdownActive = true;
        countdownRemaining = 3f;
        timeRemaining = GameSession.TimeLimit;
        nextTimerRefresh = 0;
        if (menuPanel != null) menuPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
        if (abilityText != null) abilityText.gameObject.SetActive(false);
        if (scoreText != null) scoreText.gameObject.SetActive(true);
        if (timerText != null) timerText.gameObject.SetActive(true);
        if (objectiveHintText != null) objectiveHintText.gameObject.SetActive(true);
        if (countdownPanel != null)
        {
            countdownPanel.SetActive(true);
            if (countdownText != null) countdownText.text = "3";
        }
        UpdateHUD();
    }

    public void AddClue(string name, string note)
    {
        if (!GameSession.IsRunActive || GameSession.Collected >= GameSession.RequiredClues) return;
        GameSession.Collected++;
        GameSession.Score += 100;
        UpdateHUD();
        ShowFeedback("EVIDENCIA RECUPERADA  /  " + name + "\n" + note, 4.5f);
        if(GameSession.Collected>=GameSession.RequiredClues)
            ShowModal("OBJETIVO PEDAGÓGICO COMPLETADO", "Has reunido todas las evidencias de este sector. Revisa el diagnóstico con Laura. Para cerrar la operación, derrota al jefe si sigue activo y calibra la terminal.", "CONTINUAR",null);
    }

    private void ShowFeedback(string message, float duration)
    {
        if (feedbackText == null) return;
        feedbackText.text = message;
        feedbackText.gameObject.SetActive(true);
        CancelInvoke("HideFeedback");
        Invoke("HideFeedback", duration);
    }

    private void HideFeedback() { if (feedbackText != null) feedbackText.gameObject.SetActive(false); }

    public void AnnounceBossPhaseTwo(string bossName)
    {
        ShowFeedback(bossName + "  /  FASE II ACTIVADA", 3f);
    }

    public void UpdateStamina(float amount, bool sprinting)
    {
        // The HUD keeps stamina compact beside the abilities, rather than adding another large panel.
        if (abilityText == null || player == null) return;
        UpdateAbilityHUD();
    }

    private void UpdateAbilityHUD()
    {
        if (abilityText == null || player == null) return;
        string shield = player.ShieldCharges<=0 ? "RECOGER" : player.ShieldActive ? "ACTIVO" : player.ShieldCooldownRemaining <= 0 ? "LISTO" : Mathf.CeilToInt(player.ShieldCooldownRemaining) + "s";
        string emp = player.EmpCharges<=0 ? "RECOGER" : player.EmpCooldownRemaining <= 0 ? "LISTO" : Mathf.CeilToInt(player.EmpCooldownRemaining) + "s";
        abilityText.text = player.WeaponStatus+" · 1/2/3" + "\nQ  " + player.ShieldCharges + " ESCUDOS · " + shield + "\nF  " + player.EmpCharges + " EMP · " + emp;
        abilityText.color = player.ShieldActive ? new Color(0.46f, 0.94f, 0.90f) : new Color(0.80f, 0.88f, 0.90f);
    }

    public void OnPlayerHit()
    {
        if(CombatHUD.Instance!=null)CombatHUD.Instance.DamagePulse();
        UpdateHUD();
        ShowFeedback("IMPACTO  /  Usa Q para bloquear y F para aturdir amenazas", 2.5f);
    }

    public void OnShieldBlocked()
    {
        if(CombatHUD.Instance!=null)CombatHUD.Instance.BlockPulse();
        ShowFeedback("IMPACTO BLOQUEADO  /  El escudo te protegió", 1.5f);
    }

    public void OnShieldActivated()
    {
        ShowFeedback("ESCUDO ACTIVO  /  Bloquea impactos durante 1,5 segundos", 1.5f);
        UpdateAbilityHUD();
    }

    public void OnEmpPulse(int enemiesHit)
    {
        ShowFeedback(enemiesHit > 0 ? "PULSO EMP  /  Amenazas aturdidas: " + enemiesHit : "PULSO EMP  /  No había amenazas en el radio", 1.7f);
    }

    private void UpdateHUD()
    {
        if (levelText != null) levelText.text = GameSession.Level.ToString("D2") + "  /  OPERACIÓN";
        if (objectiveText != null) objectiveText.text = GameSession.LevelName.ToUpper();
        for(int i=0;i<evidenceIcons.Length;i++)if(evidenceIcons[i]!=null)evidenceIcons[i].color=i<GameSession.Collected?new Color(.4f,.95f,.75f):new Color(.2f,.3f,.36f);
        if (counterText != null) counterText.text = "EVIDENCIAS    " + GameSession.Collected + " / " + GameSession.RequiredClues;
        if (inventoryText != null)
        {
            string inventory = "";
            for (int i = 0; i < GameSession.RequiredClues; i++) inventory += i < GameSession.Collected ? "●   " : "○   ";
            inventoryText.text = inventory.TrimEnd();
            inventoryText.color = GameSession.Collected >= GameSession.RequiredClues ? new Color(0.47f, 0.91f, 0.72f) : new Color(0.80f, 0.88f, 0.91f);
        }
        if (livesText != null)
        {
            string lives = "OPORTUNIDADES  ";
            for (int i = 0; i < GameSession.MaxLives; i++) lives += i < GameSession.Lives ? "● " : "○ ";
            livesText.text = lives;
        }
        if (scoreText != null) scoreText.text = GameSession.Score.ToString("D6");
        if (timerText != null) timerText.text = FormatTime(timeRemaining > 0 ? timeRemaining : GameSession.TimeLimit);
        if (objectiveHintText != null)
        {
            objectiveHintText.text = GameSession.Collected >= GameSession.RequiredClues
                ? (GameSession.Level==1?"TERMINAL / Sincroniza la red":GameSession.Level==2?"TERMINAL / Recupera la secuencia de servicios":GameSession.Level==3?"TERMINAL / Inspecciona el correo sospechoso":"TERMINAL / Completa el protocolo de seguridad")
                : "OBJETIVO  /  Reúne las evidencias del área  ·  " + GameSession.Collected + " de " + GameSession.RequiredClues;
        }
    }

    private string FormatTime(float seconds)
    {
        int total = Mathf.CeilToInt(Mathf.Max(0, seconds));
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    public void ShowPrompt(string text)
    {
        if (promptText == null || !gameStarted || IsModalOpen) return;
        promptText.text = "[ E ]   " + text;
        promptText.gameObject.SetActive(true);
    }

    public void HidePrompt() { if (promptText != null) promptText.gameObject.SetActive(false); }

    public void ShowModal(string title, string body, string button, Action action)
    {
        if (modalPanel == null) return;
        modalTitle.text = title;
        modalBody.text = body;
        modalButtonText.text = button;
        modalAction = action;
        modalPanel.SetActive(true);
        if(modalPanel.GetComponent<PanelEntrance>()==null) modalPanel.AddComponent<PanelEntrance>();
        HidePrompt();
    }

    public void AdvanceModal()
    {
        if (modalPanel == null || !modalPanel.activeSelf) return;
        Action action = modalAction;
        if (action != null) action(); else HideModal();
    }

    public void HideModal()
    {
        if (modalPanel != null) modalPanel.SetActive(false);
        modalAction = null;
    }

    public void BeginCalibration()
    {
        if(calibrating||alternatePuzzle)return;
        if(FinalBoss.Instance!=null && !FinalBoss.Instance.Defeated){ShowModal("JEFE ACTIVO","Elimina al jefe de este sector antes de calibrar.","CONTINUAR",null);return;}
        if (GameSession.Collected < GameSession.RequiredClues)
        {
            ShowModal("FALTAN EVIDENCIAS", "Has recuperado " + GameSession.Collected + " de " + GameSession.RequiredClues + ". Explora el área y vuelve cuando completes el registro.", "ENTENDIDO", null);
            return;
        }
        if(GameSession.Level>1){
            alternatePuzzle=true;HidePrompt();
            TerminalMinigame.Open(canvasRoot, reward=>{alternatePuzzle=false;GameSession.Score+=reward;UpdateHUD();FinishMission();},()=>{alternatePuzzle=false;});
            return;
        }
        calibrating = true;
        calibrationStep = 0;
        markerPosition = 0.05f;
        markerDirection = 1f;
        markerSpeed = 1.15f + GameSession.Level * 0.24f;
        safeWidth = GameSession.Level == 1 ? 0.22f : GameSession.Level == 2 ? 0.17f : 0.13f;
        calibrationPanel.SetActive(true);
        HidePrompt();
        SetCalibrationStep();
    }

    private void SetCalibrationStep()
    {
        calibrationTitle.text = GameSession.Level == 1 ? "RESTABLECER CONEXIÓN" : GameSession.Level == 2 ? "ESTABILIZAR SERVIDORES" : "AISLAR EL INCIDENTE";
        calibrationStepText.text = "SINCRONIZACIÓN    " + (calibrationStep + 1) + " / 3";
        calibrationResultText.text = "Alinea la señal para ejecutar el protocolo.";
        calibrationResultText.color = new Color(0.86f, 0.91f, 0.93f);
        safeCenter = UnityEngine.Random.Range(0.22f, 0.78f);
        RectTransform targetRect = calibrationTarget.GetComponent<RectTransform>();
        targetRect.anchorMin = new Vector2(safeCenter - safeWidth * 0.5f, 0.12f);
        targetRect.anchorMax = new Vector2(safeCenter + safeWidth * 0.5f, 0.88f);
        targetRect.anchoredPosition = Vector2.zero;
        targetRect.sizeDelta = Vector2.zero;
        markerPosition = 0.02f;
        markerDirection = 1f;
    }

    private void UpdateCalibrationMarker()
    {
        if (calibrationMarker == null) return;
        markerPosition += markerDirection * markerSpeed * Time.unscaledDeltaTime;
        if (markerPosition >= 0.98f) { markerPosition = 0.98f; markerDirection = -1f; }
        if (markerPosition <= 0.02f) { markerPosition = 0.02f; markerDirection = 1f; }
        RectTransform rect = calibrationMarker.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(markerPosition, 0.5f);
        rect.anchorMax = new Vector2(markerPosition, 0.5f);
        rect.anchoredPosition = Vector2.zero;
    }

    private void TryCalibration()
    {
        if (!calibrating) return;
        if (Mathf.Abs(markerPosition - safeCenter) <= safeWidth * 0.5f)
        {
            calibrationStep++;
            if (calibrationStep >= 3)
            {
                calibrating = false;
                calibrationPanel.SetActive(false);
                GameSession.Score += 500;
                UpdateHUD();
                FinishMission();
                return;
            }
            calibrationResultText.text = "SEÑAL ESTABLE  /  SIGUIENTE FASE";
            SetCalibrationStep();
        }
        else
        {
            GameSession.Score = Mathf.Max(0, GameSession.Score - 25);
            calibrationResultText.text = "FUERA DE RANGO  /  Penalización: 25 puntos";
            calibrationResultText.color = new Color(1f, 0.56f, 0.44f);
            UpdateHUD();
            Invoke("ResetCalibrationMessage", 0.75f);
        }
    }

    private void ResetCalibrationMessage()
    {
        if (calibrating && calibrationResultText != null)
        {
            calibrationResultText.color = new Color(0.86f, 0.91f, 0.93f);
            calibrationResultText.text = "Alinea la señal para ejecutar el protocolo.";
        }
    }

    private void FinishMission()
    {
        if (GameSession.Level < GameSession.MaxLevels)
        {
            GameSession.Lives = Mathf.Min(GameSession.MaxLives, GameSession.Lives + 1);
            int bonus = Mathf.Max(0, Mathf.FloorToInt(timeRemaining)) * 5;
            GameSession.Score += bonus;
            ShowModal("OPERACIÓN " + GameSession.Level.ToString("D2") + " COMPLETADA", "EVIDENCIAS ASEGURADAS  " + GameSession.Collected + "/" + GameSession.RequiredClues + "\nBONIFICACIÓN DE TIEMPO  +" + bonus + "\nINTEGRIDAD RECUPERADA  +1\n\nSiguiente destino: " + GameSession.LevelName, "SIGUIENTE OPERACIÓN", () => {
                ITOfficeAudio.Sfx("level_up");
                GameSession.Level++;
                GameSession.SaveCheckpoint(GameSession.Level);
                GameSession.Collected=0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            });
        }
        else
        {
            GameSession.IsRunActive = false;
            gameStarted = false;
            ShowModal("RED RESTAURADA  /  " + (GameSession.Lives>=3 ? "RANGO ÉLITE" : "AGENTE OPERATIVO"), "10 OPERACIONES RESUELTAS  ·  50 EVIDENCIAS\nDIEZ JEFES NEUTRALIZADOS\n\nLa organización vuelve a estar en línea gracias a tu intervención.\n\nPUNTAJE FINAL    " + GameSession.Score.ToString("D6"), "VOLVER AL MENÚ", ReturnToMenu);
        }
    }

    public void GameOver(string message)
    {
        GameSession.IsRunActive = false;
        gameStarted = false;
        countdownActive = false;
        calibrating = false;
        if (calibrationPanel != null) calibrationPanel.SetActive(false);
        ShowModal("MISIÓN FALLIDA", message, "REINTENTAR DESDE PUNTO GUARDADO", RestartRun);
    }

    private void RestartLevel() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    private void RestartRun()
    {
        GameSession.ContinueFromCheckpoint();
        GameSession.SkipStoryOnce = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void ReturnToMenu()
    {
        GameSession.NewRun();
        GameSession.IsRunActive = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private GameObject Panel(string name, Transform parent, Color color, bool active)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        go.SetActive(active);
        return go;
    }

    private GameObject MakeRect(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 position)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return go;
    }

    private void AddImage(GameObject go, Color color) { go.GetComponent<Image>().color = color; }

    private Text AddText(Transform parent, string content, int size, Color color, Vector2 anchor, Vector2 dimensions, TextAnchor alignment, FontStyle style)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        Vector2 parentSize = GetParentSize(parent);
        rect.sizeDelta = new Vector2(parentSize.x * dimensions.x, parentSize.y * dimensions.y);
        rect.anchoredPosition = Vector2.zero;
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private Button MakeButton(Transform parent, string label, Vector2 anchor, Vector2 dimensions, Color color, Action action)
    {
        GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        Vector2 parentSize = GetParentSize(parent);
        rect.sizeDelta = new Vector2(parentSize.x * dimensions.x, parentSize.y * dimensions.y);
        rect.anchoredPosition = Vector2.zero;
        Image image = go.GetComponent<Image>();
        image.color = color;
        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.16f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
        button.colors = colors;
        button.onClick.AddListener(() => action());
        Text text = AddText(go.transform, label, 16, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.94f, 0.85f), TextAnchor.MiddleCenter, FontStyle.Bold);
        return button;
    }

    private Vector2 GetParentSize(Transform parent)
    {
        RectTransform parentRect = parent.GetComponent<RectTransform>();
        if (parentRect != null && parentRect.rect.width > 1f && parentRect.rect.height > 1f)
            return new Vector2(parentRect.rect.width, parentRect.rect.height);
        return new Vector2(Screen.width > 0 ? Screen.width : 1280, Screen.height > 0 ? Screen.height : 720);
    }

    private void Anchor(GameObject go, Vector2 min, Vector2 max, Vector2 position, Vector2 size)
    {
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private void Stretch(GameObject go)
    {
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
