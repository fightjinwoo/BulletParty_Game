using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public int health = 3;

    public Image[] hearts;

    public Sprite fullHeart;

    public Sprite empetyHeart;

    public bool isCanHit = true;

    public float hitRate = 1;

    // Start is called before the first frame update
    

    // Update is called once per frame
    void Update()
    {
        foreach(Image img in hearts)
        {
            img.sprite = empetyHeart;
        }
        for (int i = 0; i < health; i++)
        {
            hearts[i].sprite = fullHeart;
        }


        if (!isCanHit)
        {
            hitRate -= Time.deltaTime;
            if (hitRate <= 0)
            {
                isCanHit = true;
                hitRate = 1;
            }
        }
    }

    public void Hit(int damage)
    {
        if (health <= 0)
            return;
        if (isCanHit)
        {
            isCanHit = false;
            health -= damage;
        }
    }
}
