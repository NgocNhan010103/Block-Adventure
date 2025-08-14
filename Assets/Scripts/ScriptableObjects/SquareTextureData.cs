using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TextureData
{
    public Sprite texture;
    public SquareColor squareColor;
}

[CreateAssetMenu(fileName = "SquareTextureData", menuName = "Data/Square Texture Data")]
[System.Serializable]
public class SquareTextureData : ScriptableObject
{
    public int tresholdValue = 10;
    private const int StartTresholdValue = 10;
    public List<TextureData> activeSquareTextures;

    public SquareColor currentColor;
    private SquareColor nextColor;

    public int GetCurrentColorIndex()
    {
        int currentIndex = 0;

        for (int index = 0; index < activeSquareTextures.Count; index++)
        {
            if (activeSquareTextures[index].squareColor == currentColor)
            {
                currentIndex = index;
            }
        }

        return currentIndex;
    }

    public void UpdateColor(int currentScore)
    {
        currentColor = nextColor;
        int currentColorIndex = GetCurrentColorIndex();

        if (currentColorIndex == activeSquareTextures.Count - 1)
        {
            nextColor = activeSquareTextures[0].squareColor;
        }
        else
        {
            nextColor = activeSquareTextures[currentColorIndex + 1].squareColor;
        }

        tresholdValue = StartTresholdValue + currentScore;
    }

    public void SetStartColor()
    {
        tresholdValue = StartTresholdValue;
        currentColor = activeSquareTextures[0].squareColor;
        nextColor = activeSquareTextures[1].squareColor;
    }

    private void Awake()
    {
        SetStartColor();
    }

    private void OnEnable()
    {
        SetStartColor();
    }
}
