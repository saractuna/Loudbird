using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Variable used to check if the game is over
    public bool isGameOver;

    // Reference to the playfab manager script
    public PlayfabManager playfabManager;

    // Reference to canvases
    [Header("Canvas")]
    public GameObject deathCanvas;
    public GameObject gameCanvas;

    // Reference to death screen objects
    [Header("Death Screen Material")]
    public Text score;
    public Text highScore;

    public GameObject goldToken;
    public GameObject silverToken;
    public GameObject bronzeToken;

    // Start is called before the first frame update
    void Start()
    {
        // Starts the game and accesses playfab API to get data beforehand to reduce latency
        GameOn();
        playfabManager.GetHighScore();
        playfabManager.GetAverageHighScore();
}

    // Update is called once per frame
    void Update()
    {
        // Stops the game and returns to menu if the user has pressed escape
        if (Input.GetKeyDown(KeyCode.Escape) && isGameOver)
        {
            OpenMenu();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameOver();
        }
    }

    // Loads the game canvas and starts the game
    public void GameOn()
    {
        gameCanvas.SetActive(true);
        Time.timeScale = 1;
        isGameOver = false;
    }

    // Loads the death canvas and stops the game
    public void GameOver()
    {
        Time.timeScale = 0;
        isGameOver = true;
        deathCanvas.SetActive(true);

        playfabManager.SendLeaderBoard(Score.score);

        score.text = Score.score.ToString();
        if (Score.score > playfabManager.GetHighScore())
        {
            highScore.text = Score.score.ToString();
        }
        if (Score.score <=  playfabManager.GetHighScore())
        {
            highScore.text = playfabManager.GetHighScore().ToString();
        }

        // Calculates the total avarage score from the database and gives the user a medal based on the result
        if (Score.score >= (playfabManager.GetAverageHighScore())/2 && Score.score <= playfabManager.GetAverageHighScore())
        {
            bronzeToken.SetActive(true);
        }
        if (Score.score >= playfabManager.GetAverageHighScore() && Score.score < playfabManager.GetHighScore())
        {
            silverToken.SetActive(true);
        }
        if (Score.score >= playfabManager.GetHighScore())
        {
            goldToken.SetActive(true);
        }

    }

    // Loads the game scene
    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    // Loads the menu scene
    public void OpenMenu()
    {
        if (isGameOver)
        {
            SceneManager.LoadScene(0);
        }
    }
}