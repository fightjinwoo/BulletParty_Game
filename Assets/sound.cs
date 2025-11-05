using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using UnityEngine.Audio;
using UnityEngine.UI;

public class sound : MonoBehaviour
{
    public static sound instance;

    public float volum;

    public AudioMixer masterMixer;

    public void Awake()
    {
        if (instance == null)
            instance = this;

        volum = 0f;
    }

    public void AudioControl(float sound)
    {

        if (sound == -40f) masterMixer.SetFloat("Sound", -80);
        else masterMixer.SetFloat("Sound", sound);


        volum = sound;
    }

    public void ToggleAudioVolume()
    {
        AudioListener.volume = AudioListener.volume == 0 ? 1 : 0;
    }
}
