using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Music_control : MonoBehaviour
{
    Slider mSlider;

    private void Awake()
    {
        mSlider = GetComponent<Slider>();
    }
    // Start is called before the first frame update
    void Start()
    {
        mSlider.value = music.instance.volum;
    }

    public void Setvolum()
    {
        float mc = mSlider.value;

        music.instance.AudioControl(mc);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
