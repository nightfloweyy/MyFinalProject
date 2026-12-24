
using JetBrains.Annotations;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class ProtoganistPlayer : MonoBehaviour
{
    public Animator heroAnim;
    public int health = 100;
    public bool onGround;
    public bool isDead = false;
    public GameObject fireball;
    public Transform attackPoint;       
    public float attackRange = 0.8f;    
    public LayerMask enemyLayers;       
    public int attackDamage = 10;       

    public EnemyScript enemyScript;
    public TextMeshProUGUI pHealthText;




    void Update()
    {
        if (pHealthText != null)
            pHealthText.text = "Player Health: " + health;

        if (isDead == false)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                Attack();
            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame && onGround == true)
            {
                Jump();
                GetComponent<Rigidbody2D>().AddForce(Vector2.up * 9, ForceMode2D.Impulse);
            }

            if (Keyboard.current.aKey.isPressed)
            {
                heroAnim.SetBool("Run", true);
                transform.Translate(Vector2.left * 5 * Time.deltaTime);
            }
            else if (Keyboard.current.dKey.isPressed)
            {
                heroAnim.SetBool("Run", true);
                transform.Translate(Vector2.right * 5 * Time.deltaTime);
            }
            else if (!Keyboard.current.anyKey.wasPressedThisFrame)
            {
                heroAnim.SetBool("Run", false);
            }

            if (Keyboard.current.xKey.wasPressedThisFrame)
            {
                Hurt();
            }
            if (Keyboard.current.kKey.wasPressedThisFrame)
            {
                Death();
            }
            if (Keyboard.current.fKey.isPressed)
            {
                BlockIdle();
            }
            else if (!Keyboard.current.anyKey.wasPressedThisFrame)
            {
                heroAnim.SetBool("BlockIdle", false);
            }
        }
    }

    public void Attack()
    {
        heroAnim.SetTrigger("Attack");
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyScript es = enemy.GetComponent<EnemyScript>();
            if (es != null)
            {
                es.Hurt(attackDamage);
            }
        }

    }
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }




    public void BlockIdle()
    {
        heroAnim.SetBool("BlockIdle", true);
    }
    public void Block()
    {
        heroAnim.SetTrigger("Block");
    }
    public void Jump()
    {
        heroAnim.SetTrigger("Jump");
    }
    public void Run()
    {
        heroAnim.SetBool("Run", true);
    }
    public void Hurt()
    {
        if (isDead) return; 

        heroAnim.SetTrigger("Hurt");
        health = Mathf.Max(0, health - 10);
        if (pHealthText != null)
            pHealthText.text = "Player Health: " + health;

        if (health <= 0)
        {
            health = 0;
            Death();
        }
    }

    public void Death()
    {
        heroAnim.SetBool("Death", true);
        isDead = true;
        if (pHealthText != null)
            pHealthText.text = "Player Health: 0";
        enabled = false;
        EnemyScript.isPlayerDead = true;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            onGround = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            onGround = false;
    }

    













}
