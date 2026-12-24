using UnityEngine;

public class Projectile : MonoBehaviour
{
    public bool isHit = false, isRightDirection = true;
    public GameObject hitParticlePrefab;

    void Update()
    {
        if (!isHit)
        {
            if (isRightDirection)
                transform.Translate(Vector2.right * 5 * Time.deltaTime);
            else
                transform.Translate(Vector2.left * 5 * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isHit) return;

        if (collision.CompareTag("Wall"))
        {
            HitAndDestroy(transform.position, spawnParticle: false);
        }
        else if (collision.CompareTag("Player"))
        {
            if (!EnemyScript.isPlayerDead)
            {
                ProtoganistPlayer player = collision.GetComponentInParent<ProtoganistPlayer>();
                if (player != null)
                {
                    player.Hurt();
                }
            }

            Vector3 hitPos = collision.ClosestPoint(transform.position);
            HitAndDestroy(hitPos, spawnParticle: true);
        }
    }

    void HitAndDestroy(Vector3 hitPos, bool spawnParticle)
    {
        isHit = true;

        if (spawnParticle && hitParticlePrefab != null)
        {
            GameObject fx = Instantiate(hitParticlePrefab, hitPos, Quaternion.identity);
            Destroy(fx, 2f);
        }

        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(false);
        if (transform.childCount > 1) transform.GetChild(1).gameObject.SetActive(true);
        Invoke(nameof(DestroyItSelf), 1.0f);
    }

    void DestroyItSelf()
    {
        Destroy(gameObject);
    }
}