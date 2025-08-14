using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverPopup : MonoBehaviour
{
    public GameObject gameOverPopup;
    public GameObject loosePopup;
    public GameObject newBestScorePopup;

    public Scores scores;
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        gameOverPopup.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.OnGameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnGameOver -= OnGameOver;
    }


    private void OnGameOver(bool isGameOver)
    {
        gameOverPopup.SetActive(true);
        loosePopup.SetActive(false);
        newBestScorePopup.SetActive(true);
        StartCoroutine(AnimateScoreIncrement(scores.GetCurrentScore()));
    }

    public IEnumerator AnimateScoreIncrement(int scores)
    {
        int currentScores = 0;
        while (currentScores < scores)
        {
            currentScores++;
            UpdateScoreText(currentScores);
            yield return new WaitForSeconds(0.05f);
        }
    }

    private void UpdateScoreText(int scores)
    {
        scoreText.text = scores.ToString();
    }
}
