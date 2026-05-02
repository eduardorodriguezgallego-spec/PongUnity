using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public bool isLeftGoal;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            Debug.Log("Gol detectado");

            GameManager.instance.GoalScored(isLeftGoal);

            SoundManager.instance.PlayGoal();

            collision.transform.position = Vector3.zero;

            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;

            BallMovement ball = collision.GetComponent<BallMovement>();
            ball.StopBall();
        }
    }
}