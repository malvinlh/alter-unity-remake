using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMapAttack : MonoBehaviour
{
    Vector2 rightAttackOffset;
    public Collider2D knifeCollider;

    void Start()
    {
        rightAttackOffset = transform.position;
    }

    public void AttackRight()
    {
        print("AttackRight");
        knifeCollider.enabled = true;
        transform.localPosition = rightAttackOffset;
    }

    public void AttackLeft()
    {
        print("AttackLeft");
        knifeCollider.enabled = true;
        transform.localPosition = new Vector2(rightAttackOffset.x * -1, rightAttackOffset.y);
    }

    public void AttackUp()
    {
        print("AttackUp");
        knifeCollider.enabled = true;
        transform.localPosition = new Vector2(rightAttackOffset.x - rightAttackOffset.x, rightAttackOffset.y + 0.21f);
    }

    public void AttackDown()
    {
        print("AttackDown");
        knifeCollider.enabled = true;
        transform.localPosition = new Vector2(rightAttackOffset.x - rightAttackOffset.x, rightAttackOffset.y - 0.19f);
    }

    public void StopAttack()
    {
        knifeCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            print("Enemy Hit");
            EnemyMap enemy = other.GetComponent<EnemyMap>();

            if (enemy != null)
            {
                enemy.TakeDamage();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
