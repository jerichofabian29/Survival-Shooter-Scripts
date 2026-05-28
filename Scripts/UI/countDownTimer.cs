using UnityEngine;
using TMPro;  
using UnityEngine.SceneManagement;
using System;

public class countdownTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [SerializeField] private GameObject gameCompleteUI;
    [SerializeField] private GameObject gameOverUI;


    [SerializeField] private float totalTime = 60f; // in seconds

    [SerializeField] bool isLevel4and5 = false;
    [SerializeField] bool isLevel5 = false;
    private float remainingTime;

    public bool isRedTreeFound = false;

    private void Start()
    {
        remainingTime = totalTime;
    }

    private void Update()
    {

        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;

            if (remainingTime < 0)
            {
                remainingTime = 0;
            }


            var time = TimeSpan.FromSeconds(remainingTime);
            timerText.text = time.ToString(@"m\:ss");
        }
        else
        {
            if(isLevel4and5 == false)
            {
                timerText.text = "0:00";
                gameCompleteUI.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0f;
            }
           
        }

        if(isLevel4and5 && isRedTreeFound)
        {
            timerText.text = "0:00";
            gameCompleteUI.SetActive(true);
            if (isLevel5)
            {
                finalScoreText.text = "Final Score: " + PlayerStats.score.ToString();
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }

        if (GameObject.FindGameObjectWithTag("Player") == null || (remainingTime <= 0 && isLevel4and5 == true))
        {
            gameOverUI.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
    }
}
