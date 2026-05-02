using UnityEngine;

public class PaddleMovement : MonoBehaviour
{
    public KeyCode upKey;
    public KeyCode downKey;

    public float speed = 8f;
    public float limitY = 3.5f;

    void Update()
    {
        float move = 0f;

        if (Input.GetKey(upKey))
        {
            move = 1f;
        }

        if (Input.GetKey(downKey))
        {
            move = -1f;
        }

        transform.position += Vector3.up * move * speed * Time.deltaTime;

        Vector3 position = transform.position;

        position.y = Mathf.Clamp(position.y, -limitY, limitY);

        transform.position = position;
    }
}