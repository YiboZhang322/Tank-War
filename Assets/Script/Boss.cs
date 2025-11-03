using UnityEngine;

public class Boss : MonoBehaviour
{
    public Transform firePoint;
    public GameObject fireballPrefab;
    public float shootInterval = 2f;
    public Transform target;

    private float timer;
    private bool isDead, isFireing;
    private float FireTime, FireTimer;
    public BossHealth bossHealth;
    public ParticleSystem FirePS;
    public AudioClip AttackClip,HitClip;
    private AudioSource audioSource;
    public float HitTimer;
    private bool isHit;
    private void OnCollisionEnter(Collision collision)
    {
        if (isHit)
        {
            Destroy(collision.gameObject);
            return;
        }
          
        if (collision.gameObject.CompareTag("shell"))
        {
            isHit = true;
            if (GameManager.Instance.isFire)
                isFireing = true;
            audioSource.clip = HitClip;
            if(!audioSource.isPlaying)
            audioSource.Play();
            bossHealth.TakeDamage( 10);
            Debug.Log(gameObject.name + "     " + bossHealth.currentHealth);
            Destroy(collision.gameObject);
        }
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        if (target == null || firePoint == null) return;
        if(isHit)
        {
            HitTimer += Time.deltaTime;
            if(HitTimer>=5)
            {
                isHit = false;
                HitTimer = 0;
            }
        }

        timer += Time.deltaTime;

        if (isFireing)
        {
            FirePS.gameObject.SetActive(true);
            FireTime += Time.deltaTime;
            FireTimer += Time.deltaTime;
            if (FireTimer >= 1)
            {
                bossHealth.TakeDamage(GameManager.Instance.FireDam);
                FireTimer = 0;
            }
            if (FireTime >= 3)
            {
                FirePS.gameObject.SetActive(false);
                isFireing = false;
                FireTime = 0;
                FireTimer = 0;
            }

        }
        if (timer >= shootInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    void Shoot()
    {
 
        Vector3 direction = (target.position - firePoint.position).normalized;


        GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.LookRotation(direction));


        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(direction), 0.1f);
        audioSource.clip = AttackClip;
        audioSource.Play();
    }
}
