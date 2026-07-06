using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float rotationSpeed = 120.0f;
     private float jumpForce = 2f;
    private Rigidbody playerRigidbody;
    private Vector2 moveInput;
    public bool hasKey1 = false;
    public bool hasKey2 = false;
    [SerializeField] private Collectible Key1;
    [SerializeField] private Collectible Key2;
    public int playerID;
    public int playerScore = 0;

    [SerializeField] private AudioSource src;
    private bool isJumping = false;
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        if(playerRigidbody == null)
        {
            Debug.LogError("Rigidbody component not found on the player object.");
        }
    }

    void Update()
    {
        if (!isJumping)
        {
            if (Input.GetButtonDown("Jump1") && playerID == 1)
            {
                isJumping = true;
                playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                src.Play();
                StartCoroutine(JumpCooldown());
            }
            else if (Input.GetButtonDown("Jump2") && playerID == 2)
            {
                isJumping = true;
                playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                src.Play();
                StartCoroutine(JumpCooldown());
            }
        }
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        moveInput = Vector2.zero;
        if(playerID == 2)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                moveInput = new Vector2(0, 1);
            }
            else if(Input.GetKey(KeyCode.DownArrow))
            {
                moveInput = new Vector2(0, -1);
            }
            else if(Input.GetKey(KeyCode.LeftArrow))
            {
                moveInput = new Vector2(-1, 0);
            }
            else if(Input.GetKey(KeyCode.RightArrow))
            {
                moveInput = new Vector2(1, 0);
            }

            if(Key1 == null)
            {
                hasKey1 = true;
            }
            if(Key2 == null)
            {
                hasKey2 = true;
            }
        }
        else
        {
            if (Input.GetKey(KeyCode.W))
            {
                moveInput = new Vector2(0, 1);
            }
            else if (Input.GetKey(KeyCode.S))
            {
                moveInput = new Vector2(0, -1);
            }
            else if (Input.GetKey(KeyCode.A))
            {
                moveInput = new Vector2(-1, 0);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                moveInput = new Vector2(1, 0);
            }
        }
        

        Vector3 backwardMovement = transform.forward * speed * Time.fixedDeltaTime* moveInput.y;
        playerRigidbody.MovePosition(playerRigidbody.position + backwardMovement);

        Quaternion rightRotation = Quaternion.Euler(0, rotationSpeed * Time.fixedDeltaTime*moveInput.x, 0);
        playerRigidbody.MoveRotation(playerRigidbody.rotation * rightRotation);
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (isJumping)
        {
            isJumping = false;
            src.Play();
        }
    }
    private void setHasKey1()
    {
        hasKey1 = true;
        Debug.Log("Player has collected Key 1");
    }
    private void setHasKey2()
    {
        hasKey2 = true;
        Debug.Log("Player has collected Key 2");
    }
    private void OnDisable()
    {
        Key1.OnCollectedKey1 -= setHasKey1;
        Key2.OnCollectedKey2 -= setHasKey2; 
    }
    private void OnEnable()
    {
        Key1.OnCollectedKey1 += setHasKey1;
        Key2.OnCollectedKey2 += setHasKey2;
    }
    private IEnumerator JumpCooldown()
    {
        yield return new WaitForSeconds(1f);
        isJumping = false;
    }
}
