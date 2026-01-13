using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PromotionPanel : MonoBehaviour
{
    //public static PromotionPanel Instance { get; private set; }

    [SerializeField] ChessGameController chessGameController;
    [SerializeField] CanvasGroup canvasGroup;
    public GameObject Panel;

    //[SerializeField] PieceType promotion = PieceType.Queen;
    public PieceType promotiontype = PieceType.Queen;
    public bool selected = false;

    //private void Awake()
    //{
      //  Instance = this;
    //}

    // Start is called before the first frame update
    // This script will simply instantiate the Prefab when the game starts.
    void Start()
    {
        // Instantiate at position (0, 0, 0) and zero rotation.
        //Instantiate(Panel, new Vector3(0, 0, 0), Quaternion.identity);
        GameManagerStatic.promotion = this;
    }

    // Update is called once per frame
    //void Update()
    //{
    //}

    public void Show()
    {
        Panel.gameObject.SetActive(true);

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
        selected = true;

        //We need to change the already moved-piece
        Move m = ChessGameController.GameHistory.Pop();
        Piece piece = chessGameController.Board.GetPieceOnSquare(m.newCoords);

        chessGameController.OnPieceRemoved(piece, false);
        
        Piece p = null;
        if (promotiontype == PieceType.Knight)
            p = chessGameController.CreatePieceAndInitialize(piece.occupiedSquare, piece.team, typeof(Knight), false);
        else if (promotiontype == PieceType.Rook)
            p = chessGameController.CreatePieceAndInitialize(piece.occupiedSquare, piece.team, typeof(Rook), false);
        else if (promotiontype == PieceType.Bishop)
            p = chessGameController.CreatePieceAndInitialize(piece.occupiedSquare, piece.team, typeof(Bishop), false);
        else
            p = chessGameController.CreatePieceAndInitialize(piece.occupiedSquare, piece.team, typeof(Queen), false);
        p.hasMoved = true;
        
        m.promotedPiece = p;
        chessGameController.ChangeActiveTeam();
        chessGameController.CheckIfGameIsFinished(false);
        chessGameController.ChangeActiveTeam();
        ChessGameController.GameHistory.Push(m);
        chessGameController.LikeEndTurn();
    }

    public void Knight()
    {
        promotiontype = PieceType.Knight;
        Hide();
    }

    public void Rook()
    {
        promotiontype = PieceType.Rook;
        Hide();
    }

    public void Bishop()
    {
        promotiontype = PieceType.Bishop;
        Hide();
    }

    public void Queen()
    {
        promotiontype = PieceType.Queen;
        Hide();
    }
}

public static class GameManagerStatic
{
    public static PromotionPanel promotion;
}