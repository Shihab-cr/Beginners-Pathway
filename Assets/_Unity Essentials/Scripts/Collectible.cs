using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Collectible : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float rotationSpeed = 50f;
     private float floatAmplitude = 0.035f;
    [SerializeField] private float floatFrequency = .4f;
     private float floatOffset = 0.15f;
    [SerializeField] private string collectibleType = "Default";
    [SerializeField] private GameObject onCollectedVFX;
    private AudioSource audioSource;
    private MeshRenderer meshRenderer;
    public event System.Action OnCollectedKey1;
    public event System.Action OnCollectedKey2;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        transform.Rotate(0f, 1f, 0f);
        float newY = Mathf.Abs(Mathf.Sin(Time.time * floatFrequency) * floatAmplitude)+floatOffset;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log($"Collected a {collectibleType}!");
            if(this.collectibleType == "Health")
            {
                // Implement health increase logic here
                Debug.Log("Player health increased!");
            }
            else if(this.collectibleType == "Buff")
            {
                // Implement ammo increase logic here
                Debug.Log("Player buff applied!");
            }
            else if(this.collectibleType == "Key1")
            {
                OnCollectedKey1?.Invoke();
                Debug.Log("Key 1 collected!");
                // Implement key collection logic here
            }
            else if(this.collectibleType == "Key2")
            {
                OnCollectedKey2?.Invoke();
                Debug.Log("Key 2 collected!");
                // Implement key collection logic here
            }
            else if (this.collectibleType == "Default")
            {
                PlayerController player = other.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.playerScore += 5; 
                }
                // Implement default collectible logic here
            }
            else if (this.collectibleType == "Special")
            {
                // Implement special collectible logic here
            }
            else if(this.collectibleType == "Fish")
            {
                PlayerController player = other.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.playerScore -= 10;
                }

            }


            if (onCollectedVFX != null)
            {
                Instantiate(onCollectedVFX, transform.position, Quaternion.identity);
            }
            StartCoroutine(playSFXAndDestroy());
        }
    }
    private IEnumerator playSFXAndDestroy()
    {
        audioSource.Play();
        meshRenderer.enabled = false;
        this.GetComponent<Collider>().enabled = false;
        yield return new WaitForSeconds(audioSource.clip.length);
        Destroy(gameObject);
    }
}
