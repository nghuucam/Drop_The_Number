using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLogic : MonoBehaviour
{
    public float LaneNow = 0;
    private int[,] Grid = new int[5, 6];
    private bool isLose = false;
    public void SetLaneNow(int a)
    {
        LaneNow = a;
    }
    public void Start()
    {
        for(int i = 0; i < 5; i++)
        {
            for(int j = 0; j < 6; j++)
            {
                Grid[i, j] = 0;
            }
        }
    }
    public void SetNumber(int a)
    {
        for(int i = 5; i > -1; i--)
        {
            if (i == 0)
            {
                Grid[i, 0] = a;
                break;
            }
        }
        isLose = true;
    }
    public void Update()
    {
        if (isLose)
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
