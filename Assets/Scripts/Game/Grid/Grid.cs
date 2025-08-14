using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Grid : MonoBehaviour
{
    public ShapeStorage shapeStorage;
    public int columns = 0;
    public int rows = 0;
    public float squaresGap = 0.1f;
    public GameObject gridSquare;
    public Vector2 startPosition = new Vector2(0, 0);
    public float squareScale = 0.5f;
    public float everySquareOffset = 0;
    public SquareTextureData squareTextureData;

    private Vector2 offset = new Vector2(0, 0);
    private List<GameObject> gridSquares = new List<GameObject>();

    private LineIndicator lineIndicator;

    private SquareColor currentActivetSquareColor = SquareColor.NotSet;
    private List<SquareColor> colorsInTheGrid = new List<SquareColor>();

    private void OnEnable()
    {
        GameEvents.OnShapeCanBePlaced += OnShapeCanBePlaced;
        GameEvents.OnUpdateSquareColor += ChangeSquareColor;
        GameEvents.OnCheckPlayerLost += CheckIfPlayerLost;
    }

    private void OnDisable()
    {

        GameEvents.OnShapeCanBePlaced -= OnShapeCanBePlaced;
        GameEvents.OnUpdateSquareColor -= ChangeSquareColor;
        GameEvents.OnCheckPlayerLost -= CheckIfPlayerLost;
    }

    private void Start()
    {
        lineIndicator = GetComponent<LineIndicator>();
        CreateGrid();
        currentActivetSquareColor = squareTextureData.activeSquareTextures[0].squareColor;
    }

    private void ChangeSquareColor(SquareColor color)
    {
        currentActivetSquareColor = color;
    }

    private List<SquareColor> GetUniqueOccupiedSquareColors()
    {
        List<SquareColor> squareColors = new List<SquareColor>();

        foreach (var square in gridSquares)
        {
            var gridSquare = square.GetComponent<GridSquare>();
            if (gridSquare.SquareOccupied)
            {
                var color = gridSquare.GetCurrentColor();
                if (!squareColors.Contains(color)) 
                {
                    squareColors.Add(color);
                }
            }
        }

        return squareColors;
    }

    private void CreateGrid()
    {
        SpawnGridSquares();
        SetGridSquarePositions();
    }

    private void SetGridSquarePositions()
    {
        int colNumber = 0;
        int rowNumber = 0;
        Vector2 squareGapNumber = new Vector2(0, 0);
        bool rowMoved = false;

        var squareRect = gridSquares[0].GetComponent<RectTransform>();

        offset.x = squareRect.rect.width * squareRect.transform.localScale.x + everySquareOffset;
        offset.y = squareRect.rect.height * squareRect.transform.localScale.y + everySquareOffset;

        foreach (GameObject square in gridSquares)
        {
            if (colNumber + 1 > columns)
            {
                squareGapNumber.x = 0; //=> next colums
                colNumber = 0;
                rowNumber++;
                rowMoved = true;
            }

            float posXOffset = offset.x * colNumber + (squareGapNumber.x * squaresGap);
            float posYOffset = offset.y * rowNumber + (squareGapNumber.y * squaresGap);

            if (colNumber > 0 && colNumber % 3 == 0)
            {
                squareGapNumber.x++;
                posXOffset += squaresGap;
            }

            if (rowNumber > 0 && rowNumber % 3 == 0 && rowMoved == false)
            {
                rowMoved = true;
                squareGapNumber.y++;
                posYOffset += squaresGap;
            }

            square.GetComponent<RectTransform>().anchoredPosition = new Vector2(startPosition.x + posXOffset, startPosition.y - posYOffset);
            square.GetComponent<RectTransform>().localPosition = new Vector3(startPosition.x + posXOffset, startPosition.y - posYOffset, 0);

            colNumber++;
        }
    }

    private void SpawnGridSquares()
    {
        int squareIndex = 0;
        for (int row = 0; row < rows; ++row)
        {
            for (int col = 0; col < columns; ++col)
            {
                gridSquares.Add(Instantiate(gridSquare));

                gridSquares[gridSquares.Count - 1].GetComponent<GridSquare>().SquareIndex = squareIndex;
                gridSquares[gridSquares.Count - 1].transform.SetParent(transform);
                gridSquares[gridSquares.Count - 1].transform.localScale = new Vector3(squareScale, squareScale, squareScale);
                gridSquares[gridSquares.Count - 1].GetComponent<GridSquare>().SetImage(lineIndicator.GetGridSquareIndex(squareIndex) % 2 == 0);
                squareIndex++;
            }
        }
    }


    private void OnShapeCanBePlaced()
    {
        List<int> squareIndexes = new List<int>();

        foreach (var square in gridSquares)
        {
            var gridSquare = square.GetComponent<GridSquare>();

            if (gridSquare.Selected && !gridSquare.SquareOccupied)
            {
                squareIndexes.Add(gridSquare.SquareIndex);
                gridSquare.Selected = false;
            }
        }

        var currentSelectedShape = shapeStorage.GetCurrentSelectedShape();
        if (currentSelectedShape == null)
            return;

        if (currentSelectedShape.TotalSquareNumber == squareIndexes.Count)
        {
            foreach (int squareIndex in squareIndexes)
            {
                gridSquares[squareIndex].GetComponent<GridSquare>().PlaceShapeOnBoard(currentActivetSquareColor);
            }

            var shapeLeft = 0;

            foreach (var shape in shapeStorage.shapeList)
            {
                if (shape.IsOnStartPosition() && shape.IsAnyOfShapeSquareActive())
                {
                    shapeLeft++;
                }
            }

            if (shapeLeft == 0)
            {
                GameEvents.RaiseRequestNewShapes();
            }
            else
            {
                GameEvents.RaiseSetShapeInactive();
            }

            CheckIfAnyLineIsCompleted();
        }
        else
        {
            GameEvents.RaiseMoveShapeToStartPosition();
        }
    }

    void CheckIfAnyLineIsCompleted()
    {
        List<int[]> lines = new List<int[]>();

        foreach (var column in lineIndicator.columnIndexes)
        {
            lines.Add(lineIndicator.GetVerticalLine(column));
        }

        //row Completed
        for (int row = 0; row < 9; row++)
        {
            List<int> data = new List<int>(9);

            for (int index = 0; index < 9; index++)
            {
                data.Add(lineIndicator.lineData[row, index]);
            }

            lines.Add(data.ToArray());
        }

        //square Completed
        for (int square = 0; square < 9; square++)
        {
            List<int> data = new List<int>(9);
            for (int index = 0; index < 9; index++)
            {
                data.Add(lineIndicator.squareData[square, index]);
            }

            lines.Add(data.ToArray());
        }

        colorsInTheGrid = GetUniqueOccupiedSquareColors();

        int completedLines = GetNumberOfSquareCompleted(lines);

        if (completedLines >= 2)
        {
            GameEvents.RaiseShowCongratulationMessages();
        }

        int totalScore = 10 * completedLines;
        int bonusScore = ShouldPlayColorBonusAnimation();
        GameEvents.RaiseAddScore(totalScore + bonusScore);

        bool isShapeRequestLimitReached = RequestNewShapes.instance.IsShapeChangeLimitReached();

        if (isShapeRequestLimitReached)
        {
            GameEvents.RaiseCheckPlayerLost();
        }
    }

    private int ShouldPlayColorBonusAnimation()
    {
        List<SquareColor> colorsInTheGridAfterLineRemoved = GetUniqueOccupiedSquareColors();
        SquareColor colorToPlayBonus = SquareColor.NotSet;

        foreach (var squareColor in colorsInTheGrid)
        {
            if (!colorsInTheGridAfterLineRemoved.Contains(squareColor))
            {
                colorToPlayBonus = squareColor;
            }
        }
        
        if (colorToPlayBonus == SquareColor.NotSet)
        {
            return 0;
        }

        if (colorToPlayBonus == currentActivetSquareColor)
        {
            return 0;
        }

        GameEvents.RaiseShowBonus(colorToPlayBonus);

        return 50;
    }

    private int GetNumberOfSquareCompleted(List<int[]> lines)
    {
        List<int[]> completedLines = new List<int[]>();

        int linesCompleted = 0;
        foreach (var line in lines)
        {
            bool lineCompleted = true;
            foreach (var squareIndex in line)
            {
                var comp = gridSquares[squareIndex].GetComponent<GridSquare>();
                if (comp.SquareOccupied == false)
                {
                    lineCompleted = false;
                }
            }

            if (lineCompleted)
            {
                completedLines.Add(line);
            }
        }

        foreach (var line in completedLines)
        {
            bool completed = false;

            foreach (var squareIndex in line)
            {
                var comp = gridSquares[squareIndex].GetComponent<GridSquare>();
                comp.Deactivate();
                comp.ClearOccupied();
                completed = true;
            }

            if (completed)
            {
                linesCompleted++;
            }
        }

        return linesCompleted;
    }

    private void CheckIfPlayerLost()
    {
        int validShape = 0;

        for (int index = 0; index < shapeStorage.shapeList.Count; index++)
        {
            bool isShapeActive = shapeStorage.shapeList[index].IsAnyOfShapeSquareActive();
            if (CanBePlacedForShape(shapeStorage.shapeList[index]) && isShapeActive)
            {
                shapeStorage.shapeList[index]?.ActivateShape();
                validShape++;
            }
        }

        if (validShape == 0)
        {
            GameEvents.RaiseGameOver(false);
            Debug.LogError("Game Over");
        }
    }

    private bool CanBePlacedForShape(Shape currentShape)
    {
        var currentShapeData = currentShape.shapData;
        var shapeColumns = currentShapeData.columns;
        var shapeRows = currentShapeData.rows;

        //All indexes of filled up square
        List<int> originalShapeFilledUpSquare = new List<int>();
        var squareIndex = 0;

        for (int rowIndex = 0; rowIndex < shapeRows; rowIndex++)
        {
            for (int columnIndex = 0; columnIndex < shapeColumns; columnIndex++)
            {
                if (currentShapeData.board[rowIndex].column[columnIndex])
                {
                    originalShapeFilledUpSquare.Add(squareIndex);
                }

                squareIndex++;
            }
        }

        if (currentShape.TotalSquareNumber != originalShapeFilledUpSquare.Count)
        {
            Debug.LogError("Number of filled up square are not the same as the original shape have");
        }

        List<int[]> squareList = GetAllSquareCombination(shapeColumns, shapeRows);

        bool canBePlaced = false;

        foreach (var square in squareList)
        {
            bool shapeCanBePlacedOnBoard = true;

            foreach (var squareIndexToCheck in originalShapeFilledUpSquare)
            {
                var comp = gridSquares[square[squareIndexToCheck]].GetComponent<GridSquare>();

                if (comp.SquareOccupied)
                {
                    shapeCanBePlacedOnBoard = false;
                }
            }

            if (shapeCanBePlacedOnBoard)
            {
                canBePlaced = true;
            }
        }

        return canBePlaced;
    }

    private List<int[]> GetAllSquareCombination(int columns, int rows)
    {
        List<int[]> squareList = new List<int[]>();
        int lastColumnIndex = 0;
        int lastRowIndex = 0;

        int safeIndex = 0;

        while (lastRowIndex + (rows - 1) < 9)
        {
            List<int> rowData = new List<int>();

            for (int row = lastRowIndex; row < lastRowIndex + rows; row++)
            {
                for (int column = lastColumnIndex; column < lastColumnIndex + columns; column++)
                {
                    rowData.Add(lineIndicator.lineData[row, column]);
                }
            }

            squareList.Add(rowData.ToArray());

            lastColumnIndex++;

            if (lastColumnIndex + (columns - 1) >= 9)
            {
                lastRowIndex++;
                lastColumnIndex = 0;
            }

            safeIndex++;
            if (safeIndex > 100)
            {
                break;
            }
        }

        return squareList;
    }
}
