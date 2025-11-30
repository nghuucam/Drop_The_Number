using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    public AudioSource Audio;
    public void Next()
    {
        SceneManager.LoadScene(1);
        Audio.Play();
    }
}
