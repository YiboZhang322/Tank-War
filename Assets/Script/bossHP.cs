using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    public Slider healthBar;  
    public GameObject explosionEffect,GameOverUI,NextBTN;
    private bool isDead;
    public bool isPlayer;
    public Text text;
    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
            healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }
    public GameObject HItUI;
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if(HItUI!=null)
        {
            HItUI.SetActive(true);
            Invoke("YC", 0.5f);
        }
        if (healthBar != null)
            healthBar.value = currentHealth;

        if (currentHealth <= 0)
            Die();
    }
    void YC()
    {
        HItUI.SetActive(false);
    }
    private void Update()
    {
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
    public GameObject WinImage;
    void Die()
    {
        Time.timeScale = 0;
        GameOverUI.SetActive(true);
        if (isPlayer)
        {
           
            text.text = "LOSE";
            WinImage.SetActive(false);
            NextBTN.SetActive(false);
        }
        else
        {
            if (explosionEffect != null)
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            WinImage.SetActive(true);
            text.text = "WIN";
            NextBTN.SetActive(true);
            Destroy(gameObject);
        }
    
    }
}
