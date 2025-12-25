using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAttack : MonoBehaviour
{
    private Animator anim;
    private playerMovement playerMovement;
    public float attackCooldown;
    public Transform firepoint;
    public GameObject[] bullets;
    private float cooldownTimer = Mathf.Infinity;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<playerMovement>();

    }


    private void Update()
    {
        if(Input.GetMouseButton(0) && cooldownTimer > attackCooldown && playerMovement.canAttack())
            Attack();

        cooldownTimer += Time.deltaTime;

    }

    private void Attack()
    {
        anim.SetTrigger("attack");
        cooldownTimer = 0;
        

        bullets[FindBullet()].transform.position = firepoint.position;
        bullets[FindBullet()].GetComponent<Projectile>().SetDirection(Mathf.Sign(transform.localScale.x));
    }

    private int FindBullet()
    {
        for(int i = 0; i < bullets.Length; i++)
        {
            if(!bullets[i].activeInHierarchy)
              return i;
        }
            return 0;
    }
}
