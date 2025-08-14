using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class BestScoreData
{
    public int score = 0;
}
public class Scores : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public TextMeshProUGUI scoreText;

    private BestScoreData bestScores = new BestScoreData();
    private bool isNewBestScore = false;
    public int currentScores;

    private void Awake()
    {
        if (PlayerPrefs.HasKey(JsonData.PP_USER_DATA))
        {
            UserData.LoadData();
            bestScores = UserData.bestScoreData;
        }
        else
        {
            UserData.bestScoreData = new BestScoreData();
            UserData.bestScoreData.score = 0;
            UserData.SaveData();
        }
    }

    private void Start()
    {
        currentScores = 0;
        isNewBestScore = false;
        GameEvents.RaiseUpdateBestScoreBar(currentScores, bestScores.score);
        squareTextureData.SetStartColor();
        UpdateScoreText();
    }

    private void OnEnable()
    {
        GameEvents.OnAddScores += AddScores;
        GameEvents.OnGameOver += SaveBestScore;
    }

    private void OnDisable()
    {
        GameEvents.OnAddScores -= AddScores;
        GameEvents.OnGameOver -= SaveBestScore;
    }

    public int GetCurrentScore()
    {
        return currentScores;
    }

    private void SaveBestScore(bool isNewBestScore)
    {
        UserData.bestScoreData = bestScores;
        UserData.SaveData();
    }

    private void AddScores(int scores)
    {
        StartCoroutine(AnimateScoreIncrement(scores));
        if (currentScores > bestScores.score)
        {
            isNewBestScore = true;
            bestScores.score = currentScores;
            SaveBestScore(isNewBestScore);
        }

        UpdateSquareColor();
        GameEvents.RaiseUpdateBestScoreBar(currentScores, bestScores.score);
    }

    private void UpdateSquareColor()
    {
        if (currentScores >= squareTextureData.tresholdValue)
        {
            squareTextureData.UpdateColor(currentScores);
            GameEvents.RaiseUpdateSquareColor(squareTextureData.currentColor);
        }
    }

    private void UpdateScoreText()
    {
        scoreText.text = currentScores.ToString();
    }

    public IEnumerator AnimateScoreIncrement(int scores)
    {
        int newScores = currentScores + scores;
        while (currentScores < newScores)
        {
            currentScores++;
            UpdateScoreText();
            yield return new WaitForSeconds(0.05f);
        }
    }
}
