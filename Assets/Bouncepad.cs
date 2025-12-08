using UnityEngine;






public class Bouncepad : MonoBehaviour
{


     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            try
            {
            
                Rigidbody2D rb = other.transform.parent.gameObject.GetComponent<Rigidbody2D>();
                if (rb)
                {
                    rb.AddForce(Vector2.up * 15.5f, ForceMode2D.Impulse);
                }

            }
            catch
            {
                Debug.Log("couldn't access player rigid body");
            }
        } 
       Debug.Log("Collided");

         
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BoxCollider box = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
