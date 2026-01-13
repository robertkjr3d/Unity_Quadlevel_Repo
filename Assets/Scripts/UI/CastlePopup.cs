using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CastlePopup : MonoBehaviour
{
    public static CastlePopup Instance { get; private set; }

    [SerializeField] ChessGameController chessGameController;

    [SerializeField] CanvasGroup canvasGroup;

    Action<bool> action;

    private void Awake()
    {
        Instance = this;
    }

    public void Show(Action<bool> action)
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

    public void OnYesButton()
    {
        action.Invoke(true);
        Hide();
    }

    public void OnNoButton()
    {
        action.Invoke(false);
        Hide();
    }
}
