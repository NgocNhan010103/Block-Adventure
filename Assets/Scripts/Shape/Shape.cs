using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Shape : MonoBehaviour, IPointerClickHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    public GameObject squareShapeImage;
    public Vector3 shapeSelectedScale;
    public Vector2 offset = new Vector2(0f, 700f);

    public ShapeData shapData;

    public int TotalSquareNumber { get; set; }

    private List<GameObject> shapes = new List<GameObject>();
    private Vector3 shapeStartScale;
    private RectTransform rectTransform;
    private bool isShapeDraggable = true;
    private Canvas canvas;
    private Vector3 startPosition;
    private bool isShapeActive = true;

    private void Awake()
    {
        shapeStartScale = GetComponent<RectTransform>().localScale;
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        isShapeDraggable = true;
        startPosition = rectTransform.localPosition;
        isShapeActive = true;
    }

    private void OnEnable()
    {
        GameEvents.OnMoveShapeToStartPosition += MoveShapeToStartPosition;
        GameEvents.OnSetShapeInactive += SetShapeInactive;
    }

    private void OnDisable()
    {
        GameEvents.OnMoveShapeToStartPosition -= MoveShapeToStartPosition;
        GameEvents.OnSetShapeInactive -= SetShapeInactive;
    }

    public bool IsOnStartPosition()
    {
        return rectTransform.localPosition == startPosition;
    }

    public bool IsAnyOfShapeSquareActive()
    {
        foreach (var square in shapes)
        {
            if (square.gameObject.activeSelf)
                return true;
        }
        return false;
    }

    public void ActivateShape()
    {
        if (!isShapeActive)
        {
            foreach (var square in shapes)
            {
                square?.GetComponent<ShapeSquare>().ActivateShape();
            }
        }

        isShapeActive = true;
    }

    public void SetShapeInactive()
    {
        if (IsOnStartPosition() == false && IsAnyOfShapeSquareActive())
        {
            foreach (var square in shapes)
            {
                square.gameObject.SetActive(false);
            }
        }
    }

    public void DeactivateShape()
    {
        if (isShapeActive)
        {
            foreach (var square in shapes)
            {
                square?.GetComponent<ShapeSquare>().DeactivateShape();
            }
        }

        isShapeActive = false;
    }

    public void RequestNewShape(ShapeData shapeData)
    {
        rectTransform.localPosition = startPosition;
        CreateShape(shapeData);
    }

    public void CreateShape(ShapeData shapeData)
    {
        this.shapData = shapeData;
        TotalSquareNumber = GetNumberOfSquare(shapeData);

        while (shapes.Count <= TotalSquareNumber)
        {
            shapes.Add(Instantiate(squareShapeImage, transform));
        }

        foreach (GameObject shape in shapes)
        {
            shape.gameObject.transform.position = Vector3.zero;
            shape.gameObject.SetActive(false);
        }

        var squareRect = squareShapeImage.GetComponent<RectTransform>();
        Vector2 moveDistance = new Vector2(squareRect.rect.width * squareRect.localScale.x, squareRect.rect.height * squareRect.localScale.y);

        int currentIndexInList = 0;

        //set position to form final shape
        for (int row = 0; row < shapData.rows; row++)
        {
            for (int col = 0; col < shapData.columns; col++)
            {
                if (shapData.board[row].column[col])
                {
                    shapes[currentIndexInList].SetActive(true);
                    shapes[currentIndexInList].GetComponent<RectTransform>().localPosition = new Vector2(GetXPositionForShapeSquare(shapeData, col, moveDistance), GetYPositionForShapeSquare(shapeData, row, moveDistance));
                    currentIndexInList++;
                }
            }
        }
    }

    private float GetYPositionForShapeSquare(ShapeData shapeData, int row, Vector2 moveDistance)
    {
        float shiftOnY = 0;

        if (shapeData.rows > 1)
        {
            if (shapeData.rows % 2 != 0)
            {
                int midSquareIndex = (shapeData.rows - 1) / 2;
                int mutiplier = (shapeData.rows - 1) / 2;
                if (row < midSquareIndex)
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= mutiplier;
                }
                else if (row > midSquareIndex)
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= mutiplier;
                }
            }
            else
            {
                int midSquareIndex2 = (shapeData.rows == 2) ? 1 : (shapeData.rows / 2);
                int midSquareIndex1 = (shapeData.rows == 2) ? 0 : (shapeData.rows - 2);
                int mutiplier = shapeData.rows / 2;

                if (row == midSquareIndex2 || row == midSquareIndex1)
                {
                    if (row == midSquareIndex2)
                    {
                        shiftOnY = (moveDistance.y / 2) * -1;
                    }
                    if (row == midSquareIndex1)
                    {
                        shiftOnY = moveDistance.y / 2;
                    }
                }

                if (row < midSquareIndex2 && row < midSquareIndex1)
                {
                    //move on minus
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= mutiplier;
                }
                else if (row > midSquareIndex1 && row > midSquareIndex2)
                {
                    //move on plus
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= mutiplier;
                }
            }
        }
        return shiftOnY;
    }

    public float GetXPositionForShapeSquare(ShapeData shapeData, int column, Vector2 moveDistance)
    {
        float shiftOnX = 0;

        //caculate vertical position
        if (shapeData.columns > 1)
        {
            if (shapeData.columns % 2 != 0)
            {
                int midSquareIndex = (shapeData.columns - 1) / 2;
                int mutiplier = (shapeData.columns - 1) / 2;
                if (column < midSquareIndex)
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= mutiplier;
                }
                else if (column > midSquareIndex)
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= mutiplier;
                }
            }
            else
            {
                int midSquareIndex2 = (shapeData.columns == 2) ? 1 : (shapeData.columns / 2);
                int midSquareIndex1 = (shapeData.columns == 2) ? 0 : (shapeData.columns - 1);
                int mutiplier = shapeData.columns / 2;

                if (column == midSquareIndex2 || column == midSquareIndex1)
                {
                    if (column == midSquareIndex2)
                    {
                        shiftOnX = moveDistance.x / 2;
                    }
                    if (column == midSquareIndex1)
                    {
                        shiftOnX = (moveDistance.x / 2) * -1;
                    }
                }

                if (column < midSquareIndex2 && column < midSquareIndex1)
                {
                    //move on negative
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= mutiplier;
                }
                else if (column > midSquareIndex1 && column > midSquareIndex2)
                {
                    //move on plus
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= mutiplier;
                }
            }
        }
        return shiftOnX;
    }

    private int GetNumberOfSquare(ShapeData shapeData)
    {
        int num = 0;

        foreach (var row in shapeData.board)
        {
            foreach (var active in row.column)
            {
                if (active)
                {
                    num++;
                }
            }
        }

        return num;
    }

    public void OnPointerClick(PointerEventData eventData)
    {

    }

    public void OnPointerUp(PointerEventData eventData)
    {

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        GetComponent<RectTransform>().localScale = shapeSelectedScale;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.zero;
        rectTransform.pivot = Vector2.zero;

        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, eventData.position, Camera.main, out position);
        rectTransform.localPosition = position + offset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        GetComponent<RectTransform>().localScale = shapeStartScale;

        GameEvents.RaiseShapeCanBePlaced() ;
    }

    public void OnPointerDown(PointerEventData eventData)
    {

    }

    private void MoveShapeToStartPosition()
    {
        rectTransform.transform.localPosition = startPosition;
    }
}
