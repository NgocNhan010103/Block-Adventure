using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BestScoreBar : MonoBehaviour
{
    public Image fillInImage;
    public TextMeshProUGUI bestScoreText;

    private void Start()
    {
        fillInImage.fillAmount = 0;
    }

    private void OnEnable()
    {
        GameEvents.OnUpdateBestScoreBar += UpdateBestScoreBar;
    }

    private void OnDisable()
    {
        GameEvents.OnUpdateBestScoreBar -= UpdateBestScoreBar;
    }

    private void UpdateBestScoreBar(int currentScore, int bestScore)
    {
        float currentPrecentage = (float)currentScore /(float) bestScore;
        fillInImage.fillAmount = currentPrecentage;
        bestScoreText.text = bestScore.ToString();
        Debug.Log($"current Score :{currentScore}, best score : {bestScore}");
    }
}
