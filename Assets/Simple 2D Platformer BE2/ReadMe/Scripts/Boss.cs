using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Boss : MonoBehaviour
{
    public int fage = 1;
    public int damage;
    public GameObject player;
    public int Direction = 0;
    public float speed;
    public Rigidbody2D rb;
    public float hp;
    public float maxhp;
    public Image hpbar;
    // Start is called before the first frame update

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<HealthManager>().Hit(damage);
        }
    }

    public void GetDamage(float damage)
    {
        hp -= damage;

    }

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        rb = GetComponent<Rigidbody2D>();
        hp = maxhp;

        
    }

    // Update is called once per frame
    void Update()
    {
        if(player.transform.position.x - transform.position.x > 0)
        {
            Direction = 1;
            GetComponent<SpriteRenderer>().flipX = true;
        }

        else if (player.transform.position.x - transform.position.x < 0)
        {
            Direction = -1;
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else
        {
            Direction = -1;
        }

        rb.AddForce(Vector2.right * Direction * speed, ForceMode2D.Impulse);
        if (rb.velocity.x > speed && Direction == -1)
            rb.velocity = new Vector2(speed, rb.velocity.y);

        if(hp <= 0)
        {
            Destroy(gameObject); 
        }

        hpbar.fillAmount = hp / maxhp;
        


    }

}
