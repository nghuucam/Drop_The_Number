using UnityEngine;

public class ChangeBlock : MonoBehaviour
{
    private GameObject Spam;
    private float Xposition;
    private void Update()
    {
        Spam = GameObject.FindGameObjectWithTag("Falling");
    }
    public void SetXposition(float a)
    {
        Xposition = a;
    }
    public void ChangePosition()
    {
        Spam.transform.position = new Vector3(Xposition, Spam.transform.position.y, 0);
        Spam.GetComponent<Rigidbody2D>().gravityScale = 5f;
    }
}