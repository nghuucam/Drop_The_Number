using Unity.Jobs;
using UnityEngine;

public class Block : MonoBehaviour
{
    public GameObject prefab;
    public int num;

    private Rigidbody2D rb;
    private GameObject AudioOb;
    private AudioSource audioSource;
    private GameObject score;
    private Score scoreX;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (AudioOb == null)
        {
            AudioOb = GameObject.FindGameObjectWithTag("merge");
        }
        audioSource = AudioOb.GetComponent<AudioSource>();
        if(score == null)
        {
            score = GameObject.FindGameObjectWithTag("score");
        }
        scoreX = score.GetComponent<Score>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject other = collision.gameObject;
        this.tag = num.ToString();
        if (other != this.gameObject && other.tag == this.tag && other.tag != "Ground")
        {
            if (transform.position.y > other.transform.position.y)
            {
                MergeBlocks(other);
            }
        }
        rb.gravityScale= 1.0f;
    }
    private void MergeBlocks(GameObject other)
    {
        Destroy(other);
        int nextNum = num * 2;
        GameObject newBlock = Instantiate(prefab, transform.position, Quaternion.identity);
        newBlock.tag = nextNum.ToString();
        Block newBlockScript = newBlock.GetComponent<Block>();
        if (newBlockScript != null)
        {
            newBlockScript.num = nextNum;
        }
        Destroy(gameObject);
        audioSource.Play();
        scoreX.ScorePlus();
    }
    private GameObject CheckSides()
    {
        float checkDistance = 0.1f;
        Vector2 originLeft = (Vector2)transform.position + Vector2.left * 0.5f;
        Vector2 originRight = (Vector2)transform.position + Vector2.right * 0.5f;
        RaycastHit2D hitLeft = Physics2D.Raycast(originLeft, Vector2.left, checkDistance);
        if (hitLeft.collider != null && hitLeft.collider.gameObject != this.gameObject && hitLeft.collider.CompareTag(this.tag))
        {
            return hitLeft.collider.gameObject;
        }

        RaycastHit2D hitRight = Physics2D.Raycast(originRight, Vector2.right, checkDistance);
        if (hitRight.collider != null && hitRight.collider.gameObject != this.gameObject && hitRight.collider.CompareTag(this.tag))
        {
            return hitRight.collider.gameObject;
        }

        return null;
    }
    private void Update()
    {
        GameObject a = CheckSides();
        if (a != null)
        {
            Destroy(a);
            int nextNum = num * 2;
            GameObject newBlock = Instantiate(prefab, transform.position, Quaternion.identity);
            newBlock.tag = nextNum.ToString();
            Block newBlockScript = newBlock.GetComponent<Block>();
            if (newBlockScript != null)
            {
                newBlockScript.num = nextNum;
            }
            Destroy(gameObject);
            scoreX.ScorePlus();
            audioSource.Play();
        }
    }
}
