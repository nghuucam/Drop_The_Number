using UnityEngine;

public class GridSpawner : MonoBehaviour
{
    GameObject[,] visualGrid = new GameObject[5, 6];
    public GameObject a;
    private void Start()
    {
        for(int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 6; j++)
                visualGrid[i, j] = Instantiate(a);
        }
    }
}
