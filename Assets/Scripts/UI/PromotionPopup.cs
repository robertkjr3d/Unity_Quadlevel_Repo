using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PromotionPopup : MonoBehaviour
{
    public static PromotionPopup Instance { get; private set; }

    [SerializeField] ChessGameController chessGameController;
    [SerializeField] CanvasGroup canvasGroup;

    Action<PieceType> action;

    private void Awake()
    {
        Instance = this;
    }

    public void Show(Action<PieceType> action)
    {
        chessGameController.SetGameState(ChessGameController.GameState.WaitingForInput);

        this.action = action;

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        chessGameController.SetGameState(ChessGameController.GameState.Play);
    }

    public void Knight()
    {
        action.Invoke(PieceType.Knight);
        Hide();
    }

    public void Rook()
    {
        action.Invoke(PieceType.Rook);
        Hide();
    }

    public void Bishop()
    {
        action.Invoke(PieceType.Bishop);
        Hide();
    }

    public void Queen()
    {
        action.Invoke(PieceType.Queen);
        Hide();
    }

}
