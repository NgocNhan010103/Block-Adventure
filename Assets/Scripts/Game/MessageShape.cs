using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageShape : MonoBehaviour
{
    public RectTransform uiElement;


    private void OnEnable()
    {
        uiElement = GetComponent<RectTransform>();
        ZoomAndShake();
        StartCoroutine(DeactivateMessage());
    }

    public void ZoomAndShake()
    {
        uiElement.DOKill();

        Sequence seq = DOTween.Sequence();

        seq.Append(uiElement.DOScale(0.12f, 0.5f).SetEase(Ease.OutBack)) //Zoom
           .Append(uiElement.DOShakePosition(
                duration: 2f,
                strength: new Vector3(10f, 10f, 0),
                vibrato: 10,
                randomness: 90f,
                snapping: false,
                fadeOut: true
            ))
           .Append(uiElement.DOScale(0f, 0.5f).SetEase(Ease.InBack)); 
    }
    public IEnumerator DeactivateMessage()
    {
        yield return new WaitForSeconds(3f);
        gameObject.SetActive(false);
    }
}
