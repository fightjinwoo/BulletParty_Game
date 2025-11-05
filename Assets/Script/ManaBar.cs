using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManaBar : MonoBehaviour
{
    private Image barImage;
    // Start is called before the first frame update
    private void Awake()
    {
        barImage = transform.Find("bar").GetComponent<Image>();

        barImage.fillAmount = .3f;
    }

    public class Mana
    {
        public const int MANA_MAX = 100;

        private float manaAmount;
        private float manaRegenAmount;

        public Mana()
        {
            manaAmount = 0;
            manaRegenAmount = 30f;
        }
        public void Update()
        {
            manaAmount += manaRegenAmount * Time.deltaTime;
        }
    }
    // Update is called once per frame
   
}
