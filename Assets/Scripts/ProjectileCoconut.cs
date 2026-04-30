using UnityEngine;
using System.Collections.Generic;

public class ProjectileCoconut : MonoBehaviour
{
    public float damage = 20f;
    [Header("Movement")]
    public float force = 10f;
    public float upwardForce = 5f;

    [Header("Explosion")]
    public int childCount = 6;
    public GameObject projectilePrefab;

    [Header("Effect")]
    public GameObject hitEffect;
    public AudioClip hitSound;

    [Header("Child Effect")]
    public GameObject childHitEffect;
    public AudioClip childHitSound;

    private Rigidbody rb;

    [HideInInspector]
    public bool isChildProjectile = false;

    private bool hasExploded = false;
    private bool canExplode = false;
    private bool hasCustomVelocity = false; // 🔥 FIX CHÍNH

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // CHỈ set velocity nếu KHÔNG phải đạn con
        if (!hasCustomVelocity)
        {
            Vector3 dir = transform.right;
            rb.linearVelocity = dir * force + Vector3.up * upwardForce;
        }

        // delay tránh nổ ngay khi spawn
        Invoke(nameof(EnableExplosion), 0.1f);

        Destroy(gameObject, 5f);
    }

    void EnableExplosion()
    {
        canExplode = true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!canExplode) return;

        if (collision.gameObject.CompareTag("Player"))
            return;

        BasicEnemy enemy = collision.gameObject.GetComponent<BasicEnemy>();

        if (enemy != null)
        {
            Vector3 hitDir = (collision.transform.position - transform.position).normalized;
            enemy.TakeDamage(damage, hitDir);
        }

        if (hasExploded) return;

        hasExploded = true;

        
        Explode();
    }

    void Explode()
    {
        // EFFECT
        if (hitEffect != null)
        {
            GameObject fx = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        // CHỈ boom cha spawn con
        if (!isChildProjectile)
        {
            List<Collider> childCols = new List<Collider>();
            Collider parentCol = GetComponent<Collider>();

            for (int i = 0; i < childCount; i++)
            {
                // 🎲 RANDOM HƯỚNG THẬT
                Vector3 dir = Random.onUnitSphere;

                // tránh bắn xuống đất
                if (dir.y < 0)
                    dir.y = Mathf.Abs(dir.y);

                dir.Normalize();

                // spawn xa ra để không dính collider
                Vector3 spawnPos = transform.position + dir * 1f;

                // random rotation cho đẹp
                Quaternion rot = Random.rotation;

                GameObject child = Instantiate(projectilePrefab, spawnPos, rot);

                // scale nhỏ lại
                child.transform.localScale = transform.localScale * 0.5f;

                Rigidbody childRb = child.GetComponent<Rigidbody>();

                // 🔥 SET velocity NGAY tại đây
                childRb.linearVelocity =
                    dir * force * Random.Range(0.5f, 0.8f) +
                    Vector3.up * upwardForce * Random.Range(0.2f, 0.5f);

                ProjectileCoconut pc = child.GetComponent<ProjectileCoconut>();

                // 🔥 QUAN TRỌNG: tránh bị Start() override
                pc.hasCustomVelocity = true;
                pc.isChildProjectile = true;

                pc.hitEffect = childHitEffect;
                pc.hitSound = childHitSound;

                Collider childCol = child.GetComponent<Collider>();
                childCols.Add(childCol);

                // ignore va chạm với cha
                if (parentCol != null && childCol != null)
                {
                    Physics.IgnoreCollision(parentCol, childCol);
                }
            }

            // ignore va chạm giữa các con
            for (int i = 0; i < childCols.Count; i++)
            {
                for (int j = i + 1; j < childCols.Count; j++)
                {
                    Physics.IgnoreCollision(childCols[i], childCols[j]);
                }
            }
        }

        Destroy(gameObject);
    }
}