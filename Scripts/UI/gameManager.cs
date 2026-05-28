using UnityEngine;
using System.Collections;
using TMPro;

public class gameManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private TextMeshProUGUI scoreText;

    void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(SaveCheckPoint());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        UpdateScoreUI();
    }

    private IEnumerator SaveCheckPoint()
    {
        yield return new WaitForSeconds(1f);

        PlayerStats.instance.healthAtCheckpoint = PlayerStats.instance.health;
        PlayerStats.instance.scoreAtCheckpoint = PlayerStats.score;

        GameState.instance.pistolAmmoAtCheckpoint = GameState.instance.pistolAmmo;
        GameState.instance.rifleAmmoAtCheckpoint = GameState.instance.rifleAmmo;
        GameState.instance.rifleReserveAtCheckpoint = GameState.instance.rifleReserve;
        GameState.instance.shotgunAmmoAtCheckpoint = GameState.instance.shotgunAmmo;
        GameState.instance.shotgunReserveAtCheckpoint = GameState.instance.shotgunReserve;
    }

    public void UpdateScoreUI()
    {
        scoreText.text = "Score: " + PlayerStats.score;
    }
}
