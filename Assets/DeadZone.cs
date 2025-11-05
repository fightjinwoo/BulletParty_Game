using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadZone : MonoBehaviour
{
    public Transform returnPos;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            collision.gameObject.transform.position = returnPos.position;
            collision.GetComponent<Animator>().SetTrigger("isFall");
            if(collision.GetComponent<HealthManager>().health > 0)
                collision.GetComponent<HealthManager>().health -= 1;
        }
    }
}
