using UnityEngine;

public class alienControl : MonoBehaviour
{
    public float speed = 5.0f;
    public LayerMask obstacleMask;
    private Rigidbody2D rb2d;
    private AlienManager manager;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 9.0f;
    public float fireDelay = 2.0f;
    private float fireTimer = 0.0f;
    private Transform playerTarget;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        if (rb2d == null)
        {
            enabled = false;
            return;
        }

        manager = Object.FindAnyObjectByType<AlienManager>();
        if (manager != null)
        {
            manager.aliens.Add(this);
        }

        EnsureFirePoint();

        var vel = rb2d.linearVelocity;
        vel.x = speed;
        vel.y = 0f;
        rb2d.linearVelocity = vel;
    }

    void Update()
    {
        Vector2 origin = transform.position + new Vector3(rb2d.linearVelocity.x > 0 ? 0.5f : -0.5f, 0, 0);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right * Mathf.Sign(rb2d.linearVelocity.x), 0.1f, obstacleMask);

        if (hit.collider != null && manager != null)
        {
            manager.ChangeDirectionForAll();
        }

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireDelay)
        {
            Fire();
            fireTimer = 0.0f;
        }
    }

    void OnDestroy()
    {
        if (manager != null && manager.aliens.Contains(this))
        {
            manager.aliens.Remove(this);
        }
    }

    public void ChangeState()
    {
        var vel = rb2d.linearVelocity;
        vel.x *= -1;
        rb2d.linearVelocity = vel;
    }

    public void Fire()
    {
        if (bulletPrefab == null) return;

        Transform spawnPoint = firePoint != null ? firePoint : transform;
        GameObject bulletObject = Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
        bulletObject.tag = "Untagged";

        // Garante comportamento de bala inimiga mesmo se o prefab estiver com script do player.
        bullet playerBulletScript = bulletObject.GetComponent<bullet>();
        if (playerBulletScript != null)
        {
            Destroy(playerBulletScript);
        }

        if (bulletObject.GetComponent<alienBullet>() == null)
        {
            bulletObject.AddComponent<alienBullet>();
        }

        Rigidbody2D bulletRb2d = bulletObject.GetComponent<Rigidbody2D>();

        if (bulletRb2d != null)
        {
            Vector2 bulletDirection = GetBulletDirection(spawnPoint.position);
            bulletRb2d.linearVelocity = bulletDirection * bulletSpeed;
        }
    }

    public void alienBullet()
    {
        Fire();
    }

    private void EnsureFirePoint()
    {
        if (firePoint != null) return;

        Transform existing = transform.Find("FirePoint");
        if (existing != null)
        {
            firePoint = existing;
            return;
        }

        GameObject point = new GameObject("FirePoint");
        point.transform.SetParent(transform, false);
        point.transform.localPosition = new Vector3(0f, -0.35f, 0f);
        point.transform.localRotation = Quaternion.identity;
        firePoint = point.transform;
    }

    private Vector2 GetBulletDirection(Vector3 spawnPosition)
    {
        if (playerTarget == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                playerTarget = playerObject.transform;
            }
        }

        if (playerTarget != null)
        {
            Vector2 toPlayer = (playerTarget.position - spawnPosition);
            if (toPlayer.sqrMagnitude > 0.001f)
            {
                return toPlayer.normalized;
            }
        }

        return -Vector2.up;
    }
}
