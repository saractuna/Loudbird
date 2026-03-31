using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine.UI;
using UnityEngine.AI;
using Unity.VisualScripting;

public class PlayfabManager : MonoBehaviour
{
    // Reference to the objects and variable regarding the signup process
    [Header ("Signup")]
    public InputField emailSignupInput;
    public InputField usernameSignupInput;
    public InputField passwordSignupInput;
    public Text messageSignupText;

    // Reference to the objects and variable regarding the login process
    [Header("Login")]
    public InputField emailLoginInput;
    public InputField passwordLoginInput;
    public Text messageLoginText;

    // Reference to the objects and variable regarding the highscore process
    [Header("Highscore Table")]
    public GameObject rowPrefab;
    public Transform rowParent;
    public Text warningText;
    public int highScore = 0;
    public int avarage;

    // Method to register users to the playfab database.
    public void RegisterButton()
    {
        // Input sanitazation
        if (string.IsNullOrEmpty(emailSignupInput.text) | string.IsNullOrEmpty(usernameSignupInput.text) | string.IsNullOrEmpty(passwordSignupInput.text))
        {
            messageSignupText.text = "Cannot leave any fields blank";
            return;
        }
        if (usernameSignupInput.text.Length < 3)
        {
            messageSignupText.text = "Username must be greater than 3 characters";
            return;
        }
        if (passwordSignupInput.text.Length < 6 | passwordSignupInput.text.Length > 30)
        {
            messageSignupText.text = "Password Must Be Between 6 and 30 Characters";
            return;
        }

        else
        {
            // Gets input from the input fields to request an API call to write new users into the databse
            var request = new RegisterPlayFabUserRequest
            {
                Email = emailSignupInput.text,
                Username = usernameSignupInput.text,
                DisplayName = usernameSignupInput.text,
                Password = passwordSignupInput.text,
                RequireBothUsernameAndEmail = true
            };
            // Methods called depending on the API call success
            PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterSuccess, OnRegisterError);

        }
    }

    // Method to check database and login users
    public void LoginButton()
    {
        // Input sanitazation
        if (string.IsNullOrEmpty(emailLoginInput.text) | string.IsNullOrEmpty(passwordLoginInput.text))
        {
            messageLoginText.text = "Cannot leave any fields blank";
            return;
        }
        if (passwordLoginInput.text.Length < 6 | passwordLoginInput.text.Length > 30)
        {
            messageLoginText.text = "Password Must Be Between 6 and 30 Characters";
            return;
        }

        // Gets inputs from the input fields to request an API call to read the user database to check whether the user exists and logs in
        else
        {
            var request = new LoginWithEmailAddressRequest
            {
                Email = emailLoginInput.text,
                Password = passwordLoginInput.text
            };
            // Methods called depending on the API call success
            PlayFabClientAPI.LoginWithEmailAddress(request, OnLoginSuccess, OnLoginError);
        }
    }

    // Method to send a password reset email to the user
    public void ResetPasswordButton()
    {
        // Input sanitazation
        if (string.IsNullOrEmpty(emailLoginInput.text))
        {
            messageLoginText.text = "Please enter an email";
            return;
        }

        // Gets inputs from the input fields to request an API call to send a password reset email to the users email in the database
        else
        {
            var request = new SendAccountRecoveryEmailRequest
            {
                Email = emailLoginInput.text,
                TitleId = "BBCFB"
            };
            // Methods called depending on the API call success
            PlayFabClientAPI.SendAccountRecoveryEmail(request, OnPasswordReset, OnPasswordResetError);
        }
    }

    // Method to check if the user is currently logged in
    public bool IsUserLoggedIn()
    {
        return PlayFabClientAPI.IsClientLoggedIn();
    }

    // Method to send data to the highscore database containing current logged in users' username and their score at the end of the game
    public void SendLeaderBoard(int score)
    {
        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate>
            {
                new StatisticUpdate
                {
                    StatisticName = "PlatformScore",
                    Value = score
                }
            }
        };
        // Methods called depending on the API call success
        PlayFabClientAPI.UpdatePlayerStatistics(request, OnLeaderBoardUpdate, OnError);
    }

    // Method to retrieve data from the highscore table
    public void GetLeaderboard()
    {
        // Input sanitization
        if (IsUserLoggedIn() == false)
        {
            warningText.text = "Please login to see the leaderboard";
        }

        // Gets first 4 fields in the highscore database along with data they contain such as score and place in the table
        else
        {
            var request = new GetLeaderboardRequest
            {
                StatisticName = "PlatformScore",
                StartPosition = 0,
                MaxResultsCount = 4
            };
            // Methods called depending on the API call success
            PlayFabClientAPI.GetLeaderboard(request, OnLeaderBoardGet, OnError);
        }
    }

    // Method to get th highest score in the database
    public int GetHighScore()
    {
        // Gets first field in the highscore database
        var request = new GetLeaderboardRequest
        {
            StatisticName = "PlatformScore",
            StartPosition = 0,
            MaxResultsCount = 1
        };
        // Methods called depending on the API call success
        PlayFabClientAPI.GetLeaderboard(request, OnHighScoreGet, OnError);
        // Returns the highest score as a value
        return highScore;
    }

    public int GetAverageHighScore()
    {
        // Gets all the data in the the highscore database
        var request = new GetLeaderboardRequest
        {
            StatisticName = "PlatformScore",
            StartPosition = 0,
            MaxResultsCount = 100
        };
        // Methods called depending on the API call success
        PlayFabClientAPI.GetLeaderboard(request, OnGetAllScores, OnError);
        // Returns the avarage score as a value
        return avarage;
    }

    void OnError(PlayFabError error)
    {
        // Method created for error handling that displays an error message if called
        Debug.Log(error.GenerateErrorReport());
    }
    void OnRegisterError(PlayFabError error)
    {
        // Method created for error handling that displays an error message if called
        messageSignupText.text = error.ErrorMessage;
        Debug.Log(error.GenerateErrorReport());
    }
    void OnLoginError(PlayFabError error)
    {
        // Method created for error handling that displays an error message if called
        messageLoginText.text = error.ErrorMessage;
        Debug.Log(error.GenerateErrorReport());
    }
    void OnPasswordResetError(PlayFabError error)
    {
        // Method created for error handling that displays an error message if called
        messageLoginText.text = error.ErrorMessage;
        Debug.Log(error.GenerateErrorReport());
    }
    void OnRegisterSuccess(RegisterPlayFabUserResult result)
    {
        // Method created for error handling that displays a message if called
        messageSignupText.text = "Registered and Logged In!";
        Debug.Log("Successful Register, and Logged in");
    }
    void OnLoginSuccess(LoginResult result)
    {
        // Method created for error handling that displays a message if called
        messageLoginText.text = "Logged In!";
        Debug.Log("Successful Login");
    }
    void OnPasswordReset(SendAccountRecoveryEmailResult result)
    {
        // Method created for error handling that displays a message if called
        messageLoginText.text = "Password reset email sent";
        Debug.Log("Password Email Sent Successfully");
    }
    void OnLeaderBoardUpdate(UpdatePlayerStatisticsResult result)
    {
        // Method created for error handling that displays a message if called
        Debug.Log("Successful Leaderboard Sent");
    }
    void OnLeaderBoardGet(GetLeaderboardResult result)
    {

        foreach (var item in result.Leaderboard)
        {
            GameObject newGO = Instantiate(rowPrefab, rowParent);
            Text[] texts = newGO.GetComponentsInChildren<Text>();
            texts[0].text = ((item.Position) + 1).ToString();
            texts[1].text = item.DisplayName;
            texts[2].text = item.StatValue.ToString();

            Debug.Log(string.Format("PLACE: {0} | ID: {1} | VALUE: {2}", ((item.Position)+1), item.PlayFabId, item.StatValue));
        }
    }
    void OnHighScoreGet(GetLeaderboardResult result)
    {
        // Assigns the best highscore to the highScore variable
        if (result.Leaderboard.Count > 0)
        {
            highScore = (int)result.Leaderboard[0].StatValue;
        }
    }
    private void OnGetAllScores(GetLeaderboardResult result)
    {
        // Gets all the scores and assignes the avarage highscore to the variable avarage
        int totalScore = 0;
        int numberOfScores = result.Leaderboard.Count;
        foreach (var entry in result.Leaderboard)
        {
            totalScore += entry.StatValue;
        }
        avarage = totalScore / numberOfScores;
    }
}
