using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    public float boom_Time;
    public float boom_Scale;
    public LayerMask attackLayer;
    public float speed;

    public float distance;

    public bool isfront;

    public float mDamage;
    public GameObject effect;


    private void Update()
    {
        if (boom_Time > 0)
            boom_Time -= Time.deltaTime;
        if (boom_Time <= 0)
            Boom();

        if (isfront)
        {
            transform.Translate(transform.right * speed * Time.deltaTime);
        }
        else
        {
            transform.Translate(transform.right * -1 * speed * Time.deltaTime);
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Boom();
        }   
    }

    void Boom()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapCircleAll(transform.position, boom_Scale, attackLayer);
        foreach(Collider2D coll in collider2Ds)
        {
            if(coll.CompareTag("Enemy"))
            {
                coll.GetComponent<MonsterMove>().GetDamge(mDamage);
            }
        }

        GameObject _effect = Instantiate(effect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, boom_Scale);
    }
}
