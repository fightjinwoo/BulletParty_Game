using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using UnityEngine.Audio;
using UnityEngine.UI;

public class music : MonoBehaviour
{
    public static music instance;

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

        if (sound == -40f) masterMixer.SetFloat("Music", -80);
        else masterMixer.SetFloat("Music", sound);

        volum = sound;

    }

    public void ToggleAudioVolume()
    {
        AudioListener.volume = AudioListener.volume == 0 ? 1 : 0;
    }
}
