using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    public GameObject gameOverScreen;
    public TextMeshProUGUI secondsSurvivedUi;

    private bool isGameOver = false;

    void Start()
    {
        FindObjectsByType<PlayerController>().First().onPlayerDeath += OnGameOver;
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(0);
            }
        }
    }

    public void OnGameOver()
    {
        gameOverScreen.SetActive(true);
        secondsSurvivedUi.text = Math.Floor(Time.timeSinceLevelLoad).ToString();

        isGameOver = true;
    }
}
