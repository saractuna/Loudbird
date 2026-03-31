using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBehaviour : MonoBehaviour
{
    // Speed of the token
    public float speed = 1.0f;
    // Jiggle amount
    public float jiggleAmount = 0.1f;
    // Jiggle speed
    public float jiggleSpeed = 0.5f;
    // Jiggle direction
    private Vector3 jiggleDirection = Vector3.left;
    // Timer
    private float timer = 0f;

    // Update is called once per frame
    void Update()
    {
        // Move the token downwards
        transform.position += Vector3.down * speed;

        // Jiggle the token left and right
        timer += Time.deltaTime;
        if (timer >= jiggleSpeed)
        {
            transform.position += jiggleDirection * jiggleAmount;
            jiggleDirection = -jiggleDirection;
            timer = 0;
        }
    }

    // This method is called when the sprite collides with another object
    void OnTriggerEnter2D(Collider2D other)
    {
        // Delete the token game object
        Destroy(gameObject);
    }
}
