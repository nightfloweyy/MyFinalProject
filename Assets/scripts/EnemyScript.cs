
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class EnemyScript : MonoBehaviour
{
    public int enemyHealth = 100;
    public Animator enemyAnimController;
    public TextMeshProUGUI eHealthText;
    private bool isDead = false;

    public UnityEngine.UI.Slider healthBar;
    public GameObject gameOverPanel,inGamePanel,losePanel;
    public GameObject fireball;
    public Transform firepoint;
    public static bool isPlayerDead = false;
    public GameObject swordHitbox;
    public GameObject hitParticlePrefab;
    public Transform hitPoint;
    private bool losePanelShown = false;
    public AudioSource musicSource;
    public AudioClip musicClip;




    void Start()
    {
        isPlayerDead = false;
        StartCoroutine(ThrowProjectile());
        isPlayerDead = false;
        isDead = false;
        losePanel.SetActive(false);
        StartCoroutine(ThrowProjectile());
        StartCoroutine(MeleeAttackLoop());
        if (musicSource != null && musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.Play();
        }

    }

    void Update()
    {
        if (isPlayerDead && !isDead && !losePanelShown)
        {
            losePanelShown = true;
            StopAllCoroutines();
            if (swordHitbox != null) swordHitbox.SetActive(false);
            if (inGamePanel != null) inGamePanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(true);
        }
    }

    IEnumerator ThrowProjectile()
    {
        if (isPlayerDead || enemyHealth <= 0) yield break;
        int randomSecond = Random.Range(1, 4);
        yield return new WaitForSeconds(randomSecond);
        Vector3 spawnPos = firepoint != null ? firepoint.position : transform.position + Vector3.up * 1.2f;
        GameObject fireballObject = Instantiate(fireball, spawnPos, Quaternion.identity);
        fireballObject.GetComponent<Projectile>().isRightDirection = false;
        StartCoroutine(ThrowProjectile());
    }





    public void Hurt(int damage)
    {
        if (isDead || enemyHealth <= 0) return;
        enemyHealth = Mathf.Max(0, enemyHealth - damage);

        if (hitParticlePrefab != null)
        {
            Vector3 spawnPos = hitPoint != null ? hitPoint.position : transform.position + Vector3.up * 0.8f;
            GameObject fx = Instantiate(hitParticlePrefab, spawnPos, Quaternion.identity);
            Destroy(fx, 2f); 
        }

        if (healthBar != null)
            healthBar.value = enemyHealth;

        if (eHealthText != null)
            eHealthText.text = "Enemy Health: " + enemyHealth;

        if (enemyAnimController != null)
        {
            enemyAnimController.ResetTrigger("Hurt");
            enemyAnimController.SetTrigger("Hurt");
        }

        if (enemyHealth <= 0)
        {
            Death();
            if (inGamePanel != null) inGamePanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }
    }


    public void Death()
    {
        isDead = true;
        CancelInvoke(nameof(SwordHit));
        StopAllCoroutines();

        if (swordHitbox != null) swordHitbox.SetActive(false);

        if (enemyAnimController != null)
            enemyAnimController.SetTrigger("Death");
        if (musicSource != null)
            musicSource.Stop();

    }

    IEnumerator MeleeAttackLoop()
    {
        while (!isDead && !isPlayerDead && enemyHealth > 0)
        {
            yield return new WaitForSeconds(Random.Range(3f, 4f));
            if (isDead || isPlayerDead || enemyHealth <= 0) yield break;

            if (enemyAnimController != null)
                enemyAnimController.SetTrigger("Attack");

            yield return new WaitForSeconds(0.2f); 
            if (swordHitbox != null && !isDead && !isPlayerDead)
            {
                swordHitbox.SetActive(true);
                yield return new WaitForSeconds(0.15f); 
                swordHitbox.SetActive(false);
            }
        }
    }

    void SwordHit()
    {
        if (isDead || isPlayerDead || enemyHealth <= 0) return;

        ProtoganistPlayer player = FindFirstObjectByType<ProtoganistPlayer>();
        if (player == null) return;

        if (Vector2.Distance(transform.position, player.transform.position) <= 2.2f)
            player.Hurt();
    }







}
