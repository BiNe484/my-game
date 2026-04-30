using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float rotateSpeed = 10f;
    public AudioClip takeDamageSound;

    private Rigidbody rb;
    private bool isGrounded;

    [Header("Player Health")]
    public float maxHealth = 100f;
    private float currentHealth;

    public Slider healthSlider;
    public Transform respawnPoint;

    public float respawnDelay = 1.5f;

    [Header("UI")]
    public Image cooldownOverlayJ;
    public Text cooldownTextJ;

    public Image cooldownOverlayK;
    public Text cooldownTextK;

    public Image cooldownOverlayL;
    public Text cooldownTextL;

    [Header("Skill J - Normal Projectile")]
    public GameObject projectilePrefab;
    public float cooldownJ = 3f;
    private float cooldownTimerJ = 0f;
    public AudioClip throwSoundJ;

    [Header("Skill K - Coconut Projectile")]
    public GameObject projectileCoconutPrefab;
    public float cooldownK = 5f;
    private float cooldownTimerK = 0f;
    public AudioClip throwSoundK;

    [Header("Skill L - Ultimate Projectile")]
    public GameObject projectileUltimatePrefab;
    public float ultimateCooldown = 8f;
    private float ultimateTimer = 0f;
    public AudioClip throwSoundUltimate;
    public AudioSource ultimateAudioSource;
    public GameObject ultimateUI;
    public CameraFollow camFollow;

    public Transform firePoint;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void FixedUpdate()
    {
        float move = 0f;

        if (Input.GetKey(KeyCode.A)) move = -1f;
        if (Input.GetKey(KeyCode.D)) move = 1f;

        rb.linearVelocity = new Vector3(move * moveSpeed, rb.linearVelocity.y, 0);
    }

    void Update()
    {
        if (isCastingUltimate) return;
        float move = Input.GetAxisRaw("Horizontal");

        // xoay nhân vật
        if (move != 0)
        {
            float targetYRotation = (move > 0) ? 0f : -180f;

            Quaternion targetRotation = Quaternion.Euler(0f, targetYRotation, 0f);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * rotateSpeed
            );
        }

        // jump
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0);
        }

        // 🔥 skill J
        if (Input.GetKeyDown(KeyCode.J) && cooldownTimerJ <= 0f)
        {
            ThrowProjectile();
            cooldownTimerJ = cooldownJ;
        }

        // 🔥 skill K (Coconut)
        if (Input.GetKeyDown(KeyCode.K) && cooldownTimerK <= 0f)
        {
            ThrowCoconut();
            cooldownTimerK = cooldownK;
        }

        // 🔥 skill L (Broom)
        if (Input.GetKeyDown(KeyCode.L) && ultimateTimer <= 0f)
        {
            StartCoroutine(UltimateRoutine());
            ultimateTimer = ultimateCooldown;
        }

        // giảm cooldown
        if (cooldownTimerJ > 0f)
            cooldownTimerJ -= Time.deltaTime;

        if (cooldownTimerK > 0f)
            cooldownTimerK -= Time.deltaTime;

        if (ultimateTimer > 0f)
            ultimateTimer -= Time.deltaTime;

        UpdateCooldownUI();
    }

    void UpdateCooldownUI()
    {
        if (cooldownTimerJ > 0)
        {
            cooldownOverlayJ.gameObject.SetActive(true);

            cooldownTextJ.text = cooldownTimerJ.ToString("F1");
            cooldownTextJ.gameObject.SetActive(true);
        }
        else
        {
            cooldownOverlayJ.gameObject.SetActive(false);
            cooldownTextJ.gameObject.SetActive(false);
        }

        if (cooldownTimerK > 0)
        {
            cooldownOverlayK.gameObject.SetActive(true);

            cooldownTextK.text = cooldownTimerK.ToString("F1");
            cooldownTextK.gameObject.SetActive(true);
        }
        else
        {
            cooldownOverlayK.gameObject.SetActive(false);
            cooldownTextK.gameObject.SetActive(false);
        }
        if (ultimateTimer > 0)
        {
            cooldownOverlayL.gameObject.SetActive(true);

            cooldownTextL.text = ultimateTimer.ToString("F1");
            cooldownTextL.gameObject.SetActive(true);
        }
        else
        {
            cooldownOverlayL.gameObject.SetActive(false);
            cooldownTextL.gameObject.SetActive(false);
        }

    }

    void ThrowProjectile()
    {
        Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        if (throwSoundJ != null)
        {
            AudioSource.PlayClipAtPoint(throwSoundJ, firePoint.position);
        }
    }

    void ThrowCoconut()
    {
        Instantiate(
            projectileCoconutPrefab,
            firePoint.position,
            firePoint.rotation
        );

        if (throwSoundK != null)
        {
            AudioSource.PlayClipAtPoint(throwSoundK, firePoint.position);
        }
    }
    private bool isCastingUltimate = false;
    IEnumerator UltimateRoutine()
    {
        isCastingUltimate = true;

        // 🧊 freeze player
        rb.linearVelocity = Vector3.zero;

        // 🧊 slow time
        Time.timeScale = 0.05f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        // 🎥 bật camera zoom
        if (camFollow != null)
            camFollow.isUltimate = true;

        // 🟣 bật UI
        if (ultimateUI != null)
            ultimateUI.SetActive(true);
        if (throwSoundUltimate != null)
        {
            ultimateAudioSource.pitch = 1f; // giữ âm thanh bình thường
            ultimateAudioSource.ignoreListenerPause = true;
            ultimateAudioSource.clip = throwSoundUltimate;
            ultimateAudioSource.Play();
        }

        // ⏳ chờ zoom + UI hiện
        yield return new WaitForSecondsRealtime(1.2f);

        // 🟣 tắt UI (hiệu ứng thu vào)
        if (ultimateUI != null)
            ultimateUI.SetActive(false);

        // 🎥 trả camera về bình thường
        camFollow.isUltimate = false;

        // ⏳ delay nhẹ cho “đã”
        yield return new WaitForSecondsRealtime(0.3f);

        // 🔄 trả time về bình thường TRƯỚC
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        // 💥 BẮN SAU KHI TIME NORMAL
        // 🚀 spawn ra trước mặt để không bị kẹt trong player
        Vector3 spawnPos = firePoint.position + firePoint.right * 1f;

        GameObject proj = Instantiate(
            projectileUltimatePrefab,
            spawnPos,
            firePoint.rotation
        );

        // 🚫 ignore va chạm với toàn bộ player
        Collider[] playerCols = GetComponentsInChildren<Collider>();
        Collider projCol = proj.GetComponent<Collider>();

        foreach (Collider col in playerCols)
        {
            Physics.IgnoreCollision(projCol, col);
        }

        isCastingUltimate = false;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Ground")) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (takeDamageSound != null)
        {
            AudioSource.PlayClipAtPoint(takeDamageSound, firePoint.position);
        }

        if (currentHealth < 0)
            currentHealth = 0;


        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            StartCoroutine(RespawnRoutine());
        }
    }
    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }
    IEnumerator RespawnRoutine()
    {
        // tắt điều khiển
        isCastingUltimate = true;

        // reset velocity
        rb.linearVelocity = Vector3.zero;

        // (optional) ẩn player
        gameObject.SetActive(false);

        yield return new WaitForSeconds(respawnDelay);

        // hồi sinh
        transform.position = respawnPoint.position;

        currentHealth = maxHealth;
        UpdateHealthUI();

        gameObject.SetActive(true);

        isCastingUltimate = false;
    }

}