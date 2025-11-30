using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingMenu : MonoBehaviour
{
    public AudioMixer Audio;
    public Slider slider;
    float volume = 0;
    public string x;
    public void SetVolume()
    {
        float dB = Mathf.Log10(volume) * 20;
        Audio.SetFloat(x, dB);
    }
    public void SetValue()
    {
        volume = slider.value;
    }
}
