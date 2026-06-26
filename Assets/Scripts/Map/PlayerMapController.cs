using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMapController : MonoBehaviour
{
    public PlayerMapAttack mapAttack;
    public GameController gameController;

    public float moveSpeed = 1f;
    public float collisionOffset = 0.01f;
    public ContactFilter2D movementFilter;
    bool canMove = true;

    Vector2 movementInput;
    Rigidbody2D rb;
    Animator animator;
    List<RaycastHit2D> castCollisions = new List<RaycastHit2D>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void HandleUpdate() // Called a certain number of times per second and recommended for physics
    {
        if(canMove)
        {
            if (movementInput != Vector2.zero)
            {
                bool success = TryMove(movementInput);

                if (!success)
                {
                    // Try to move on the X axis
                    success = TryMove(new Vector2(movementInput.x, 0f));

                    if (!success)
                    {
                        // Try to move on the Y axis
                        success = TryMove(new Vector2(0f, movementInput.y));
                    }
                
                }

                animator.SetBool("isWalking", success);
            }
            else
            {
                animator.SetBool("isWalking", false);
            }
        }
    }

    private bool TryMove(Vector2 direction)
    {
        if (direction != Vector2.zero)
        {
            int count = rb.Cast(
                direction,  // X and Y values between -1 and 1 that represent the direction from the body to look for collisions
                movementFilter, // Filter that determines where a collision can occur on such as layers to collide with
                castCollisions, // List of collisions to store the found collisions into after the Cast is finished
                moveSpeed * Time.fixedDeltaTime + collisionOffset   //The amount to case equal to the movement plus an offset
            );

            if (count == 0) // no collision
            {
                rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime); // move the body
                return true;
            }
            else
            {
                // Debug.Log("Collision Detected");
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    void OnMove (InputValue movementValue)
    {
        movementInput = movementValue.Get<Vector2>();

        if (movementInput.x != 0 && movementInput.y != 0) 
            movementInput = Vector2.zero; // restrict diagonal movement

        if (movementInput != Vector2.zero)
        {
            animator.SetFloat("XInput", movementInput.x);
            animator.SetFloat("YInput", movementInput.y);
        }
    }

    void OnFire()
    {
        animator.SetTrigger("knifeAttack");
    }

    public void KnifeAttackRight()
    {
        LockMovement();
        mapAttack.AttackRight();
    }

    public void KnifeAttackLeft()
    {
        LockMovement();
        mapAttack.AttackLeft();
    }

    public void KnifeAttackUp()
    {
        LockMovement();
        mapAttack.AttackUp();
    }

    public void KnifeAttackDown()
    {
        LockMovement();
        mapAttack.AttackDown();
    }

    public void EndKnifeAttack()
    {
        UnlockMovement();
        mapAttack.StopAttack();
    }

    public void LockMovement()
    {
        canMove = false;
    }

    public void UnlockMovement()
    {
        canMove = true;
    }

    public void TakeDamage()
    {
        animator.SetBool("isWalking", false);
        gameController.StartBattle();
    }

    public void Defeated()
    {
        animator.SetTrigger("Defeated");
    }

    // public void RemoveEnemy()
    // {
    //     Destroy(gameObject);
    // }
}

    // Simple Version
    // public float moveSpeed;
    // private bool isMoving;
    // private Vector2 input;

    // // Start is called before the first frame update
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
    //     if (!isMoving)
    //     {
    //         input.x = Input.GetAxisRaw("Horizontal");
    //         input.y = Input.GetAxisRaw("Vertical");

    //         if (input.x != 0) input.y = 0; // restrict diagonal movement
            
    //         if (input != Vector2.zero)
    //         {
    //             var targetPos = transform.position;
    //             targetPos.x += input.x;
    //             targetPos.y += input.y;

    //             StartCoroutine(Move(targetPos));
    //         }
    //     } 
    // }

    // IEnumerator Move(Vector3 targetPos)
    // {
    //     isMoving = true;

    //     while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
    //     {
    //         transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    //         yield return null;
    //     }

    //     transform.position = targetPos;
    //     isMoving = false;
    // }