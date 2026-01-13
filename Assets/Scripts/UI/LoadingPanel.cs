using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingPanel : MonoBehaviour
{
    public static LoadingPanel Instance { get; private set; }

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] Text progressText;

    private void Awake()
    {
        Instance = this;
    }

    public void Show()
    {
        progressText.text = "";

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void UpdateProgress(int x, int y)
    {
        float progress = (float) x / y * 100f;
        progressText.text = progress.ToString("F0") + "%";
    }
}
