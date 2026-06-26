using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyMap : MonoBehaviour
{
    public GameController gameController;
    Animator animator;
    public MapDetectionZone detectionZone;
    public float moveSpeed = 100;
    Rigidbody2D rb;
    public float health = 100;
    // bool canMove = true;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void FixedUpdate()
    {
        if (detectionZone.detectedObjs.Count > 0)
        {
            animator.SetBool("isWalking", true);
            Vector2 direction = (detectionZone.detectedObjs[0].transform.position - transform.position).normalized;
            rb.AddForce(direction * moveSpeed * Time.fixedDeltaTime);
        }
    }

    public void TakeDamage()
    {
        gameController.StartBattle();
    }

    public void Defeated()
    {
        animator.SetTrigger("Defeated");
    }

    public void RemoveEnemy()
    {
        Destroy(gameObject);
    }

    // public void LockMovement()
    // {
    //     canMove = false;
    // }

    // public void UnlockMovement()
    // {
    //     canMove = true;
    // }
}