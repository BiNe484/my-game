using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 3f;
    public float maxHealth = 50f;
    private float currentHealth;

    [Header("AI")]
    public float detectionRange = 6f;
    public float wanderTimeMin = 2f;
    public float wanderTimeMax = 5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip moveSound;
    public AudioClip deathSound;
    public float soundTimeMin = 3f;
    public float soundTimeMax = 8f;

    private float soundTimer;
    private bool isDead = false;

    private Transform player;
    private Rigidbody rb;

    private float wanderTimer;
    private int moveDirection = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentHealth = maxHealth;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // 🔊 setup 3D sound
        if (audioSource != null)
        {
            audioSource.spatialBlend = 1f; // 3D hoàn toàn
            audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;

        SetNewWander();
        SetNewSoundTimer();
    }

    void Update()
    {
        if (player == null || isDead) return;

        HandleMoveSound();

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            Wander();
        }
    }

    // =========================
    // 🔊 MOVE SOUND (1 CLIP)
    // =========================
    void HandleMoveSound()
    {
        // chỉ phát khi đang di chuyển
        if (rb.linearVelocity.x == 0) return;

        soundTimer -= Time.deltaTime;

        if (soundTimer <= 0f)
        {
            if (moveSound != null && audioSource != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f); // cho tự nhiên hơn
                audioSource.PlayOneShot(moveSound);
            }

            SetNewSoundTimer();
        }
    }

    void SetNewSoundTimer()
    {
        soundTimer = Random.Range(soundTimeMin, soundTimeMax);
    }

    // =========================
    // 🏃 CHASE
    // =========================
    void ChasePlayer()
    {
        float dir = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = new Vector3(dir * moveSpeed, rb.linearVelocity.y, 0);

        transform.rotation = (dir > 0)
            ? Quaternion.Euler(0, 0, 0)
            : Quaternion.Euler(0, 180, 0);
    }

    // =========================
    // 🎲 WANDER
    // =========================
    void Wander()
    {
        wanderTimer -= Time.deltaTime;

        if (wanderTimer <= 0f)
        {
            SetNewWander();
        }

        rb.linearVelocity = new Vector3(moveDirection * moveSpeed * 0.5f, rb.linearVelocity.y, 0);

        if (moveDirection != 0)
        {
            transform.rotation = (moveDirection > 0)
                ? Quaternion.Euler(0, 0, 0)
                : Quaternion.Euler(0, 180, 0);
        }
    }

    void SetNewWander()
    {
        wanderTimer = Random.Range(wanderTimeMin, wanderTimeMax);

        int rand = Random.Range(0, 3);
        if (rand == 0) moveDirection = -1;
        else if (rand == 1) moveDirection = 1;
        else moveDirection = 0;
    }

    // =========================
    // 💥 DAMAGE
    // =========================
    public void TakeDamage(float damageAmount, Vector3 hitDirection)
    {
        if (isDead) return;

        currentHealth -= damageAmount;

        if (rb != null)
        {
            rb.AddForce(hitDirection * 5f, ForceMode.Impulse);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        // 🔊 phát sound chết
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        // 🫥 ẩn enemy (mesh + collider)
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = false;
        }

        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // ⏳ delay 5s cho sound chạy hết
        Destroy(gameObject, 5f);
    }

    // =========================
    // 👊 HIT PLAYER
    // =========================
    void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController p = collision.gameObject.GetComponent<PlayerController>();
            if (p != null)
            {
                p.TakeDamage(10f);
            }
        }
    }
}