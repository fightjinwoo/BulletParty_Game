using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManaSystem : MonoBehaviour
{
    public Image manaBar;
    public float max_Mana;
    public float currentMana;

    // Start is called before the first frame update
    void Start()
    {
        currentMana = max_Mana;
    }

    // Update is called once per frame
    void Update()
    {
        manaBar.fillAmount = currentMana / max_Mana;
        UseManaForHP();



        if (Input.GetKeyDown(KeyCode.Alpha0))
            currentMana -= 5;
    }

    public void AddMana(float addManaForce)
    {
        currentMana += addManaForce;
        if (currentMana > max_Mana)
            currentMana = max_Mana;
    }

    public void UseManaForHP()
    {
        if(currentMana == max_Mana && Input.GetKeyDown(KeyCode.Keypad8) && GetComponent<HealthManager>().health < 3)
        {
            currentMana -= max_Mana;
            GetComponent<HealthManager>().health++;
        }
    }

    public void UseMana(float useMana)
    {
        currentMana -= useMana;
        if (currentMana < 0)
            currentMana = 0;
    }
}
