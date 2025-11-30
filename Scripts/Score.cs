using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public int ScoreX = 0;
    public TextMeshProUGUI text1;
    public void ScorePlus()
    {
        ScoreX++;
    }
    public void Update()
    {
        text1.text = ScoreX.ToString();
    }
}
