using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public GameObject bullet;
    public GameObject Grenade;
    public Transform pos;
    public float cooltime;
    private float curtime;
    private PlayerMovement playerMovement;
    // Start is called before the first frame update
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (curtime <= 0)
        {
            if (Input.GetKey(KeyCode.Mouse0))
            {
                Bullet mBullet = Instantiate(bullet, pos.position, transform.rotation).GetComponent<Bullet>();
                mBullet.isfront = playerMovement.isfront;
                switch (playerMovement.mWepon)
                {
                    case PlayerMovement.Wepon.Gun:
                        mBullet.speed = 20;
                        mBullet.distance = 1;
                        mBullet.mDamage = 1;
                        mBullet.addManaForce = 5;
                        break;
                    case PlayerMovement.Wepon.ShotGun:
                        
                        mBullet.speed = 100;
                        mBullet.distance = 5;
                        mBullet.mDamage = 0.5f;
                        mBullet.addManaForce = 2;
                        break;
                   
                    
                    
                    default:
                        break;
                }
            }
            curtime = cooltime;
        }
        curtime -= Time.deltaTime;


        if(Input.GetKeyDown(KeyCode.Mouse1))
        {
            if(GetComponent<ManaSystem>().currentMana >= 100)
            {
                GetComponent<ManaSystem>().UseMana(100);
                GameObject Grenade_ = Instantiate(Grenade, pos.position, transform.rotation);
                Grenade_.GetComponent<Grenade>().isfront = playerMovement.isfront;
            }
        }
    }
}
