using UnityEngine;
using UnityEngine.Audio;

public class sound : MonoBehaviour
{
    public static sound instance;

    [Header("Audio Mixer")]
    public AudioMixer masterMixer;

    [Header("SFX Audio Source")]
    public AudioSource sfxSource;

    [Header("Player SFX")]
    public AudioClip gunShot;
    public AudioClip jump;
    public AudioClip dash;
    public AudioClip weaponChange;

    public float volum;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        volum = 0f;
    }

    // ??? 볼륨 슬라이더용
    public void AudioControl(float sound)
    {
        if (sound <= -40f)
            masterMixer.SetFloat("Sound", -80f);
        else
            masterMixer.SetFloat("Sound", sound);

        volum = sound;
    }

    public void ToggleAudioVolume()
    {
        AudioListener.volume = AudioListener.volume == 0 ? 1 : 0;
    }

    // ?? 총 발사
    public void PlayGunShot()
    {
        if (gunShot != null)
            sfxSource.PlayOneShot(gunShot);
    }

    // ?? 점프
    public void PlayJump()
    {
        if (jump != null)
            sfxSource.PlayOneShot(jump);
    }

    // ?? 대쉬
    public void PlayDash()
    {
        if (dash != null)
            sfxSource.PlayOneShot(dash);
    }

    // ?? 무기 변경
    public void PlayWeaponChange()
    {
        if (weaponChange != null)
            sfxSource.PlayOneShot(weaponChange);
    }
}
