using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    // Keeps track of the index of the text object currently being displayed
    private int currentTextIndex;

    // Array of text objects to be displayed
    private GameObject[] texts;

    [Header("Texts")]
    public GameObject rule1;
    public GameObject rule2;
    public GameObject rule3;
    public GameObject rule4;
    public GameObject rule5;

    // Start is called before the first frame update
    void Start()
    {
        // Initialize the texts array with references to the text objects
        texts = new GameObject[] { rule1, rule2, rule3, rule4, rule5};
        currentTextIndex = 0;


        // Start the coroutine to display the text objects
        StartCoroutine(DisplayText());
    }

    // Update is called once per frame
    void Update()
    {
        // Checks for input from the user to skip the current scene and load the game
        if (Input.GetKeyDown(KeyCode.Space) | Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(1);
        }
    }

    public void SkipTutorial()
    {
        SceneManager.LoadScene(1);
    }

    // Coroutine to display the text objects one by one every 4 seconds
    IEnumerator DisplayText()
    {
        while (true)
        {
            // Loop through each text object
            while (currentTextIndex < texts.Length)
            {

                // Activate the current text object
                texts[currentTextIndex].SetActive(true);
                Debug.Log("activated");

                // Wait for 4 seconds
                yield return new WaitForSecondsRealtime(4);
                Debug.Log("Waiting");

                // Deactivate the current text object
                texts[currentTextIndex].SetActive(false);
                Debug.Log("Deactivated");

                // Move on to the next text object
                currentTextIndex++;
                Debug.Log("Increased");
            }
            currentTextIndex = 0;
        }

    }
}