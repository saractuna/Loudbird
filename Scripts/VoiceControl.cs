using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class VoiceControl : MonoBehaviour
{
    // Reference to the Bird Movement script
    public BirdMovement birdMovement;
    public GameManager gameManager;

    // KeywordRecognizer object
    private KeywordRecognizer recognizer;

    // Dictionary to store the keywords and corresponding actions
    private readonly Dictionary<string, System.Action> keywords = new Dictionary<string, System.Action>();

    // Use this for initialization
    void Start()
    {
        // Add keywords and corresponding actions to the dictionary
        keywords.Add("left", birdMovement.Left);
        keywords.Add("right", birdMovement.Right);
        keywords.Add("up", birdMovement.Jump);
        keywords.Add("jump", birdMovement.Jump);

        keywords.Add("start", gameManager.Play);
        keywords.Add("play", gameManager.Play);
        keywords.Add("stop", gameManager.GameOver);

        keywords.Add("menu", gameManager.OpenMenu);
        keywords.Add("return", gameManager.OpenMenu);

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