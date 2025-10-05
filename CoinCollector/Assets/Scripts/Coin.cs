using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);  // Remove coin
            // Add score logic here
            scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
            scoreManager.AddScore(1); 
        }
        }   
        // Start is called before the first frame update
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
