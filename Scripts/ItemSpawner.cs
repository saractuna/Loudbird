using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    // Value for the screen size
    private float leftBound;
    private float rightBound;

    // Prefab for the token and bomb game object
    public GameObject token;
    public GameObject bomb;

    // Maximum time between spawning tokens
    public float maxTokenTime;
    public float maxBombTime;

    // Timer for spawning tokens and bomb
    private float tokenTimer = 0;
    private float bombTimer = 0;

    // Start is called before the first frame update
    void Start()
    {
        float cameraHeight = Camera.main.orthographicSize * 2;
        float cameraWidth = cameraHeight * Screen.width / Screen.height;
        leftBound = -cameraWidth / 2;
        rightBound = cameraWidth / 2;
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the timer is greater than the maximum time
        if (tokenTimer > maxTokenTime)
        {
            // Spawn a new token
            GameObject newToken = Instantiate(token);
            newToken.transform.position = transform.position + new Vector3(Random.Range(leftBound, rightBound), 0, 0);
            Destroy(newToken, 25);

            // Reset the timer
            tokenTimer = 0;
        }
        // Increment the timer
        tokenTimer += Time.deltaTime;

        // Check if the timer is greater than the maximum time
        if (bombTimer > maxBombTime)
        {
            // Spawn a new token
            GameObject newBomb = Instantiate(bomb);
            newBomb.transform.position = transform.position + new Vector3(Random.Range(leftBound, rightBound), 0, 0);
            Destroy(newBomb, 25);

            // Reset the timer
            bombTimer = 0;
        }
        // Increment the timer
        bombTimer += Time.deltaTime;
    }
}