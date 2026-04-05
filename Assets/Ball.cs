using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] float speed = 8f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        LaunchBall();
    }

    void LaunchBall()
    {
        float x = Random.value > 0.5f ? 1 : -1;
        float y = Random.Range(-1f, 1f);

        Vector2 dir = new Vector2(x, y).normalized;
        rb.linearVelocity = dir * speed;
    }

    public void ResetBall()
    {
        transform.position = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        Invoke(nameof(LaunchBall), 1f);
    }
}