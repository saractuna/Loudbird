using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Reference to the playfab script
    public PlayfabManager playfabManager;

    // Reference to canvases
    [Header("Canvas")]
    public GameObject menuCanvas;
    public GameObject loginCanvas;
    public GameObject signupCanvas;
    public GameObject highscoreCanvas;
    public GameObject feedbackText;

    // To check which canvas is currently active in the scene
    private bool isMenuOn;
    private bool isLoginOn;
    private bool isSignupOn;
    private bool isHighscoreOn;
    private bool isLeaderBoardOn;

    // Start is called before the first frame update
    void Start()
    {
        isMenuOn = true;
        isSignupOn = false;
        isLoginOn = false;
        isHighscoreOn = false;
        isLeaderBoardOn = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Calls the ExitApplication method to exit the progam or return to menu if the user has pressed escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitApplication();
        }
    }

    // Loads the menu scene
    public void OpenMenu()
    {
        SceneManager.LoadScene(0);
    }

    // Loads the game scene
    public void Play()
    {
        // Loads the game with the condition that the user is logged in, otherwise displays an error message
        if (isMenuOn && playfabManager.IsUserLoggedIn())
        {
            SceneManager.LoadScene(2);

            isMenuOn = false;
            isLoginOn = false;
            isSignupOn = false;
            isHighscoreOn = false;
            isLeaderBoardOn = false;
        }
        if (playfabManager.IsUserLoggedIn() == false)
        {
            feedbackText.SetActive(true);
        }
    }

    // Loads the login canvas
    public void OpenLogin()
    {
        if (isLoginOn)
        {
            playfabManager.LoginButton();
        }
        if (isMenuOn)
        {
            menuCanvas.SetActive(false);
            signupCanvas.SetActive(false);
            loginCanvas.SetActive(true);
            feedbackText.SetActive(false);

            isMenuOn = false;
            isLoginOn = true;
            isSignupOn = false;
            isHighscoreOn = false;
            isLeaderBoardOn = false;
        }
    }

    // Loads the signup canvas
    public void OpenSignup()
    {
        if (isSignupOn)
        {
            playfabManager.RegisterButton();
        }
        if (isMenuOn)
        {
            menuCanvas.SetActive(false);
            loginCanvas.SetActive(false);
            signupCanvas.SetActive(true);
            feedbackText.SetActive(false);

            isMenuOn = false;
            isLoginOn = false;
            isSignupOn = true;
            isHighscoreOn = false;
            isLeaderBoardOn = false;
        }

    }

    // Loads the highscore canvas
    public void OpenHighscore()
    {
        if (isMenuOn)
        {
            playfabManager.GetLeaderboard();

            menuCanvas.SetActive(false);
            highscoreCanvas.SetActive(true);
            feedbackText.SetActive(false);

            isMenuOn = false;
            isLoginOn = false;
            isSignupOn = false;
            isHighscoreOn = true;
            isLeaderBoardOn = false;
        }
    }

    // Method to get the highscore table values from the database
    public void UpdateLeaderBoard()
    {
        if (!isLeaderBoardOn)
        {
            playfabManager.GetLeaderboard();
            isLeaderBoardOn = true;
        }
    }

    // Method to use the reset button in the login canvas
    public void ResetCommand()
    {
        if (isLoginOn)
        {
            playfabManager.ResetPasswordButton();
        }
    }

    // Method to get the highscore table from the database
    public void UpdateCommand()
    {
        if (isHighscoreOn)
        {
            playfabManager.GetLeaderboard();
        }
    }

    // Method to use the enter button in login or signup canvas
    public void EnterCommand()
    {
        if (isSignupOn)
        {
            playfabManager.RegisterButton();
        }

        if (isLoginOn)
        {
            playfabManager.RegisterButton();
        }
    }

    // Stops Application only if called in the menu canvas
    public void ExitApplication()
    {
        if (isMenuOn)
        {
            Debug.Log("Quitting");
            Application.Quit();
        }
        else
        {
            OpenMenu();
        }
    }
}
