using UnityEngine;
using TMPro;
using System.Collections;

public class smth : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI scoreText; 
    public AudioSource collectSound; 
    private int score = 0; 

    void Update()
    {
       
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, v, 0) * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
      
        if (other.CompareTag("Collectible"))
        {
            score++; 
            if(scoreText != null) scoreText.text = "Score: " + score;

            if (collectSound != null) collectSound.Play();

            
            StartCoroutine(RespawnCoin(other.gameObject));
        }
    }

    IEnumerator RespawnCoin(GameObject coin)
    {
   
        coin.GetComponent<Renderer>().enabled = false; 
        coin.GetComponent<Collider2D>().enabled = false; 
        
        yield return new WaitForSeconds(5f); 
        
        
        coin.GetComponent<Renderer>().enabled = true; 
        coin.GetComponent<Collider2D>().enabled = true; 
    }
}