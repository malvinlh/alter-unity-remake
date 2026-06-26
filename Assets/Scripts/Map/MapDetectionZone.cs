using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapDetectionZone : MonoBehaviour
{
    public PlayerMapController player;

    public List<Collider2D> detectedObjs = new List<Collider2D>();
    public Collider2D detectionCollider; // Collider for detecting the player
    public Collider2D leftAttackRangeCollider;
    public Collider2D rightAttackRangeCollider;
    public Collider2D upAttackRangeCollider;
    public Collider2D downAttackRangeCollider;
    Animator animator;
    public SpriteRenderer spriteRenderer;

    private void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("Player Detected in " + gameObject.name);
            detectedObjs.Add(collision);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            detectedObjs.Remove(collision);
            animator.SetBool("isWalking", false);
        }
    }

    private void Update()
    {
        bool playerInAttackRange = false;

        foreach (Collider2D playerCollider in detectedObjs)
        {
            if (IsPlayerInAttackRange(leftAttackRangeCollider, playerCollider))
            {
                // Perform the left attack logic here
                spriteRenderer.flipX = false;
                animator.SetBool("isAttack", true);
                animator.SetBool("isWalking", false);
                playerInAttackRange = true;
                player.TakeDamage();
            }

            if (IsPlayerInAttackRange(rightAttackRangeCollider, playerCollider))
            {
                // Perform the right attack logic here
                spriteRenderer.flipX = true;
                animator.SetBool("isAttack", true);
                animator.SetBool("isWalking", false);
                playerInAttackRange = true;
                player.TakeDamage();
            }

            if (IsPlayerInAttackRange(upAttackRangeCollider, playerCollider))
            {
                // Perform the up attack logic here
                spriteRenderer.flipX = true;
                animator.SetBool("isAttack", true);
                animator.SetBool("isWalking", false);
                playerInAttackRange = true;
                player.TakeDamage();
            }

            if (IsPlayerInAttackRange(downAttackRangeCollider, playerCollider))
            {
                // Perform the down attack logic here
                spriteRenderer.flipX = false;
                animator.SetBool("isAttack", true);
                animator.SetBool("isWalking", false);
                playerInAttackRange = true;
                player.TakeDamage();
            }
        }

        if (!playerInAttackRange)
        {
            // Player is not in any attack range, set the boolean to false
            animator.SetBool("isAttack", false);
        }
    }

    private bool IsPlayerInAttackRange(Collider2D attackRangeCollider, Collider2D playerCollider)
    {
        return attackRangeCollider.IsTouching(playerCollider);
    }
}