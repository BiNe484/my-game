using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float force = 10f;
    public float upwardForce = 5f;
    public float damage = 20f;

    [Header("Spin")]
    public float spinForce = 20f; // tốc độ xoay

    public GameObject hitEffect;
    public AudioClip hitSound;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 🔥 bay theo firePoint
        Vector3 dir = transform.right;
        rb.linearVelocity = dir * force + Vector3.up * upwardForce;

        // 🔥 XOAY NHƯ CỤC GẠCH
        rb.angularVelocity = new Vector3(
            Random.Range(-10f, 10f),
            Random.Range(-10f, 10f),
            Random.Range(-10f, 10f)
        );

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
        
        if (hitEffect != null)
        {
            GameObject fx = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        if (hitSound != null)
            AudioSource.PlayClipAtPoint(hitSound, transform.position);

        Destroy(gameObject);
    }
}