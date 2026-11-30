using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 3.9f;
    public float sprintSpeed = 6.1f;
    public float maxStamina = 3.4f;
    public float staminaRecovery = 0.8f;
    public float shieldDuration = 1.5f;
    public float shieldCooldown = 7.5f;
    public float empCooldown = 8.5f;
    public float empRadius = 3.6f;

    public bool HasGun;
    public int SelectedWeapon;
    public int[] WeaponRarity = new int[3]; // 0 normal, 1 rara, 2 epica, 3 legendaria, 4 mitica
    public string RarityName { get { return new string[]{"NORMAL","RARA","EPICA","LEGENDARIA","MITICA"}[Mathf.Clamp(WeaponRarity[SelectedWeapon],0,4)]; } }
    public void UpgradeWeapon(int index,int rarity) { CollectWeapon(index); WeaponRarity[index]=Mathf.Max(WeaponRarity[index],rarity); ImpactText.Spawn(transform.position,RarityName,new Color(1f,.85f,.25f)); }
    public void Heal(int amount) { int before=GameSession.Lives;GameSession.Lives=Mathf.Min(GameSession.MaxLives,GameSession.Lives+amount);if(GameSession.Lives>before) { ImpactText.Spawn(transform.position,"+"+(GameSession.Lives-before)+" VIDA",Color.green); if(GameHUDManager.Instance!=null) GameHUDManager.Instance.OnPlayerHit(); } }
    public int[] Ammo = new int[3];
    public bool[] Unlocked = new bool[3];
    public string WeaponStatus { get { return HasGun ? new string[]{"PISTOLA", "ESCOPETA", "RIFLE"}[SelectedWeapon]+" · "+Ammo[SelectedWeapon]+" BALAS · "+RarityName : "BUSCA UN ARMA"; } }
    public void CollectWeapon(int index) { Unlocked[index]=true; Ammo[index]+=index==0?48:index==1?16:80; SelectedWeapon=index;HasGun=true; }
    public void CollectAmmo() { Ammo[0]+=16;Ammo[1]+=5;Ammo[2]+=25; }

    public int ShieldCharges, EmpCharges;
    private float shotCooldown;
    private Transform weapon;
    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveDirection;
    private Vector2 smoothVelocity;
    private float stamina;
    private float sprintDelay;
    private float invulnerability;
    private float knockbackTime;
    private Vector2 knockbackVelocity;
    private bool sprinting;
    private float shieldTimer;
    private float shieldCooldownTimer;
    private float empCooldownTimer;
    private GameObject shieldVisual;
    private SpriteRenderer shieldRenderer;

    public float Stamina01 { get { return maxStamina <= 0 ? 0 : stamina / maxStamina; } }
    public bool IsSprinting { get { return sprinting; } }
    public bool ShieldActive { get { return shieldTimer > 0f; } }
    public float ShieldCooldownRemaining { get { return shieldCooldownTimer; } }
    public float EmpCooldownRemaining { get { return empCooldownTimer; } }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        stamina = maxStamina;
        shieldVisual = new GameObject("Temporary shield field");
        shieldVisual.transform.SetParent(transform, false);
        shieldVisual.transform.localPosition = new Vector3(0f, -0.12f, 0f);
        shieldVisual.transform.localScale = new Vector3(2.7f, 2.7f, 1f);
        shieldRenderer = shieldVisual.AddComponent<SpriteRenderer>();
        shieldRenderer.sprite = RuntimeSprite.Circle;
        shieldRenderer.color = new Color(0.20f, 0.88f, 0.95f, 0.22f);
        shieldRenderer.sortingOrder = 16;
        shieldVisual.SetActive(false);
        var mount=new GameObject("Held pistol");mount.transform.SetParent(transform,false);mount.transform.localScale=Vector3.one/transform.localScale.x;weapon=mount.transform;
        MotionDesign.Shape(weapon,"Barrel",new Vector2(.48f,.02f),new Vector2(.46f,.13f),new Color(.23f,.34f,.4f),17);
        MotionDesign.Shape(weapon,"Muzzle",new Vector2(.68f,.02f),new Vector2(.08f,.09f),Color.cyan,18);
        MotionDesign.Shape(weapon,"Grip",new Vector2(.35f,-.09f),new Vector2(.13f,.20f),new Color(.08f,.12f,.17f),17);
        mount.SetActive(false);
    }

    private void Update()
    {
        invulnerability -= Time.deltaTime;
        sprintDelay -= Time.deltaTime;
        shieldTimer = Mathf.Max(0f, shieldTimer - Time.deltaTime);
        shieldCooldownTimer = Mathf.Max(0f, shieldCooldownTimer - Time.deltaTime);
        empCooldownTimer = Mathf.Max(0f, empCooldownTimer - Time.deltaTime);
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(ShieldActive);
            if (ShieldActive)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 10f) * 0.06f;
                shieldVisual.transform.localScale = new Vector3(2.7f * pulse, 2.7f * pulse, 1f);
                shieldRenderer.color = new Color(0.20f, 0.88f, 0.95f, 0.18f + Mathf.PingPong(Time.time * 0.65f, 0.10f));
            }
        }
        if (spriteRenderer != null) spriteRenderer.enabled = invulnerability <= 0f || Mathf.FloorToInt(Time.time * 12f) % 2 == 0;
        if (GameHUDManager.Instance == null || !GameHUDManager.Instance.CanMove)
        {
            moveDirection = Vector2.zero;
            sprinting = false;
            return;
        }

        weapon.gameObject.SetActive(HasGun);
        if(HasGun) {
            weapon.localScale=new Vector3(SelectedWeapon==0?1:1.35f,SelectedWeapon==1?1.25f:1,1)/transform.localScale.x;
            foreach(var part in weapon.GetComponentsInChildren<SpriteRenderer>()) part.color=SelectedWeapon==0?new Color(.4f,.8f,1):SelectedWeapon==1?new Color(1,.7f,.3f):new Color(.7f,1,.5f);
        }
        if(HasGun && Camera.main!=null) {
            Vector2 facing=(Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)-(Vector2)transform.position;
            weapon.rotation=Quaternion.Euler(0,0,Mathf.Atan2(facing.y,facing.x)*Mathf.Rad2Deg);
        }
        for(int i=0;i<3;i++) if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)) && Unlocked[i]) SelectedWeapon=i;
        shotCooldown -= Time.deltaTime;
        if(HasGun && Ammo[SelectedWeapon]>0 && Input.GetMouseButton(0) && shotCooldown<=0 && Camera.main!=null) {
            Vector2 aim=(Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)-(Vector2)transform.position;
            if(aim.sqrMagnitude>.01f) {
                Ammo[SelectedWeapon]--;
                float angle=Mathf.Atan2(aim.y,aim.x);
                int pellets=SelectedWeapon==1?5:1;
                for(int n=0;n<pellets;n++) {
                    float spread=SelectedWeapon==1?(n-2)*.095f:0;
                    PlayerShot.Fire(transform.position,new Vector2(Mathf.Cos(angle+spread),Mathf.Sin(angle+spread)),(SelectedWeapon==0?2:1)+new int[]{0,1,2,4,6}[Mathf.Clamp(WeaponRarity[SelectedWeapon],0,4)],SelectedWeapon==1?.48f:1.4f);
                }
                ITOfficeAudio.Sfx("shoot",SelectedWeapon==1?.95f:.70f);
                shotCooldown=SelectedWeapon==0?.32f:SelectedWeapon==1?.85f:.11f;
            }
        }
        if (Input.GetKeyDown(KeyCode.Q)) ActivateShield();
        if (Input.GetKeyDown(KeyCode.F)) ActivateEMP();

        float x = 0f;
        float y = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y += 1f;
        moveDirection = new Vector2(x, y).normalized;

        sprinting = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && stamina > 0.05f && moveDirection.sqrMagnitude > 0.01f;
        if (sprinting)
        {
            stamina = Mathf.Max(0f, stamina - Time.deltaTime);
            if (stamina <= 0f) sprintDelay = 1.2f;
        }
        else if (sprintDelay <= 0f)
        {
            stamina = Mathf.Min(maxStamina, stamina + staminaRecovery * Time.deltaTime);
        }
        if (spriteRenderer != null && x != 0) spriteRenderer.flipX = x < 0;
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.UpdateStamina(Stamina01, sprinting);
    }

    private void FixedUpdate()
    {
        if (body == null) return;
        if(GameHUDManager.Instance==null || !GameHUDManager.Instance.CanMove) { smoothVelocity=Vector2.zero;return; }
        if (knockbackTime > 0f)
        {
            knockbackTime -= Time.fixedDeltaTime;
            body.MovePosition(body.position + knockbackVelocity * Time.fixedDeltaTime);
            knockbackVelocity = Vector2.Lerp(knockbackVelocity, Vector2.zero, Time.fixedDeltaTime * 4f);
            return;
        }
        float speed = sprinting ? sprintSpeed : walkSpeed;
        smoothVelocity = Vector2.MoveTowards(smoothVelocity, moveDirection * speed, 32f * Time.fixedDeltaTime);
        if (GameHUDManager.Instance == null || !GameHUDManager.Instance.CanMove) smoothVelocity = Vector2.zero;
        MoveAndSlide(smoothVelocity * Time.fixedDeltaTime);
    }

    private void MoveAndSlide(Vector2 delta)
    {
        if (bodyCollider == null || delta.sqrMagnitude < .000001f) return;
        Vector2 position = body.position;
        Vector2 remaining = delta;
        // Two short casts keep movement smooth at corners and allow sliding along furniture.
        for (int pass = 0; pass < 2 && remaining.sqrMagnitude > .000001f; pass++)
        {
            float distance = remaining.magnitude;
            Vector2 direction = remaining / distance;
            RaycastHit2D[] hits = new RaycastHit2D[8];
            int count = bodyCollider.Cast(direction, hits, distance + .025f);
            RaycastHit2D nearest = default(RaycastHit2D);
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = hits[i].collider;
                if (hit == null || hit.isTrigger || hit.attachedRigidbody == body) continue;
                if (hit.GetComponent<PlayerController>() != null) continue;
                if (!found || hits[i].distance < nearest.distance) { nearest = hits[i]; found = true; }
            }
            if (!found) { position += remaining; break; }
            float allowed = Mathf.Max(0f, nearest.distance - .025f);
            Vector2 moved = direction * Mathf.Min(distance, allowed);
            position += moved;
            Vector2 leftover = remaining - moved;
            remaining = leftover - Vector2.Dot(leftover, nearest.normal) * nearest.normal;
        }
        body.MovePosition(position);
    }

    public void TakeHit(Vector2 source)
    {
        if (invulnerability > 0f || !GameSession.IsRunActive) return;
        if (ShieldActive)
        {
            if (GameHUDManager.Instance != null) GameHUDManager.Instance.OnShieldBlocked();
            return;
        }
        ITOfficeAudio.Sfx("hurt");
        invulnerability = 1.35f;
        var motion=GetComponent<MotionDesign>();if(motion!=null)motion.ReactToHit(source);
        ImpactText.Spawn(transform.position,"-1",new Color(1,.3f,.35f));
        knockbackTime = 0.22f;
        Vector2 away = ((Vector2)transform.position - source).normalized;
        knockbackVelocity = away * 5.0f;
        GameSession.Lives = Mathf.Max(0, GameSession.Lives - 1);
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.OnPlayerHit();
        if (GameSession.Lives <= 0 && GameHUDManager.Instance != null) GameHUDManager.Instance.GameOver("Los malware-bots agotaron tus oportunidades. Repasa el diagnóstico e inténtalo de nuevo.");
    }

    private void ActivateShield()
    {
        if (ShieldCharges<=0 || shieldCooldownTimer > 0f || ShieldActive) return;
        ShieldCharges--;
        shieldTimer = shieldDuration;
        shieldCooldownTimer = shieldCooldown;
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.OnShieldActivated();
    }

    private void ActivateEMP()
    {
        if (EmpCharges<=0 || empCooldownTimer > 0f) return;
        EmpCharges--;
        empCooldownTimer = empCooldown;
        MalwareEnemy[] enemies = FindObjectsOfType<MalwareEnemy>();
        int affected = 0;
        for (int i = 0; i < enemies.Length; i++)
        {
            if (Vector2.Distance(transform.position, enemies[i].transform.position) > empRadius) continue;
            enemies[i].Stun(2.6f);
            affected++;
        }
        if (FinalBoss.Instance != null) FinalBoss.Instance.Pulse(transform.position, empRadius);
        CreatePulseVisual();
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.OnEmpPulse(affected);
    }

    private void CreatePulseVisual()
    {
        GameObject wave = new GameObject("EMP pulse wave");
        wave.transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
        SpriteRenderer renderer = wave.AddComponent<SpriteRenderer>();
        renderer.sprite = RuntimeSprite.Circle;
        renderer.color = new Color(0.18f, 0.88f, 0.97f, 0.24f);
        renderer.sortingOrder = 20;
        StartCoroutine(AnimatePulse(wave, renderer));
    }

    private IEnumerator AnimatePulse(GameObject wave, SpriteRenderer renderer)
    {
        const float duration = 0.38f;
        float elapsed = 0f;
        while (elapsed < duration && wave != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float diameter = Mathf.Lerp(0.8f, empRadius * 2f, t);
            wave.transform.localScale = new Vector3(diameter, diameter, 1f);
            Color color = renderer.color;
            color.a = Mathf.Lerp(0.24f, 0f, t);
            renderer.color = color;
            yield return null;
        }
        if (wave != null) Destroy(wave);
    }
}
