using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool isLeftGoal;
    public GameManager gm;

    bool hasScored = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball") && !hasScored)
        {
            hasScored = true;

            if (isLeftGoal)
                gm.AIScore();
            else
                gm.PlayerScore();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            hasScored = false;
        }
    }
}