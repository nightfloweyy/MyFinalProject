using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    public GameObject hitParticlePrefab;
    private bool hasHitThisSwing = false;

    void OnEnable()
    {
        hasHitThisSwing = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHitThisSwing || EnemyScript.isPlayerDead) return;

        if (other.CompareTag("Player"))
        {
            ProtoganistPlayer player = other.GetComponentInParent<ProtoganistPlayer>();
            if (player != null)
            {
                hasHitThisSwing = true;

                Vector3 hitPos = other.ClosestPoint(transform.position);
                hitPos.z = transform.position.z;

                if (hitParticlePrefab != null)
                {
                    GameObject fx = Instantiate(hitParticlePrefab, hitPos, Quaternion.identity);
                    Destroy(fx, 2f);
                }

                player.Hurt();
            }
        }
    }
}
