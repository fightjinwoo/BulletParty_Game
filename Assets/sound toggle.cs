using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soundtoggle : MonoBehaviour
{
   public void ToggleAudioVolume()
    {
        AudioListener.volume = AudioListener.volume == 0 ? 1 : 0;
    }
}
