using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
   
    public float distance;
    
    public LayerMask isLayer;

    public bool isfront;

    private float timer;

    public float mDamage;

    public float addManaForce;

    public ManaSystem playerMana;   
    
    // Start is called before the first frame update
    void Start()
    {
        Invoke("DestroyBullet", 2);
        playerMana = GameObject.Find("Heroine_Gun").GetComponent<ManaSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit2D ray = Physics2D.Raycast(transform.position, transform.right, distance, isLayer);
        if(ray.collider != null)
         {
            if(ray.collider.tag == "Enemy")
            {
                Debug.Log("∏Ì¡ﬂ");
                if(ray.collider.GetComponent<MonsterMove>() != null )
                    ray.collider.GetComponent<MonsterMove>().GetDamge(mDamage);
               
                if (ray.collider.GetComponent<Boss>() != null)
                    ray.collider.GetComponent<Boss>().GetDamage(mDamage);
                
                
                playerMana.AddMana(addManaForce);
            }
            Destroybullet();
         }

        if (isfront)
        {
            transform.Translate(transform.right * speed * Time.deltaTime);
        }
        else
        {
            transform.Translate(transform.right * -1 * speed * Time.deltaTime) ;
        }

        //∫“∑ø ∆ƒ±´
        {
            timer += Time.deltaTime;

            if (timer > 1)
            {
                Destroy(gameObject);
            }
        }

     }


    void Destroybullet()
    {
        Destroy(gameObject);
    }
}

