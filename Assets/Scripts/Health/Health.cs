using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField] Slider healthSlider;
    [SerializeField] float maxHealth = 100f;
    Animator animator;
    [SerializeField] Movement movement;


    float currentHealth;
    bool isDead = false;



    [SerializeField] GameObject DeathPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        healthSlider.minValue = 0;
        healthSlider.maxValue = maxHealth;

        UpdateHUD();
        animator = GetComponent<Animator>();
        DeathPanel.SetActive(false);



    }
    public void TakeDamage(float damage) 
    {
        if (isDead) return;
        currentHealth -= damage;
        UpdateHUD();
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public void addHeal(float heal)
    {
        currentHealth += heal;
        UpdateHUD();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateHUD()
    {
        healthSlider.value = currentHealth;
    }

    void Die()
    {
        isDead = true;
        Debug.Log("DED");
        animator.SetBool("isDead", true);
        movement.enabled = false;

        DeathPanel.SetActive(true);

    }
    public void GameRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void GameExit()
    {
        Application.Quit();
    }
}
