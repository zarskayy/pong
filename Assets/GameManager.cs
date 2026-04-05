using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int playerScore = 0;
    public int aiScore = 0;

    public TextMeshProUGUI playerText;
    public TextMeshProUGUI aiText;

    public Ball ball;

    public void PlayerScore()
    {
        playerScore++;
        UpdateUI();
        ball.ResetBall();
        CheckWin();
    }

    public void AIScore()
    {
        aiScore++;
        UpdateUI();
        ball.ResetBall();
        CheckWin();
    }

    void UpdateUI()
    {
        playerText.text = playerScore.ToString();
        aiText.text = aiScore.ToString();
    }

    void CheckWin()
    {
        if (playerScore >= 11)
        {
            Debug.Log("PLAYER MENANG!");
            Time.timeScale = 0;
        }
        else if (aiScore >= 11)
        {
            Debug.Log("AI MENANG!");
            Time.timeScale = 0;
        }
    }
}