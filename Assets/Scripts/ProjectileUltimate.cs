using UnityEngine;

public class ProjectileUltimate : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 25f;
    public float damage = 30f;

    [Header("Effect")]
    public GameObject hitEffect;
    public AudioClip hitSound;

    private Rigidbody rb;
    private bool hasHit = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = transform.right * speed;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Collider[] playerCols = player.GetComponentsInChildren<Collider>();
            Collider myCol = GetComponent<Collider>();

            foreach (Collider col in playerCols)
            {
                Physics.IgnoreCollision(myCol, col);
            }
        }

        Destroy(gameObject, 5f);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            return;
        BasicEnemy enemy = collision.gameObject.GetComponent<BasicEnemy>();

        if (enemy != null)
        {
            Vector3 hitDir = (collision.transform.position - transform.position).normalized;
            enemy.TakeDamage(damage, hitDir);
        }

        if (hasHit) return;
        hasHit = true;

        // 💥 effect
        if (hitEffect != null)
        {
            GameObject fx = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        // 🔊 sound
        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        Destroy(gameObject);
    }
}