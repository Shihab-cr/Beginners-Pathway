using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    private Animator doorAnimator;
    
    [SerializeField] private int doorID;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorAnimator = GetComponent<Animator>();
    }
    private void OnTriggerEnter(Collider other)
    {
        PlayerController otherPlayer = other.GetComponent<PlayerController>();
        if (other.CompareTag("Player"))
        {
            if (doorID == 1 && otherPlayer.hasKey1)
            {
                if (doorAnimator != null)
                {
                    doorAnimator.SetTrigger("Door_Open");
                }
            }
            else if (doorID == 2 && otherPlayer.hasKey2)
            {
                if (doorAnimator != null)
                {
                    doorAnimator.SetTrigger("Door_Open");
                }
            }
            else
            {
                Debug.Log("You need the correct key to open this door.");
            }
        }
        
    }
}
