using System.Linq;
using System.Text;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class moves : MonoBehaviour
{
    [SerializeField] ChessGameController chessGameController;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] InputField inputField;

    public GameObject Panel;
    public GameObject TextField;
    public GameObject scrollBar;

    public void Show()
    {
        StringBuilder noting = new StringBuilder();
        string ending = "";
        Panel.gameObject.SetActive(true);
        List<Move> hist = ChessGameController.GameHistory.ToList();
        bool even = true;
        int i;
        int j = 1;
        if (hist.Count % 2 == 0)
            even = false;
        noting.Append(j.ToString() + ": ");
        for (i = hist.Count - 1; i > -1; i -= 1)
        {
            noting.Append(ending);
            ending = "";
            noting.Append(hist.ElementAt(i).notation);
            if ((even && i % 2 == 0) || (!even && i % 2 != 0))
                noting.Append(" --- ");
            else
            {
                ending = "\r\n";
                j++;
                ending += j.ToString() + ": ";
            }
        }
        noting.Append("\r\n");

        //TextField.GetComponent<Text>().text = noting.ToString();
        
        scrollBar.GetComponent<Scrollbar>().value = 1;

        inputField.gameObject.SetActive(false);
        inputField.text = noting.ToString();
        inputField.gameObject.SetActive(true);
        
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        Panel.gameObject.SetActive(false);
        Time.timeScale = 1f;
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
