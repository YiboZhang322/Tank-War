using UnityEngine;

public class Fly : MonoBehaviour
{
    public GameObject explosionEffect; 
    public float destroyDelay = 0.5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("shell"))
        {
            StartCrashSequence();
            Destroy(collision.gameObject);
        }
    }

    private void StartCrashSequence()
    {
        GetComponent<BoundedRandomFly>().enabled = false;
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None; 
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        StopAllCoroutines();

        transform.rotation = Quaternion.Euler(
            Random.Range(60f, 120f),  
            transform.eulerAngles.y + Random.Range(-30f, 30f), 
            Random.Range(-45f, 45f)   
        );
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 crashForce = (transform.forward * 30f) + (Vector3.down * 50f);
        rb.AddForce(crashForce, ForceMode.VelocityChange);

        Vector3 crashTorque = new Vector3(
            Random.Range(20f, 50f),  
            Random.Range(-30f, 30f),  
            Random.Range(-20f, 20f)  
        );
        rb.AddTorque(crashTorque, ForceMode.VelocityChange);
        GameManager.Instance.isFire = true;
        GetComponent<AudioSource>().Play();
        Destroy(gameObject, destroyDelay);
        
    }
}
