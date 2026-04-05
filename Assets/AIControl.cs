using UnityEngine;

public class AIControl : MonoBehaviour
{
    [SerializeField] Transform ball;
    [SerializeField] float speed = 3f;
    [SerializeField] float offset = 0.3f; 
    [SerializeField] float reactionDelay = 0.2f;

    float targetY;

    void Start()
    {
        InvokeRepeating(nameof(UpdateTarget), 0f, reactionDelay);
    }

    void UpdateTarget()
    {
        targetY = ball.position.y;
    }

    void Update()
    {
        float diff = ball.position.y - transform.position.y;

        if (Mathf.Abs(diff) > offset)
        {
            float direction = Mathf.Sign(diff);
            transform.Translate(Vector2.up * direction * speed * Time.deltaTime);
        }
    }
}