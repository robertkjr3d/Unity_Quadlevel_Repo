using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class NotationPanel : MonoBehaviour
{
    public static NotationPanel Instance { get; private set; }

    [SerializeField] int notationsOnScreen = 5;
    [SerializeField] ChessGameController chessGameController;
    
    public GameObject whiteTextField;
    public GameObject blackTextField;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            UpdateNotation();
        }
    }

    public void UpdateNotation()
    {
        StringBuilder whiteStrings = new StringBuilder();
        StringBuilder blackStrings = new StringBuilder();

        List<Move> gameHistory = ChessGameController.GameHistory.ToList();
        gameHistory.Reverse();

        bool firstMove = true;

        for (int i = Mathf.Max(0, gameHistory.Count - notationsOnScreen * 2); i < gameHistory.Count; ++i)
        {
            Move move = gameHistory[i];

            if (move.movedPiece.team == TeamColor.White)
            {
                whiteStrings.Append(move.notation + "\r\n");
            }
            else
            {
                if (firstMove)
                {
                    // Skip first move if black
                    continue;
                }

                blackStrings.Append(move.notation + "\r\n");
            }

            firstMove = false;
        }

        whiteTextField.GetComponent<Text>().text = whiteStrings.ToString();
        blackTextField.GetComponent<Text>().text = blackStrings.ToString();
    }
}
