using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdMovement : MonoBehaviour
{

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

    // Function to move the sprite to the left
    public void Left()
    {
        // Move the sprite to the left
        transform.position += Vector3.left * speed;

        // Flip the sprite on the x axis
        transform.localScale = new Vector3(-3.75f, 3.75f);
    }

    // Function to move the sprite to the right
    public void Right()
    {
        // Move the sprite to the right
        transform.position += Vector3.right * speed;
        // Flip the sprite back on the x axis
        transform.localScale = new Vector3(3.75f, 3.75f);
    }

    // Function to make the sprite jump
    public void Jump()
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

    // This method is called when the sprite collides with another object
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
