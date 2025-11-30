using UnityEngine;

public class Spam : MonoBehaviour
{
    public Transform Canvas;
    public float SpamTime;
    public GameObject ObSpam;
    public GameObject ObSpamTarget;

    private float TimeX = 0;
    private ListOfBlock a;
    private float[] ListX = { -1.033f, -0.53f, -0.027f, 0.483f, 0.993f };
    private void Start()
    {
        a = ObSpam.GetComponent<ListOfBlock>();
    }
    private void Update()
    {
        int Index = Random.Range(0, 5);
        this.transform.position = new Vector3(ListX[Index], this.transform.position.y, 0);
        TimeX += Time.deltaTime;
        if (TimeX > SpamTime)
        {
            TimeX = 0;
            SpamX();
        }
        ObSpamTarget=a.SpamObject;
    }
    void SpamX()
    {
        GameObject ab = Instantiate(ObSpamTarget);
        ab.transform.position = this.transform.position;
    }
}
