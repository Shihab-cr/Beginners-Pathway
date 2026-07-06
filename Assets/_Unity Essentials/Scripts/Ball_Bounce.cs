using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Ball_Bounce : MonoBehaviour
{
    private AudioSource src;
    private void Start()
    {
        src = GetComponent<AudioSource>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision collision)
    {
        
        if(src != null && !src.isPlaying)
        {
            float volume = Mathf.Clamp01(collision.relativeVelocity.magnitude / 10f);
            src.volume = volume;
            StartCoroutine(playSound());
        }
        
    }
    private IEnumerator playSound()
    {
        GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(0.01f);
    }
}
