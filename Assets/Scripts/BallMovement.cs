using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float speed = 8f;

    private Rigidbody2D rb;
    private bool launched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (!launched && Input.GetKeyDown(KeyCode.Space))
        {
            LaunchBall();
            launched = true;
        }
    }

    public void LaunchBall()
    {
        float x = Random.Range(0, 2) == 0 ? -1 : 1;
        float y = Random.Range(-1f, 1f);

        Vector2 direction = new Vector2(x, y).normalized;

        rb.linearVelocity = direction * speed;
        launched = true;
    }

    public void StopBall()
    {
        launched = false;
        transform.position = Vector3.zero;
        rb.linearVelocity = Vector2.zero;
    }
}