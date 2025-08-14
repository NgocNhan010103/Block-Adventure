using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action OnCheckPlayerLost;
    public static event Action<bool> OnGameOver;
    public static event Action<int> OnAddScores; 
    public static event Action OnShapeCanBePlaced;
    public static event Action OnMoveShapeToStartPosition;
    public static event Action OnRequestNewShapes;
    public static event Action OnSetShapeInactive;
    public static event Action<int, int> OnUpdateBestScoreBar;
    public static event Action<SquareColor> OnUpdateSquareColor;
    public static event Action OnShowCongratulationMessages;
    public static event Action<SquareColor> OnShowBonus;

    private static void Raise(Action action) => action?.Invoke();
    private static void Raise<T>(Action<T> action, T arg) => action?.Invoke(arg);

    public static void RaiseCheckPlayerLost() => OnCheckPlayerLost?.Invoke();
    public static void RaiseGameOver(bool isGameOver) => OnGameOver?.Invoke(isGameOver);
    public static void RaiseAddScore(int score) => OnAddScores?.Invoke(score);
    public static void RaiseShapeCanBePlaced() => OnShapeCanBePlaced?.Invoke();
    public static void RaiseMoveShapeToStartPosition() => OnMoveShapeToStartPosition?.Invoke();
    public static void RaiseRequestNewShapes() => OnRequestNewShapes?.Invoke();
    public static void RaiseSetShapeInactive() => OnSetShapeInactive?.Invoke();
    public static void RaiseUpdateBestScoreBar(int currentScore, int bestScore) => OnUpdateBestScoreBar?.Invoke(currentScore, bestScore);
    public static void RaiseUpdateSquareColor(SquareColor squareColor) => OnUpdateSquareColor?.Invoke(squareColor);
    public static void RaiseShowCongratulationMessages() => OnShowCongratulationMessages?.Invoke();
    public static void RaiseShowBonus(SquareColor color) => OnShowBonus?.Invoke(color);
}
