using UnityEngine;

public class AccelPad : MonoBehaviour
{


    void OnTriggerEnter2D(Collider2D other)
    {
       if (other.gameObject.CompareTag("Player")){
         Rigidbody2D rb = other.transform.parent.gameObject.GetComponent<Rigidbody2D>();
         if (rb){
            rb.linearVelocity *= 2;
         }
         
       }
         
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
