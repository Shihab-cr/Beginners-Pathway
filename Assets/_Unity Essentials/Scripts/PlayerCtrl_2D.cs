using UnityEngine;

public class PlayerCtrl_2D : MonoBehaviour
{
    public float moveSpeed = 10f; // Speed of the player movement
    public float rotateSpeed = 200f; // Speed of the player rotation
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private Vector2 movement; // Store the movement input
    private float userInputX;
    private float userInputY;
    private float angle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if(rb == null)
        {
            Debug.LogError("Rigidbody2D component not found on " + gameObject.name);
        }
        rb.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        // Get input from the user
        movement = new Vector2(0f,0f);
        userInputX = Input.GetAxisRaw("Horizontal");
        userInputY = Input.GetAxisRaw("Vertical");
        movement = new Vector2(userInputX, userInputY).normalized;

        rb.linearVelocity = movement*moveSpeed;

        if(movement != Vector2.zero)
        {
            angle = Mathf.Atan2(userInputY, userInputX) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
           
        }

    }
}
