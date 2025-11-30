using UnityEngine;

public class ExitGame : MonoBehaviour
{
    public AudioSource Audio;
    public void QuitGame()
    {
        Application.Quit();
        Audio.Play();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
