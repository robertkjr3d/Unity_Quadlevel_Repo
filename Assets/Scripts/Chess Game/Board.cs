using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static BoardRepresentation;

[RequireComponent(typeof(SquareSelectorCreator))]
public class Board : MonoBehaviour
{
    public const int BOARD_SIZE_X = 4;
    public const int BOARD_SIZE_Y = 8;
    public const int BOARD_SIZE_Z = 4;

    [SerializeField] private Transform bottomLeftSquareTransform;
    [SerializeField] private AIController aiController;
    [SerializeField] private NotationPanel notationPanel;
    [SerializeField] private float squareSize;
    [SerializeField] private bool debugging;

    //public Piece[,,] Grid { get; private set; }
    public Piece[] Grid { get; private set; }

    private Vector3 bottomLeftSquarePosition;
    private Piece selectedPiece;
    public ChessGameController ChessController { get; private set; }

    private SquareSelectorCreator squareSelector;

    private void Awake()
    {
        bottomLeftSquarePosition = bottomLeftSquareTransform.position;
        squareSelector = GetComponent<SquareSelectorCreator>();
        CreateGrid();
    }

    public void SetDependencies(ChessGameController chessController)
    {
        this.ChessController = chessController;
    }

    private void CreateGrid()
    {
        //Grid = new Piece[BOARD_SIZE_X, BOARD_SIZE_Y, BOARD_SIZE_Z];
        Grid = new Piece[128];
    }

    public Vector3 CalculatePositionFromCoords(Vector3Int coords)
    {
        return bottomLeftSquarePosition + new Vector3(coords.x * squareSize, -coords.z * 10f, coords.y * squareSize);
    }

    private Vector3Int CalculateCoordsFromPosition(Vector3 inputPosition)
    {
        int x = Mathf.FloorToInt(transform.InverseTransformPoint(inputPosition).x / squareSize) + BOARD_SIZE_X / 1;
        int y = Mathf.FloorToInt(transform.InverseTransformPoint(inputPosition).z / squareSize) + BOARD_SIZE_Y / 2;
        int z = 0;

        RaycastHit hit;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, 50f, LayerMask.GetMask("RaycastPlain")))
        {
            BoardIndex boardIndex = hit.transform.gameObject.GetComponent<BoardIndex>();
            if (boardIndex)
            {
                z = boardIndex.GetIndex();
            }
        }

        return new Vector3Int(x, y, z);
    }

    public void OnSquareSelected(Vector3 inputPosition)
    {
        if (!ChessController.IsGameInProgress())
        {
            return;
        }

        Vector3Int coords = CalculateCoordsFromPosition(inputPosition);
        Piece piece = GetPieceOnSquare(coords);


        if (selectedPiece)
        {
            if (piece != null && selectedPiece == piece)
            {
                DeselectPiece(false);
                return;
            }
            else if (piece != null && selectedPiece != piece && ChessController.IsTeamTurnActive(piece.team))
            {
                SelectPiece(piece);
                return;
            }

            Move move = selectedPiece.CanMoveTo(coords);
            if (move.movedPiece != null)
            {
                OnSelectedPieceMoved(move, selectedPiece);
            }

        }
        else
        {
            if (piece != null && ChessController.IsTeamTurnActive(piece.team)) 
            { 
                SelectPiece(piece);
            }
        }
    }

    private void SelectPiece(Piece piece)
    {
        ChessController.RemoveMovesEnablingAttakOnPieceOfType<King>(piece);
        selectedPiece = piece;
        List<Vector3Int> selection = new List<Vector3Int>();

        foreach (Move m in selectedPiece.avaliableMoves)
        {
            selection.Add(m.newCoords);
        }
        Move m2 = new Move(selectedPiece, selectedPiece.occupiedSquare, selectedPiece.occupiedSquare, null);
        //TODO: Highlight Selected Square
        //Move m = selectedPiece.lastMove;
        //List<Move> moves = new List<Move>();
        List<Move> moves = selectedPiece.avaliableMoves;
        moves.Add(m2);
        //ShowSelectionSquares(moves);
        ShowSelectionSquares(selectedPiece.avaliableMoves, selectedPiece.occupiedSquare);
    }

    private void ShowSelectionSquares(List<Move> selection, Vector3Int selectedCoords)
    {
        Dictionary<Vector3, int> squaresData = new Dictionary<Vector3, int>();
        for (int i = 0; i < selection.Count; i++)
        {
            Vector3 position = CalculatePositionFromCoords(selection[i].newCoords);
            int captureMove = 0;
            if (selection[i].capturedPiece || selection[i].enPassantPiece)
                captureMove = 1;
            if (selectedCoords == selection[i].newCoords)
                captureMove = 2;

            if (!squaresData.ContainsKey(position))
                squaresData.Add(position, captureMove);
        }

        squareSelector.ShowSelection(squaresData);
    }

    private void DeselectPiece(bool inSearch)
    {
        selectedPiece = null;

        if (!inSearch)
        {
            squareSelector.ClearSelection();
        }
    }

    private void OnSelectedPieceMoved(Move move, Piece piece)
    {
        // Show Promotion Popup if promotion move is available
        if (IsPromotionMove(move, piece))
        {
            PromotionPopup.Instance.Show((type) =>
            {
                move.promotedPieceType = type;
                MakeMove(move, true, false);
            });

            return;
        }

        // Show Castling Popup if promotion move is available
        else if (!ChessController.IsCheck && move.movedPiece.pieceType == PieceType.King)
        {
            King king = (King)piece;
            foreach (Vector3Int castlePosition in king.KingsideCastlePositions)
            {
                if (move.newCoords == castlePosition)
                {
                    foreach (Move m in piece.avaliableMoves)
                    {
                        if (m.newCoords == move.newCoords && m.castlePiece)
                        {
                            CastlePopup.Instance.Show((shouldCastle) =>
                            {
                                if (shouldCastle)
                                {
                                    MakeMove(m, true, false);
                                }
                                else
                                {
                                    MakeMove(move, true, false);
                                }
                            });
                            
                            return;
                        }
                    }
                }
            }
        }

        MakeMove(move, true, false);
    }

    private bool IsPromotionMove(Move move, Piece piece)
    {
        if (move.movedPiece.pieceType == PieceType.Pawn)
        {
            int endOfBoardYCoord = piece.team == TeamColor.White ? Board.BOARD_SIZE_Y - 1 : 0;
            if (move.newCoords.y == endOfBoardYCoord)
            {

                return true;
            }
        }

        return false;
    }

    public Move MakeMove(Move move, bool changeActive, bool inSearch)
    {
        selectedPiece = move.movedPiece;

        if (move.capturedPiece)
        {
            TakePiece(move.capturedPiece, inSearch);
        }

        if (move.enPassantPiece)
        {
            TakePiece(move.enPassantPiece, inSearch);
        }

        UpdateBoardOnPieceMove(move.newCoords, move.oldCoords, move.movedPiece, null);
        Move moveAfter = selectedPiece.MovePiece(move, inSearch);
        
        if (move.castlePiece)
        {
            UpdateBoardOnPieceMove(move.castleNewPosition, move.castlePiece.occupiedSquare, move.castlePiece, null);
            Move castleMove = new Move(move.castlePiece, move.castlePosition, move.castleNewPosition, null);
            move.castlePiece.MovePiece(castleMove, inSearch);
        }
        
        //System.Diagnostics.Debug.WriteLine(moveAfter.movedPiece.ToString() + " Castle-z:" + moveAfter.castlePosition.z);
        DeselectPiece(inSearch);

        if (!inSearch)
        {
            List<string> currentMoves = convertToNotation(moveAfter);
            var currentMove = currentMoves.ElementAt(0);
            moveAfter.notation = currentMove;
            //ChessController.GameHistory.Push(moveAfter);
            ChessGameController.GameHistory.Push(moveAfter);

            squareSelector.HighlightLastMove(new List<Vector3>()
            {
                CalculatePositionFromCoords(move.newCoords),
                CalculatePositionFromCoords(move.oldCoords)
            });
        }

        EndTurn(inSearch, changeActive, moveAfter);

        return moveAfter;
    }

    public void UndoMove(Move move, bool endturn, bool inSearch)
    {
        move.ReverseMove();
        selectedPiece = move.movedPiece;

        if (move.capturedPiece)
        {
            move.capturedPiece.owner.UndoCapture(move.capturedPiece, inSearch);
        }

        if (move.enPassantPiece)
        {
            move.enPassantPiece.owner.UndoCapture(move.enPassantPiece, inSearch);
            Pawn p = (Pawn)move.enPassantPiece;
            p.enPassantCounter++;
            UpdateBoardOnPieceMove(move.enPassantPosition, move.enPassantPiece.occupiedSquare, move.enPassantPiece, null);
        }

        if (move.isPromotion)
        {
            move.movedPiece.pieceValue = PieceValues.PAWN_VALUE;
        }

        if (move.promotedPiece)
        {
            move.movedPiece.owner.UndoPromotion(move.promotedPiece);
            move.movedPiece.owner.UndoCapture(move.movedPiece, inSearch);
            Destroy(move.promotedPiece.gameObject);

            ChessController.TakeBackPromotedPiece();
        }

        // Reverse Castling
        if (move.castlePiece)
        {
            Move castleMove = new Move(move.castlePiece, move.castlePiece.occupiedSquare, move.castlePosition, null);
            UpdateBoardOnPieceMove(move.castlePosition, move.castlePiece.occupiedSquare, move.castlePiece, null);
            move.castlePiece.MovePiece(castleMove, inSearch);
            move.castlePiece.hasMoved = false;
        }

        UpdateBoardOnPieceMove(move.newCoords, move.oldCoords, move.movedPiece, move.capturedPiece);
        selectedPiece.MovePiece(move, inSearch);

        selectedPiece.hasMoved = move.hasMoved;

        DeselectPiece(inSearch);

        EndTurn(inSearch, endturn, move);
    }

    private void EndTurn(bool inSearch, bool changeActive, Move lastMove)
    {
        ChessController.EndTurn(inSearch, changeActive);
    }

    public void UpdateBoardOnPieceMove(Vector3Int newCoords, Vector3Int oldCoords, Piece newPiece, Piece oldPiece)
    {
        Grid[IndexFromCoord(oldCoords)] = oldPiece;
        Grid[IndexFromCoord(newCoords)] = newPiece;
        //Grid[oldCoords.x, oldCoords.y, oldCoords.z] = oldPiece;
        //Grid[newCoords.x, newCoords.y, newCoords.z] = newPiece;
    }

    public Piece GetPieceOnSquare(Vector3Int coords)
    {
        if (CheckIfCoordinatesAreOnBoard(coords)) 
        {
            return Grid[IndexFromCoord(coords)];
        }

        return null;
    }

    public Piece GetPieceOnSquare(int index)
    {
        Vector3Int v = CoordFromIndex(index);
        if (CheckIfCoordinatesAreOnBoard(v))
        {
            return Grid[IndexFromCoord(v.x, v.y, v.z)];
        }
        return null;
    }


    public bool CheckIfCoordinatesAreOnBoard(Vector3Int coords)
    {
        if (coords.x < 0 || coords.y < 0 || coords.z < 0 || coords.x >= BOARD_SIZE_X || coords.y >= BOARD_SIZE_Y || coords.z >= BOARD_SIZE_Z) 
        { 
            return false;
        }

        return true;
    }

    public bool CheckIfCoordinatesAreOnBoard(int x, int y, int z)
    {
        if (x < 0 || y < 0 || z < 0 || x >= BOARD_SIZE_X || y >= BOARD_SIZE_Y || z >= BOARD_SIZE_Z)
        {
            return false;
        }

        return true;
    }


    public bool HasPiece(Piece piece)
    {
        for (int i = 0; i < BOARD_SIZE_X; i++)
        {
            for (int j = 0; j < BOARD_SIZE_Y; j++)
            {
                for (int k = 0; k < BOARD_SIZE_Z; k++)
                {
                    if (Grid[IndexFromCoord(i, j, k)] == piece) 
                    { 
                        return true;
                    }
                }
            }
        }

        return false;
    }

    public void SetPieceOnBoard(Vector3Int coords, Piece piece)
    {
        //Vector3Int how = new Vector3Int(2, 1, 0);
        if (CheckIfCoordinatesAreOnBoard(coords)) 
            Grid[IndexFromCoord(coords)] = piece;
    }

    private Piece TryToTakeOppositePiece(Vector3Int coords, bool inSearch)
    {
        Piece piece = GetPieceOnSquare(coords);

        if (piece && !selectedPiece.IsFromSameTeam(piece))
        {
            TakePiece(piece, inSearch);
        }

        return piece;
    }

    private void TakePiece(Piece piece, bool inSearch)
    {
        if (piece)
        {
            //if (piece.occupiedSquare == kingVec)
            //{
            //    string t = "t";
            //}
            //if (piece.team == TeamColor.Black)
            //{
            //    if (piece.pieceType == PieceType.Knight)
            //    {
            //        System.Diagnostics.Debug.WriteLine(piece.team.ToString() + " " + piece.pieceType.ToString() + piece.occupiedSquare.x.ToString() + "," + piece.occupiedSquare.y.ToString() + "," + piece.occupiedSquare.z.ToString());
            //    }
            //}
            Grid[IndexFromCoord(piece.occupiedSquare)] = null;
            ChessController.OnPieceRemoved(piece, inSearch);
        }
    }


    public Piece PromotePiece(Piece piece, Type toType, bool inSearch)
    {
        Piece p = null;

        if (inSearch)
        {
            piece.pieceValue = PieceValues.QUEEN_VALUE;
            piece.pieceType = PieceType.Queen;
            //piece.owner.RemovePiece(piece, inSearch);
            //piece.owner.AddPiece(piece, inSearch);
        }
        else
        {
            TakePiece(piece, inSearch);

            if (ChessController.state == ChessGameController.GameState.Init)
            {
                p = ChessController.CreatePieceAndInitialize(piece.occupiedSquare, piece.team, toType, inSearch);
                p.hasMoved = true;
                return p;
            }

            p = ChessController.CreatePieceAndInitialize(piece.occupiedSquare, piece.team, toType, inSearch); // TODO THIS IS BAD
            p.hasMoved = true;
        }

        return p;
    }

    internal void OnGameRestarted()
    {
        selectedPiece = null;
        squareSelector.ClearSelection();
        CreateGrid();
    }

    #region Notation

    public List<string> convertToNotation(List<Move> moves)
    {
        List<string> notation = new List<string>();
        Vector3Int pos = new Vector3Int(-1, 0, 0);
        string notes;
        foreach (Move m in moves)
        {
            notes = "";
            int amount = 1;
            if (m.castlePosition != pos)
            {
                if (m.oldCoords.z != m.newCoords.z)
                {
                    amount = Math.Abs(m.oldCoords.z - m.newCoords.z);
                    notes += (m.oldCoords.z + 1).ToString();
                    notes += "O-O";
                    if (amount == 2)
                        notes += "-O";
                    notes += (m.newCoords.z + 1).ToString(); //board
                }
                else if (m.oldCoords.x != m.newCoords.x)
                {
                    amount = Math.Abs(m.oldCoords.x - m.newCoords.x);
                    notes += Convert.ToChar(m.oldCoords.x + 65).ToString().ToLower();
                    notes += "O-O";
                    if (amount == 2)
                        notes += "-O";
                    notes += Convert.ToChar(m.newCoords.x + 65).ToString().ToLower(); // Letter
                }
            }
            else
            {
                switch (m.movedPiece.pieceType)
                {
                    case PieceType.Bishop:
                        notes = "B";
                        break;
                    case PieceType.Knight:
                        notes = "N";
                        break;
                    case PieceType.King:
                        notes = "K";
                        break;
                    case PieceType.Queen:
                        notes = "Q";
                        break;
                    case PieceType.Rook:
                        notes = "R";
                        break;
                }
                if (m.capturedPiece && m.movedPiece.pieceType != PieceType.Pawn)
                    notes += "x";
                else if (m.enPassantPiece != null || (m.capturedPiece && m.movedPiece.pieceType == PieceType.Pawn))
                {
                    //find direction
                    if (m.oldCoords.z != m.newCoords.z)
                        notes += (m.oldCoords.z + 1).ToString();
                    else if (m.oldCoords.x != m.newCoords.x)
                        notes += Convert.ToChar(m.oldCoords.x + 65).ToString().ToLower();
                    notes += "x";
                }
                notes += (m.newCoords.z + 1).ToString(); //board
                notes += Convert.ToChar(m.newCoords.x + 65).ToString().ToLower(); // Letter
                notes += (m.newCoords.y + 1).ToString(); //rank
            }
            notation.Add(notes);
        }
        return notation;
    }

    //public List<nota> convertToNotation(List<Move> moves)
    //{
      //  List<nota> g = new List<nota>();
        //return g;
    //}

    public List<string> convertToNotation(List<Move> moves, bool sing)
    {
        List<string> notation = new List<string>();
        Vector3Int pos = new Vector3Int(-1, 0, 0);
        string notes;
        string direction;
        string oldCoordinates;
        foreach (Move m in moves)
        {
            //find direction
            direction = "";
            oldCoordinates = "";
            if (m.oldCoords.z != m.newCoords.z)
                direction = (m.oldCoords.z + 1).ToString();
            else if (m.oldCoords.x != m.newCoords.x)
                direction = Convert.ToChar(m.oldCoords.x + 65).ToString().ToLower();
            oldCoordinates += (m.oldCoords.z + 1).ToString(); //board
            oldCoordinates += Convert.ToChar(m.oldCoords.x + 65).ToString().ToLower(); // Letter
            oldCoordinates += (m.oldCoords.y + 1).ToString(); //rank
            notes = "";
            int amount = 1;
            if (m.castlePosition != pos)
            {
                if (m.oldCoords.z != m.newCoords.z)
                {
                    amount = Math.Abs(m.oldCoords.z - m.newCoords.z);
                    notes += (m.oldCoords.z + 1).ToString();
                    notes += "O-O";
                    if (amount == 2)
                        notes += "-O";
                    notes += (m.newCoords.z + 1).ToString(); //board
                }
                else if (m.oldCoords.x != m.newCoords.x)
                {
                    amount = Math.Abs(m.oldCoords.x - m.newCoords.x);
                    notes += Convert.ToChar(m.oldCoords.x + 65).ToString().ToLower();
                    notes += "O-O";
                    if (amount == 2)
                        notes += "-O";
                    notes += Convert.ToChar(m.newCoords.x + 65).ToString().ToLower(); // Letter
                }
            }
            else
            {
                //Also determine if there if there is two (of the same) pieces that can go to the same spot
                switch (m.movedPiece.pieceType)
                {
                    case PieceType.Bishop:
                        //How many bishops do they have?
                        int bishops = ChessController.ActivePlayer.Bishops.Count;
                        if (bishops > 1)
                        {  //Determine whether any of the other bishops can also go to that location
                            bool found = false;
                            foreach (Bishop bi in ChessController.ActivePlayer.Bishops)
                            {
                                if (bi.occupiedSquare != m.movedPiece.occupiedSquare && !found)
                                {
                                    if (bi.avaliableMoves != null)
                                    {
                                        foreach (Move am in bi.avaliableMoves)
                                            if (am.newCoords == m.newCoords)
                                            {
                                                notes += "(" + oldCoordinates + ")";
                                                found = true; //There could be 3 of them
                                            }
                                    }
                                }
                            }
                        }
                        notes += "B";
                        break;
                    case PieceType.Knight:
                        int knights = ChessController.ActivePlayer.Knights.Count;
                        if (knights > 1)
                        {  //Determine whether any of the other Knights can also go to that location
                            bool found = false;
                            foreach (Knight bi in ChessController.ActivePlayer.Knights)
                            {
                                if (bi.occupiedSquare != m.movedPiece.occupiedSquare && !found)
                                {
                                    if (bi.avaliableMoves != null)
                                    {
                                        foreach (Move am in bi.avaliableMoves)
                                            if (am.newCoords == m.newCoords)
                                            {
                                                notes += "(" + oldCoordinates + ")";
                                                found = true; //There could be 3 of them
                                            }
                                    }
                                }
                            }
                        }
                        notes += "N";
                        break;
                    case PieceType.King:
                        //So far there is only one variant being programmed so, no need to check how many Kings..
                        foreach (King bi in ChessController.ActivePlayer.Kings)
                        {
                            if (bi.occupiedSquare != m.movedPiece.occupiedSquare)
                            {
                                if (bi.avaliableMoves != null)
                                {
                                    foreach (Move am in bi.avaliableMoves)
                                        if (am.newCoords == m.newCoords)
                                            notes += "(" + oldCoordinates + ")";
                                }
                            }
                        }
                        notes += "K";
                        break;
                    case PieceType.Queen:
                        int queens = ChessController.ActivePlayer.Queens.Count;
                        if (queens > 1)
                        {  //Determine whether any of the other Queens can also go to that location
                            bool found = false;
                            foreach (Queen bi in ChessController.ActivePlayer.Queens)
                            {
                                if (bi.occupiedSquare != m.movedPiece.occupiedSquare && !found)
                                {
                                    if (bi.avaliableMoves != null)
                                    {
                                        foreach (Move am in bi.avaliableMoves)
                                            if (am.newCoords == m.newCoords)
                                            {
                                                notes += "(" + oldCoordinates + ")";
                                                found = true;
                                            }
                                    }
                                }
                            }
                        }
                        notes += "Q";
                        break;
                    case PieceType.Rook:
                        int rooks = ChessController.ActivePlayer.Rooks.Count;
                        if (rooks > 1)
                        {  //Determine whether any of the other Rooks can also go to that location
                            bool found = false;
                            foreach (Rook bi in ChessController.ActivePlayer.Rooks)
                            {
                                if (bi.occupiedSquare != m.movedPiece.occupiedSquare && !found)
                                {
                                    if (bi.avaliableMoves != null)
                                    {
                                        foreach (Move am in bi.avaliableMoves)
                                            if (am.newCoords == m.newCoords)
                                            {
                                                notes += "(" + oldCoordinates + ")";
                                                found = true; //There could be 3 of them
                                            }
                                    }
                                }
                            }
                        }
                        notes += "R";
                        break;
                }
                if (m.capturedPiece && m.movedPiece.pieceType != PieceType.Pawn)
                    notes += "x";
                else if (m.enPassantPiece != null || (m.capturedPiece && m.movedPiece.pieceType == PieceType.Pawn))
                {
                    //find direction
                    notes += direction;
                    notes += "x";
                }
                notes += (m.newCoords.z + 1).ToString(); //board
                notes += Convert.ToChar(m.newCoords.x + 65).ToString().ToLower(); // Letter
                notes += (m.newCoords.y + 1).ToString(); //rank
                if (m.isPromotion)
                {
                    notes += "=";
                    switch (m.promotedPiece.pieceType)
                    {
                        case PieceType.Bishop:
                            notes += "B";
                            break;
                        case PieceType.Knight:
                            notes += "N";
                            break;
                        case PieceType.Queen:
                            notes += "Q";
                            break;
                        case PieceType.Rook:
                            notes += "R";
                            break;
                    }
                }
            }
            notation.Add(notes);
        }
        return notation;
    }

    public List<string> convertToNotation(Move move)
    {
        List<Move> m = new List<Move>();
        m.Add(move);
        return convertToNotation(m, true);
    }

    #endregion
}
