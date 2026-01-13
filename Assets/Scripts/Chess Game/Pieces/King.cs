using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class King : Piece
{
    Vector3Int[] directions = new Vector3Int[]
    {
        new Vector3Int(-1, 1, 0),
        new Vector3Int(0, 1, 0),
        new Vector3Int(1, 1, 0),
        new Vector3Int(-1, 0, 0),
        new Vector3Int(1, 0, 0),
        new Vector3Int(-1, -1, 0),
        new Vector3Int(0, -1, 0),
        new Vector3Int(1, -1, 0),

        new Vector3Int(0, -1, -1),
        new Vector3Int(0, 0, -1),
        new Vector3Int(0, 1, -1),
        new Vector3Int(0, -1, 1),
        new Vector3Int(0, 0, 1),
        new Vector3Int(0, 1, 1)
    };

    private Piece leftTopRook;
    private Piece leftBottomRook;
    private Piece rightTopRook;
    private Piece rightBottomRook;

    private Vector3Int kingside2LeftCastlingMove;
    public Vector3Int kingside2UpCastlingMove;
    private Vector3Int kingside3RightCastlingMove;
    private Vector3Int kingside3DownCastlingMove;

    private Vector3Int queenside2RightCastlingMove;
    private Vector3Int queenside2DownCastlingMove;
    private Vector3Int queenside3LeftCastlingMove;
    private Vector3Int queenside3UpCastlingMove;

    public List<Vector3Int> KingsideCastlePositions => new List<Vector3Int>()
    {
        kingside2LeftCastlingMove,
        kingside2UpCastlingMove,
        kingside3RightCastlingMove,
        kingside3DownCastlingMove
    };

    public override List<Move> SelectAvaliableSquares()
    {
        avaliableMoves.Clear();
        AssignStandardMoves();
        AssignCastlingMoves();

        return avaliableMoves;
    }

    private void AssignCastlingMoves()
    {
        kingside2LeftCastlingMove = new Vector3Int(-99, -99, -99);
        kingside2UpCastlingMove = new Vector3Int(-99, -99, -99);
        kingside3RightCastlingMove = new Vector3Int(-99, -99, -99);
        kingside3DownCastlingMove = new Vector3Int(-99, -99, -99);

        queenside2RightCastlingMove = new Vector3Int(-99, -99, -99);
        queenside2DownCastlingMove = new Vector3Int(-99, -99, -99);
        queenside3LeftCastlingMove = new Vector3Int(-99, -99, -99);
        queenside3UpCastlingMove = new Vector3Int(-99, -99, -99);

        if (hasMoved)
        {
            return;
        }

        if (board.ChessController.IsCheck)
        {
            return;
        }

        if (!hasMoved)
        {
            // Kingside 2nd Level
            if (!GetPieceInDirection<Piece>(team, new Vector3Int(-1, 0, 0), true) &&
                !GetPieceInDirection<Piece>(team, new Vector3Int(0, 0, -1), true))
            {
                leftTopRook = GetPieceAtPosition<Rook>(team, new Vector3Int(-1, 0, -1), true);
                if (leftTopRook && !leftTopRook.hasMoved)
                {
                    kingside2LeftCastlingMove = occupiedSquare + Vector3Int.left * 1;
                    Move move = new Move(this, occupiedSquare, kingside2LeftCastlingMove, null);
                    move.castlePiece = leftTopRook;
                    move.castlePieceId = move.castlePiece.id;

                    move.castlePosition = leftTopRook.occupiedSquare;
                    move.castleNewPosition = kingside2LeftCastlingMove + Vector3Int.right;

                    avaliableMoves.Add(move);
                }

                if (leftTopRook && !leftTopRook.hasMoved)
                {
                    kingside2UpCastlingMove = occupiedSquare + Vector3Int.back * 1;
                    Move move = new Move(this, occupiedSquare, kingside2UpCastlingMove, null);
                    move.castlePiece = leftTopRook;
                    move.castlePieceId = move.castlePiece.id;

                    move.castlePosition = leftTopRook.occupiedSquare;
                    move.castleNewPosition = kingside2UpCastlingMove + Vector3Int.forward;
                    
                    avaliableMoves.Add(move);
                }
            }

            // Kingside 3rd Level
            if (!GetPieceInDirection<Piece>(team, new Vector3Int(1, 0, 0), true) &&
                !GetPieceInDirection<Piece>(team, new Vector3Int(0, 0, 1), true))
            {
                rightBottomRook = GetPieceAtPosition<Rook>(team, new Vector3Int(1, 0, 1), true);
                if (rightBottomRook && !rightBottomRook.hasMoved)
                {
                    kingside3RightCastlingMove = occupiedSquare + Vector3Int.right * 1;
                    Move move = new Move(this, occupiedSquare, kingside3RightCastlingMove, null);
                    move.castlePiece = rightBottomRook;
                    move.castlePieceId = move.castlePiece.id;

                    move.castlePosition = rightBottomRook.occupiedSquare;
                    move.castleNewPosition = kingside3RightCastlingMove + Vector3Int.left;

                    avaliableMoves.Add(move);
                }

                if (rightBottomRook && !rightBottomRook.hasMoved)
                {
                    kingside3DownCastlingMove = occupiedSquare + Vector3Int.forward * 1;
                    Move move = new Move(this, occupiedSquare, kingside3DownCastlingMove, null);
                    move.castlePiece = rightBottomRook;
                    move.castlePieceId = move.castlePiece.id;
                    
                    move.castlePosition = rightBottomRook.occupiedSquare;
                    move.castleNewPosition = kingside3DownCastlingMove + Vector3Int.back;
                    
                    avaliableMoves.Add(move);
                }
            }

            // Queenside 2nd Level
            if (occupiedSquare.z == 1)
            {
                rightTopRook = GetPieceAtPosition<Rook>(team, new Vector3Int(2, 0, -1), true);
                {
                    if (rightTopRook && !rightTopRook.hasMoved)
                    {
                        if (!GetPieceInDirection<Piece>(team, new Vector3Int(1, 0, 0), true) &&
                            !GetPieceAtPosition<Piece>(team, new Vector3Int(1, 0, -1), true))
                        {
                            
                            queenside2RightCastlingMove = occupiedSquare + Vector3Int.right * 2;
                            Move move = new Move(this, occupiedSquare, queenside2RightCastlingMove, null);
                            move.castlePiece = rightTopRook;
                            move.castlePieceId = move.castlePiece.id;

                            move.castlePosition = rightTopRook.occupiedSquare;
                            move.castleNewPosition = queenside2RightCastlingMove + Vector3Int.left;
                            avaliableMoves.Add(move);
                        }
                    }
                }

                leftBottomRook = GetPieceAtPosition<Rook>(team, new Vector3Int(-1, 0, 2), true);
                if (leftBottomRook && !leftBottomRook.hasMoved)
                {
                    if (!GetPieceInDirection<Piece>(team, new Vector3Int(-1, 0, 1), true) &&
                        !GetPieceInDirection<Piece>(team, new Vector3Int(0, 0, 1), true))
                    {
                        queenside2DownCastlingMove = occupiedSquare + Vector3Int.forward * 2;
                        Move move = new Move(this, occupiedSquare, queenside2DownCastlingMove, null);
                        move.castlePiece = leftBottomRook;
                        move.castlePieceId = move.castlePiece.id;
                        
                        move.castlePosition = leftBottomRook.occupiedSquare;
                        move.castleNewPosition = queenside2DownCastlingMove + Vector3Int.back;

                        avaliableMoves.Add(move);
                    }
                }
            }
            else
            {
                // Queenside White 3rd Level
                leftBottomRook = GetPieceAtPosition<Rook>(team, new Vector3Int(-2, 0, 1), true);
                if (leftBottomRook && !leftBottomRook.hasMoved)
                {
                    if (!GetPieceInDirection<Piece>(team, new Vector3Int(-1, 0, 0), true) &&
                        !GetPieceAtPosition<Piece>(team, new Vector3Int(-1, 0, 1), true))
                    {
                        queenside3LeftCastlingMove = occupiedSquare + Vector3Int.left * 2;
                        Move move = new Move(this, occupiedSquare, queenside3LeftCastlingMove, null);
                        move.castlePiece = leftBottomRook;
                        move.castlePieceId = move.castlePiece.id;

                        move.castlePosition = leftBottomRook.occupiedSquare;
                        move.castleNewPosition = queenside3LeftCastlingMove + Vector3Int.right;
                        
                        avaliableMoves.Add(move);
                    }
                }
                rightTopRook = GetPieceAtPosition<Rook>(team, new Vector3Int(1, 0, -2), true);
                if (rightTopRook && !rightTopRook.hasMoved)
                {
                    if (!GetPieceInDirection<Piece>(team, new Vector3Int(0, 0, -1), true) &&
                        !GetPieceAtPosition<Piece>(team, new Vector3Int(1, 0, -1), true))
                    {
                        queenside3UpCastlingMove = occupiedSquare + Vector3Int.back * 2;
                        Move move = new Move(this, occupiedSquare, queenside3UpCastlingMove, null);
                        move.castlePiece = rightTopRook;
                        move.castlePieceId = move.castlePiece.id;

                        move.castlePosition = rightTopRook.occupiedSquare;
                        move.castleNewPosition = queenside3UpCastlingMove + Vector3Int.forward;
                        
                        avaliableMoves.Add(move);
                    }
                }
            }
        }
    }

    private Piece GetPieceInDirection<T>(TeamColor team, Vector3Int direction, bool castleMove)
    {
        for (int i = 1; i <= Board.BOARD_SIZE_X; i++)
        {
            Vector3Int nextCoords = occupiedSquare + direction * i;
            Piece piece = board.GetPieceOnSquare(nextCoords);
            if (!board.CheckIfCoordinatesAreOnBoard(nextCoords))
                return null;
            if (piece != null)
            {
                if (castleMove)
                    return piece;
                else if (piece.team != team || !(piece is T))
                    return null;
                else if (piece.team == team && piece is T)
                    return piece;
            }
        }
        return null;
    }

    private Piece GetPieceAtPosition<T>(TeamColor team, Vector3Int targetPosition, bool castleMove)
    {

        Vector3Int nextCoords = occupiedSquare + targetPosition;
        Piece piece = board.GetPieceOnSquare(nextCoords);

        if (!board.CheckIfCoordinatesAreOnBoard(nextCoords))
            return null;
        if (piece != null)
        {
           // if (castleMove)
            //    return piece;
            if (piece.team != team || !(piece is T))
                return null;
            else if (piece.team == team && piece is T)
                return piece;

        }
        return null;
    }

    private void AssignStandardMoves()
    {
        float range = 1;
        foreach (var direction in directions)
        {
            for (int i = 1; i <= range; i++)
            {
                Vector3Int nextCoords = occupiedSquare + direction * i;

                if (!board.CheckIfCoordinatesAreOnBoard(nextCoords))
                {
                    break;
                }

                Piece piece = board.GetPieceOnSquare(nextCoords);

                Move move = new Move(this, occupiedSquare, nextCoords, piece);

                if (piece == null)
                {
                    TryToAddMove(move);
                }
                else if (!piece.IsFromSameTeam(this))
                {
                    TryToAddMove(move);
                    break;
                }
                else if (piece.IsFromSameTeam(this))
                    break;
            }
        }
    }

    public override Move MovePiece(Move move, bool inSearch)
    {
        Move m = base.MovePiece(move, inSearch);

        if (board.ChessController.IsCheck)
        {
            return m;
        }

        lastMove = m;
        return m;
    }

}
