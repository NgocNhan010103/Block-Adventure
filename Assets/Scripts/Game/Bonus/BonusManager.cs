using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonusManager : MonoBehaviour
{
    public List<GameObject> bonuses;

    private void OnEnable()
    {
        GameEvents.OnShowBonus += ShowBonus;
    }

    private void OnDisable()
    {
        GameEvents.OnShowBonus -= ShowBonus;
    }

    private void ShowBonus(SquareColor color)
    {
        GameObject activeBonus = null;
        foreach (var bonus in bonuses)
        {
            if (bonus.GetComponent<Bonus>().squareColor == color)
            {
                activeBonus = bonus;
                bonus.SetActive(true);
            }
        }

        StartCoroutine(DeactivateBonus(activeBonus));
    }

    private IEnumerator DeactivateBonus(GameObject bonus)
    {
        yield return new WaitForSeconds(2);
        bonus.SetActive(false);
    }
}
