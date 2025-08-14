using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameLogicScript : MonoBehaviour
{
    private int totalScore = 0;
    public Text scoreText;
    public Text livesText;
    public Text gameOverText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddScore(int score)
    {
        totalScore += score;
        scoreText.text = "SCORE   " + totalScore.ToString();
    }

    public void UpdateLivesUI(int lives)
    {
        livesText.text = "LIVES   " + lives.ToString();
    }

    public void StartGameScreen()
    {
        SceneManager.LoadScene("Start");
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void GameOver()
    {
        gameOverText.enabled = true;
        Invoke(nameof(StartGameScreen), 3f);
    }
}
