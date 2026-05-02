using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Text leftScoreText;
    public Text rightScoreText;
    public Text winnerText;

    private int leftScore = 0;
    private int rightScore = 0;

    private const int WIN_SCORE = 3;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1;
        UpdateScore();
        winnerText.text = "Pulsa ESPACIO para empezar";
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && winnerText.text == "Pulsa ESPACIO para empezar")
        {
            winnerText.text = "";
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void GoalScored(bool leftGoal)
    {
        if (leftGoal)
        {
            rightScore++;
        }
        else
        {
            leftScore++;
        }

        UpdateScore();
        CheckWinner();
    }

    private void UpdateScore()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }

    private void CheckWinner()
    {
        if (leftScore >= WIN_SCORE)
        {
            winnerText.text = "Gana el jugador de la izquierda\nPulsa R para reiniciar";
            Time.timeScale = 0;
        }

        if (rightScore >= WIN_SCORE)
        {
            winnerText.text = "Gana el jugador de la derecha\nPulsa R para reiniciar";
            Time.timeScale = 0;
        }
    }
}