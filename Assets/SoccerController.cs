using UnityEngine;

public class SoccerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public bool isPlayerOne; 

    // REQUIRED FOR PASSING:
    public Transform otherPlayer;   // The target teammate
    public Rigidbody2D ballRb;      // The ball's physics body
    public float passStrength = 15f; 
    public float possessionRange = 2f; 

    public static bool p1Turn = true; // Shared turn tracker

    void Update()
    {
        // 1. Movement logic
        float moveX = 0f; float moveY = 0f;
        if (isPlayerOne) {
            moveX = Input.GetAxisRaw("Horizontal"); 
            moveY = Input.GetAxisRaw("Vertical");
        } else {
            if (Input.GetKey(KeyCode.UpArrow)) moveY = 1;
            if (Input.GetKey(KeyCode.DownArrow)) moveY = -1;
            if (Input.GetKey(KeyCode.LeftArrow)) moveX = -1;
            if (Input.GetKey(KeyCode.RightArrow)) moveX = 1;
        }
        transform.Translate(new Vector2(moveX, moveY).normalized * moveSpeed * Time.deltaTime);

        // 2. Passing logic (Requirement: Target - Origin)
        float dist = Vector2.Distance(transform.position, ballRb.position);
        bool myTurn = (isPlayerOne && p1Turn) || (!isPlayerOne && !p1Turn);

        if (myTurn && dist < possessionRange && Input.GetKeyDown(KeyCode.Space))
        {
            // Vector Math: (Teammate Position - Ball Position)
            Vector2 direction = (otherPlayer.position - ballRb.transform.position).normalized;
            
            ballRb.linearVelocity = Vector2.zero; // Stop the ball before kicking
            ballRb.AddForce(direction * passStrength, ForceMode2D.Impulse);
            
            p1Turn = !p1Turn; // Switch turn
        }
    }
}