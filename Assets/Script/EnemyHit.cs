using UnityEngine;

public class EnemyHit : MonoBehaviour
{
    public GameObject explosionEffect; 
    public float destroyDelay = 0.2f;
    public float HP=20;

    public int score = 100;
    private GameObject player;
    private bool isDead,isFireing;
    private float FireTime,FireTimer;
    public ParticleSystem FirePS;
    private void Start()
    {
        player = GameObject.FindWithTag("Player");
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("shell"))
        {
            if (GameManager.Instance.isFire)
                isFireing = true;
            HP -= 10;
            Debug.Log(gameObject.name + "     " + HP);
            if (HP<=0 && !isDead)
            {
                if (explosionEffect != null)
                {
                    Instantiate(explosionEffect, transform.position, Quaternion.identity);
                }
                GameManager.Instance.Score += score;
                Destroy(gameObject, destroyDelay);

              
                isDead = true;
            }
            Destroy(collision.gameObject);
        }
    }
    private void Update()
    {
        if (HP <= 0&& !isDead)
        {
            isDead = true;
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }
            GameManager.Instance.Score += score;
            Destroy(gameObject, destroyDelay);
        }
        if(isFireing)
        {
            FirePS.gameObject.SetActive(true);
            FireTime += Time.deltaTime;
            FireTimer += Time.deltaTime;
            if(FireTimer>=1)
            {
                HP -= GameManager.Instance.FireDam;
                FireTimer = 0;
            }
            if (FireTime>=3)
            {
                FirePS.gameObject.SetActive(false);
                isFireing = false;
                FireTimer = 0;
            }
           
        }
    }
}
