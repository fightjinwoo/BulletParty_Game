using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGun : MonoBehaviour
{
        public Transform firePosition;
        public GameObject projectile;
    // Start is called before the first frame update
   
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Keypad4))
        {
            Instantiate(projectile, firePosition.position, firePosition.rotation);
        }
    }
}
