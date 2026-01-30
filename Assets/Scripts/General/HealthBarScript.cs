using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class HealthBarScript : MonoBehaviour
{
    public Text healthText;
    public Image healthBar;
    public float AutoDamageTimeInSeconds;

    public int damagePoints;
    public int healingPoints;

    public float health;
    float maxHealth = 100;
    float lerpSpeed;

    public static HealthBarScript Instance;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }


    private void Start()
    {
       // health = maxHealth;
        StartCoroutine(AutoDamagePlayer());
    }

    private void Update()
    {
        healthText.text = health.ToString();
        if (health > maxHealth) health = maxHealth;

        lerpSpeed = 3f * Time.deltaTime;

        HealthBarFiller();
        ColorChanger();
    }

    void HealthBarFiller()
    {
  
        healthBar.fillAmount = Mathf.Lerp(healthBar.fillAmount, (health / maxHealth), lerpSpeed);
    }
    void ColorChanger()
    {
        Color healthColor = Color.Lerp(new Color(1,0,0,.8f) , new Color(0,1,0,.4f), (health / maxHealth));
        
        
        healthBar.color = healthColor;
    }

    bool DisplayHealthPoint(float _health, int pointNumber)
    {
        return ((pointNumber * 10) >= _health);
    }

    public void Damage()
    {
        if (health > 0)
            health -= damagePoints;

        PlayerJSONUpdate.Instance.sendStaminaData(health);
    }
    public void Heal(int healPoints)
    {
        if (health < maxHealth)
            health += healPoints;

        PlayerJSONUpdate.Instance.sendStaminaData(health);

    }

    IEnumerator AutoDamagePlayer()
    {
        while(true)
        {
            yield return new WaitForSeconds(AutoDamageTimeInSeconds);
            Damage();
        }
    }
}
