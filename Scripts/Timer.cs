using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.SocialPlatforms.Impl;

public class Timer : MonoBehaviour
{
    // Reference to the Game Manager script
    public GameManager gameManager;

    // Time set
    public float timer;

    // Update is called once per frame
    void Update()
    {
        if (timer > 1)
        {
            // Decrease the time by 1
            timer -= Time.deltaTime;
            GetComponent<UnityEngine.UI.Text>().text = Mathf.Floor(timer).ToString();
        }

        else
        {
            gameManager.GameOver();
        }
    }
}
