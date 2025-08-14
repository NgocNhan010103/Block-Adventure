using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NewBehaviourScript : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public bool isUpdateImageOnRechedTreshold = false;

    private void OnEnable()
    {
        UpdateSquareColorBaseOnCurrentPoints();
        if (isUpdateImageOnRechedTreshold)
        {
            GameEvents.OnUpdateSquareColor += UpdateSquareColor;
        }
    }

    private void OnDisable()
    {
        if (isUpdateImageOnRechedTreshold) 
        {
            GameEvents.OnUpdateSquareColor -= UpdateSquareColor;
        }
    }

    private void UpdateSquareColorBaseOnCurrentPoints()
    {
        foreach (var squareTexture in squareTextureData.activeSquareTextures)
        {
            if (squareTextureData.currentColor == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
            }
        }
    }

    private void UpdateSquareColor(SquareColor color)
    {
        foreach (var squareTexture in squareTextureData.activeSquareTextures)
        {
            if (color == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
            }
        }
    }
}
