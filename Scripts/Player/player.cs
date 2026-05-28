using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class player : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] countdownTimer timerScript;

    bool inHurtAnimation = false;

    float counter = 0;

    void Start()
    {
        UpdateHealthUI();
    }

    void Update()
    {
        if (counter <= 2 && inHurtAnimation)
           {
              counter += Time.deltaTime;
           }
        else
           {
              inHurtAnimation = false;
              counter = 0;
           }    
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Enemy Bullet"))
        {
            Destroy(other.gameObject);
            PlayerStats.instance.health -= 1;
            UpdateHealthUI();
            if (PlayerStats.instance.health <= 0)
            {
                UpdateHealthUI();
                Destroy(gameObject);
            }
        }

        if (other.gameObject.CompareTag("Bullet Drop"))
        {
            PlayerStats.instance.health += 5;
            PlayerStats.instance.health = Mathf.Clamp(PlayerStats.instance.health, 0, 35);
            UpdateHealthUI();
        }

    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if(inHurtAnimation == false)
            {
                PlayerStats.instance.health -= 1;
                UpdateHealthUI();
                inHurtAnimation = true;
                counter = 0;
            }
            if (PlayerStats.instance.health <= 0)
            {
                UpdateHealthUI();
                Destroy(gameObject);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Red Tree"))
        {
            timerScript.isRedTreeFound = true;
        }

        if (collision.gameObject.CompareTag("Zombie"))
        {
            PlayerStats.instance.health -= 35;
            UpdateHealthUI();
            Destroy(gameObject);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            inHurtAnimation = false;
            counter = 0;
        }
    }

    private void UpdateHealthUI()
    {
        healthText.text = "HP: " + PlayerStats.instance.health.ToString();
    }

}
