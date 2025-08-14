using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CongratulationMessages : MonoBehaviour
{
    public List<GameObject> messages;

    private void Start()
    {
        GameEvents.OnShowCongratulationMessages += ShowCongratulationMessages;
    }

    private void OnDisable()
    {
        GameEvents.OnShowCongratulationMessages -= ShowCongratulationMessages;
    }

    private void ShowCongratulationMessages()
    {
        int index = UnityEngine.Random.Range(0, messages.Count);
        messages[index].SetActive(true);
    }
}
