using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIManager : MonoBehaviour
{
    private void Awake()
    {
        if (Application.isEditor == false)
        {
            Debug.unityLogger.logEnabled = false;
        }
    }

    public Button openSettingButton;
    public Button closeSettingButton;

    public RectTransform settingScreen;
    [SerializeField] private float targetWidth = 500f;
    [SerializeField] private float duration = 1f;

    public void SettingScreenOpenedAnimator()
    {
        settingScreen.DOSizeDelta(new Vector2(targetWidth, settingScreen.sizeDelta.y), duration).SetEase(Ease.OutCubic);
        openSettingButton.gameObject.SetActive(false);
        closeSettingButton.gameObject.SetActive(true);
    }


    public void SettingScreenClosedAnimator()
    {
        settingScreen.DOSizeDelta(new Vector2(0, settingScreen.sizeDelta.y), duration).SetEase(Ease.OutCubic);
        openSettingButton.gameObject.SetActive(true);
        closeSettingButton.gameObject.SetActive(false);
    }

    public void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
    }
}
