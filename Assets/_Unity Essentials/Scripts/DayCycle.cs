using UnityEngine;

public class DayCycle : MonoBehaviour
{
    public float dayLength = 60f; // Length of a day in seconds
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.right, (360f / dayLength) * Time.deltaTime);
    }
}
