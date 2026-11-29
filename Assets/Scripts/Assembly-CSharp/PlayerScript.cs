using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using TMPro;

public class PlayerScript : MonoBehaviour
{
    private bool isBeingAttacked = false;
    private float regenTimer = 0f;

    private void Start()
    {
        if (PlayerPrefs.GetInt("AnalogMove") == 1) { this.sensitivityActive = true; }
        this.height = base.transform.position.y;
        this.stamina = this.maxStamina;
        this.playerRotation = base.transform.rotation;
        this.mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity");
        this.principalBugFixer = 1;
        this.flipaturn = 1f;
        
        if (this.health <= 0f) { this.health = 10f; }

        if (this.baldi == null) 
        { 
            this.baldi = FindObjectOfType<BaldiScript>(); 
        }
    }

    private void Update()
    {
        base.transform.position = new Vector3(base.transform.position.x, this.height, base.transform.position.z);
        
        // Displays raw health number and updates color dynamically
        UpdateHealthUI();
        HandleHealthRegen();

        if (!this.gameOver)
        {
            this.MouseMove();
            this.PlayerMove();
            this.StaminaCheck();
            this.GuiltCheck();
            this.CheckBaldiDistance();
        }

        if (this.cc.velocity.magnitude > 0f && this.gc != null) { this.gc.LockMouse(); }
        if (this.jumpRope && (base.transform.position - this.frozenPosition).magnitude >= 1f) { this.DeactivateJumpRope(); }
        if (this.sweepingFailsave > 0f) { this.sweepingFailsave -= Time.deltaTime; }
        else { this.sweeping = false; this.hugging = false; }
    }

    private void UpdateHealthUI()
    {
        if (this.healthbar != null) 
        { 
            this.healthbar.text = Mathf.CeilToInt(this.health).ToString(); 

            // Text color shifts based on HP
            if (this.health >= 7f)
                this.healthbar.color = Color.white;
            else if (this.health >= 4f)
                this.healthbar.color = Color.yellow;
            else
                this.healthbar.color = Color.red;
        }
    }

    private void HandleHealthRegen()
    {
        // Slowly regenerates 1 HP every 10 seconds if not recently hit
        if (this.health < 10f && this.hitCooldown <= 0f)
        {
            this.regenTimer += Time.deltaTime;
            if (this.regenTimer >= 10f)
            {
                this.health += 1f;
                this.regenTimer = 0f;
            }
        }
    }

    private void CheckBaldiDistance()
    {
        if (this.hitCooldown > 0f)
        {
            this.hitCooldown -= Time.deltaTime;
        }
        else if (this.baldi != null)
        {
            bool debugActive = (this.gc != null) && this.gc.debugMode;

            if (!debugActive)
            {
                float dist = Vector3.Distance(base.transform.position, this.baldi.transform.position);

                // If Baldi is close enough to slap
                if (dist <= 3.5f)
                {
                    TakeDamage(1f); // Takes 1 damage per hit
                    this.hitCooldown = 1.5f; // Cooldown before next hit
                    this.baldi.Pause(2f); // Stuns Baldi briefly so you can escape
                    this.regenTimer = 0f;
                }
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (this.gameOver) return;
        this.health -= amount;
        
        if (Camera.main != null && Camera.main.GetComponent<CameraScript>() != null) 
        {
            Camera.main.GetComponent<CameraScript>().Shake();
        }

        if (this.health <= 0f) 
        {
            this.health = 0f;
            GameOverSequence();
        }
    }

    public void Heal(float amount)
    {
        this.health = Mathf.Min(this.health + amount, 10f);
    }

    private void GameOverSequence()
    {
        this.gameOver = true;

        if (this.gc != null)
        {
            if (this.gc.mode == "endless")
            {
                if (this.gc.notebooks > PlayerPrefs.GetInt("HighBooks"))
                {
                    PlayerPrefs.SetInt("HighBooks", this.gc.notebooks);
                }
                PlayerPrefs.SetInt("CurrentBooks", this.gc.notebooks);
            }
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }

    private void OnTriggerEnter(Collider other)
    {
        string n = other.transform.name;
        
        if (n.Contains("Playtime") && !this.jumpRope && this.playtime != null && this.playtime.playCool <= 0f)
        {
            this.ActivateJumpRope();
        }
    }

    public void ActivateBoots() { this.bootsActive = true; base.StartCoroutine(this.BootTimer()); }
    private IEnumerator BootTimer() { float time = 15f; while (time > 0f) { time -= Time.deltaTime; yield return null; } this.bootsActive = false; }
    
    private void MouseMove() 
    { 
        this.playerRotation.eulerAngles = new Vector3(this.playerRotation.eulerAngles.x, this.playerRotation.eulerAngles.y, this.fliparoo); 
        this.playerRotation.eulerAngles += Vector3.up * Input.GetAxis("Mouse X") * this.mouseSensitivity * Time.timeScale * this.flipaturn; 
        base.transform.rotation = this.playerRotation; 
    }

    private void PlayerMove()
    {
        if (jumpRope) return;

        Vector3 v = base.transform.forward * Input.GetAxis("Forward") + base.transform.right * Input.GetAxis("Strafe");
        bool isRunning = Input.GetButton("Run") && stamina > 0 && v.magnitude > 0.1f;

        this.playerSpeed = isRunning ? runSpeed : walkSpeed;
        this.cc.Move(v.normalized * this.playerSpeed * Time.deltaTime);
        if (Camera.main != null)
        {
            float targetFOV = isRunning ? 75f : 60f;
            Camera.main.fieldOfView = Mathf.Lerp(Camera.main.fieldOfView, targetFOV, Time.deltaTime * 8f);
        }
    }

    private void StaminaCheck() { if (this.cc.velocity.magnitude > 0.1f && Input.GetButton("Run")) { this.stamina -= this.staminaRate * Time.deltaTime; } else if (this.stamina < this.maxStamina) { this.stamina += this.staminaRate * Time.deltaTime; } this.staminaBar.value = this.stamina; }
    public IEnumerator KeepTheHudOff() { while (this.gameOver) { if (this.hud != null) this.hud.enabled = false; yield return null; } }

    public void ResetGuilt(string type, float amount) { if (amount >= this.guilt) { this.guilt = amount; this.guiltType = type; } }
    private void GuiltCheck() { if (this.guilt > 0f) { this.guilt -= Time.deltaTime; } }

    public void ActivateJumpRope() { this.jumpRopeScreen.SetActive(true); this.jumpRope = true; this.frozenPosition = base.transform.position; }
    public void DeactivateJumpRope() { this.jumpRopeScreen.SetActive(false); this.jumpRope = false; }

    private void OnTriggerStay(Collider other) { string n = other.transform.name; if (n.Contains("Gotta Sweep")) { this.sweeping = true; this.sweepingFailsave = 1f; } else if (n.Contains("1st Prize") && this.firstPrize != null && this.firstPrize.velocity.magnitude > 5f) { this.hugging = true; this.sweepingFailsave = 1f; } }
    private void OnTriggerExit(Collider other) { string n = other.transform.name; if (n.Contains("Office Trigger")) { this.ResetGuilt("escape", this.door.lockTime); } else if (n.Contains("Gotta Sweep")) { this.sweeping = false; } else if (n.Contains("1st Prize")) { this.hugging = false; } }

    public GameControllerScript gc;
    public BaldiScript baldi;
    public DoorScript door;
    public PlaytimeScript playtime;
    public bool gameOver;
    public bool jumpRope;
    public bool sweeping, hugging, bootsActive;
    public CharacterController cc;
    public Slider staminaBar;
    
    public float health = 10f; 
    public TMP_Text healthbar; 
    private float hitCooldown = 0f;
    
    public Material blackSky;
    public Canvas hud;
    public GameObject jumpRopeScreen;
    public float maxStamina = 100f, staminaRate = 10f, stamina, walkSpeed, runSpeed, mouseSensitivity, height;
    public float fliparoo, flipaturn, guilt;
    public string guiltType;
    public Vector3 frozenPosition;
    public int principalBugFixer;
    public float sweepingFailsave;
    public NavMeshAgent gottaSweep, firstPrize;
    private float playerSpeed;
    private Quaternion playerRotation;
    private bool sensitivityActive;
}