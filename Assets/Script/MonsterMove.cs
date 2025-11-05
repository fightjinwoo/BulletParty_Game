using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterMove : MonoBehaviour
{
    Rigidbody2D rigid;
    Animator anim;
    SpriteRenderer spriteRenderer;
    public int nextMove;
    private Transform pTransform;
    private bool isDetect; 
    private bool targetDir;
    [SerializeField] private float DetectRange;

    public float enemyHealth;

    // Start is called before the first frame update
    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Invoke("Think", 2);
    }


    private void Start()
    {
        pTransform = PlayerMovement.instance.transform;
        isDetect = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {   
        //Move
        if(!isDetect)
        {
            rigid.velocity = new Vector2(nextMove, rigid.velocity.y);

            //Platform Check
            Vector2 frontVec = new Vector2(rigid.position.x + nextMove * 0.10f, rigid.position.y);
            //Debug.DrawRay(frontVec, Vector3.down, new Color(0, 1, 0));
            RaycastHit2D rayHit = Physics2D.Raycast(frontVec, Vector3.down, 1, LayerMask.GetMask("Platform"));
            if (rayHit.collider == null)
            {
                Turn();
            }
        }
        else
        {
            nextMove = targetDir ? -1 : 1;
            rigid.velocity = new Vector2(nextMove, rigid.velocity.y);
        }


        float fdistance = Vector2.Distance(transform.position, pTransform.position);
        if (!isDetect && fdistance < DetectRange)
            isDetect = true;
        targetDir = transform.position.x > pTransform.position.x;
        //Debug.Log(fdistance);
    }

    //Àç±ÍÇÔ¼ö
    void Think()
    {
        nextMove = Random.Range(-1, 2);

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);

        //Sprite Animation
        anim.SetInteger("WalkSpeed", nextMove);
        
        //Flip sprite
        if(nextMove != 0)
        spriteRenderer.flipX = nextMove == 1;
    }
    void Turn()
    {
        nextMove *= -1;
        spriteRenderer.flipX = nextMove == 1;

        CancelInvoke();
        Invoke("Think", 2);
    }

    public void GetDamge(float damge)
    {
        enemyHealth -= damge;
        if (enemyHealth <= 0)
        {
            if(gameObject.name == "Soldier_AddMana45")
            {
                GameObject.FindWithTag("Player").GetComponent<ManaSystem>().currentMana += 45;
            }
            Destroy(gameObject);
        }
    }

}
