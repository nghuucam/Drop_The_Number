using UnityEngine;

public class Pause : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1.0f;
    }
    public void SetTime(int a)
    {
        Time.timeScale = a;
    }
}
