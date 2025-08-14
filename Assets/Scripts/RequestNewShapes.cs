using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RequestNewShapes : MonoBehaviour
{
    public static RequestNewShapes instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public int numberOfRequaest;
    public TextMeshProUGUI numberText;

    private int currentNumberOfRquest;
    private Button requestButton;
    private bool isLocked = false;

    private void Start()
    {
        currentNumberOfRquest = numberOfRequaest;
        requestButton = GetComponentInChildren<Button>();
        numberText = GetComponentInChildren<TextMeshProUGUI>();
        UpdateNumbertext();
        UnLock();
    }
    public bool IsShapeChangeLimitReached()
    {
        return isLocked;
    }

    public void OnRequestNewShapes()
    {
        if (isLocked) return;

        currentNumberOfRquest--;
        GameEvents.RaiseRequestNewShapes();
        GameEvents.RaiseCheckPlayerLost();

        if (currentNumberOfRquest <= 0)
        {
            Lock();
        }
        UpdateNumbertext();
    }

    private void UpdateNumbertext()
    {
        numberText.text = currentNumberOfRquest.ToString();
    }



    private void Lock()
    {
        isLocked = true;
        requestButton.interactable = false;
    }

    private void UnLock()
    {
        isLocked = false;
        requestButton.interactable = true;
    }
}
