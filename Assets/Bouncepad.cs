using UnityEngine;






public class Bouncepad : MonoBehaviour
{


     void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")){
         Rigidbody rb = other.attachedRigidbody;
         rb.AddForce(Vector2.up * 100f, ForceMode.Impulse);
        }
         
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
