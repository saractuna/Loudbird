using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class MenuControl : MonoBehaviour
{
    // Reference to the Bird Movement script
    public MenuManager menuManager;

    // KeywordRecognizer object
    private KeywordRecognizer recognizer;

    // Dictionary to store the keywords and corresponding actions
    private readonly Dictionary<string, System.Action> keywords = new Dictionary<string, System.Action>();

    // Use this for initialization
    void Start()
    {
        // Add keywords and corresponding actions to the dictionary
        keywords.Add("start", menuManager.Play);
        keywords.Add("play", menuManager.Play);

        keywords.Add("login", menuManager.OpenLogin);
        keywords.Add("signup", menuManager.OpenSignup);
        keywords.Add("reset", menuManager.ResetCommand);
        keywords.Add("enter", menuManager.EnterCommand);

        keywords.Add("score", menuManager.OpenHighscore);
        keywords.Add("scores", menuManager.OpenHighscore);
        keywords.Add("highscore", menuManager.OpenHighscore);
        keywords.Add("highscores", menuManager.OpenHighscore);
        keywords.Add("leaderboard", menuManager.OpenHighscore);

        keywords.Add("back", menuManager.OpenMenu);
        keywords.Add("return", menuManager.OpenMenu);
        keywords.Add("menu", menuManager.OpenMenu);

        keywords.Add("exit", menuManager.ExitApplication);
        keywords.Add("leave", menuManager.ExitApplication);
        keywords.Add("quit", menuManager.ExitApplication);

        // Create a new KeywordRecognizer with the keywords and a recognition threshold of ConfidenceLevel.Low
        recognizer = new KeywordRecognizer(keywords.Keys.ToArray(), ConfidenceLevel.Low);

        // Register a callback for the KeywordRecognizer
        recognizer.OnPhraseRecognized += RecognizedSpeech;

        // Start the KeywordRecognizer
        recognizer.Start();
    }

    private void RecognizedSpeech(PhraseRecognizedEventArgs speech)
    {
        System.Action keywordAction;

        // Check if the recognized speech is in the dictionary
        if (keywords.TryGetValue(speech.text, out keywordAction))
        {
            // If the speech is in the dictionary, invoke the corresponding action
            keywordAction.Invoke();
        }
    }
}