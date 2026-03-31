using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdBehaviour : MonoBehaviour
{
    // Reference to the Game Manager script
    public GameManager gameManager;

    // Reference to the Bird Movement script
    public BirdMovement birdMovement;

    // Speed of the sprite
    public float speed = 1.0f;

    // Jump force of the sprite
    public float jumpForce = 10.0f;

    // Flag indicating whether the sprite is currently in mid air
    private bool isInMidAir = false;

    // Reference to the Rigidbody2D component
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        // Get the Rigidbody2D component
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.isGameOver)
        {
            // Do nothing
        }
        else
        {
            // Check if the left arrow key or 'a' key is being pressed
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                // If it is, move the sprite to the left
                transform.position += Vector3.left * speed;

                // Flip the sprite on the x axis
                transform.localScale = new Vector3(-3.75f, 3.75f);
            }

            // Check if the right arrow key or 'd' key is being pressed
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                // If it is, move the sprite to the right
                transform.position += Vector3.right * speed;

                // Flip the sprite back on the x axis
                transform.localScale = new Vector3(3.75f, 3.75f);
            }

            // Check if the up arrow key or 'w' key was just pressed
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
            {
                // Check if the sprite is not in mid air
                if (!isInMidAir)
                {
                    // Apply an upward force to the sprite
                    rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                    // Set the flag indicating that the sprite is in mid air
                    isInMidAir = true;
                }
            }
        }
    }

    // This method is called when the sprite collides with another object
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Checks if the sprite collided with token
        if (other.CompareTag("token"))
        {
            // Increments score
            Score.score++;
        }

        // Checks if the sprite collided with bomb
        if (other.gameObject.CompareTag("bomb"))
        {
            if (Score.score == 0)
            {
                Score.score = 0;
            }

            else
            {
                // Decrements score
                Score.score--;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Reset the flag indicating that the sprite is in mid air
        if (collision.gameObject.CompareTag("ground"))
        {
            // Set the flag indicating that the sprite is not in mid air
            isInMidAir = false;
        }
    }

}