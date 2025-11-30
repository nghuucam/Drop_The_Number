using UnityEngine;

public class ScreenResolutionChecker : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Screen Resolution: " + Screen.currentResolution.width + "x" + Screen.currentResolution.height);
    }
}
