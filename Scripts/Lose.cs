using UnityEngine;

public class Lose : MonoBehaviour
{
    public GameObject lose;

    void Update()
    {
        float yLimit = 0.3164777f;

        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        string[] tags = { "2", "4", "8", "16", "32", "64", "128", "256", "512" };

        foreach (GameObject obj in allObjects)
        {
            if (System.Array.Exists(tags, tag => obj.CompareTag(tag)))
            {
                if (obj.transform.position.y > yLimit)
                {
                    Time.timeScale = 0f;
                    lose.SetActive(true);
                    break;
                }
            }
        }
    }
}
