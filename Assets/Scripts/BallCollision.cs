using UnityEngine;

public class BallCollision : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (
            collision.gameObject.name == "PaddleLeft"
            ||
            collision.gameObject.name == "PaddleRight"
        )
        {
            SoundManager.instance.PlayHit();
        }
    }
}