using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Sound_control : MonoBehaviour
{
    Slider mSlider;

    private void Awake()
    {
        mSlider = GetComponent<Slider>();
    }
    // Start is called before the first frame update
    void Start()
    {
        mSlider.value = sound.instance.volum;
    }

    public void Setvolum()
    {
        float sd = mSlider.value;

        sound.instance.AudioControl(sd);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
