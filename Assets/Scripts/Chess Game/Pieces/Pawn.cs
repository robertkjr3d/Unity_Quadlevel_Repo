using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Pawn : Piece
{
    Vector3Int direction;
    public int enPassantCounter;

    public Vector3Int[] takeDirections = new Vector3Int[]
    {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 0, -1),
            new Vector3Int(0, 0, 1),
    };

    public void CheckEnPassant()
    {
        if (enPassantCaptureAllowed)
        {
            enPassantCounter--;
            if (enPassantCounter == 0)
            {
                enPassantCaptureAllowed = false;
            }
        }
    }

    public override List<Move> SelectAvaliableSquares()
    {
        avaliableMoves.Clear();

        float range = hasMoved ? 1 : 2;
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
            else 
            { 
                break;
            }
        }

        for (int i = 0; i < takeDirections.Length; i++)
        {
            Vector3Int nextCoords = occupiedSquare + takeDirections[i] + direction;

            if (!board.CheckIfCoordinatesAreOnBoard(nextCoords)) 
            { 
                continue;
            }

            Piece piece = board.GetPieceOnSquare(nextCoords);

            Move move = new Move(this, occupiedSquare, nextCoords, piece);

            if (piece != null && !piece.IsFromSameTeam(this))
            {
                TryToAddMove(move);
                continue;
            }

            Piece enPassantPiece = board.GetPieceOnSquare(nextCoords - direction);
            if (enPassantPiece != null && !enPassantPiece.IsFromSameTeam(this) && enPassantPiece.pieceType == PieceType.Pawn)
            {
                if (enPassantPiece.enPassantCaptureAllowed) 
                {
                    move.enPassantPiece = enPassantPiece;
                    move.enPassantPieceId = enPassantPiece.id;
                    move.enPassantPosition = enPassantPiece.occupiedSquare;

                    TryToAddMove(move);
                }
            }
            
        }
        return avaliableMoves;
    }

    public override void SetData(Vector3Int coords, TeamColor team, Board board, ChessPlayer player, int pieceId)
    {
        base.SetData(coords, team, board, player, pieceId);
        direction = team == TeamColor.White ? Vector3Int.up : Vector3Int.down;
    }

    public override Move MovePiece(Move move, bool inSearch)
    {
        bool isPromotion = true;
        Move newMove = base.MovePiece(move, inSearch);

        if (Vector3Int.Distance(move.newCoords, move.oldCoords) == 2)
        {
            enPassantCaptureAllowed = true;
            enPassantCounter = 2;
        }

        if (CheckPromotion())
        {
            newMove.isPromotion = isPromotion;
            if (isPromotion)
            {
                Type promoteToType = typeof(Queen);

                switch (move.promotedPieceType)
                {
                    case PieceType.Bishop:
                        promoteToType = typeof(Bishop);
                        break;
                    case PieceType.Knight:
                        promoteToType = typeof(Knight);
                        break;
                    case PieceType.Rook:
                        promoteToType = typeof(Rook);
                        break;
                    case PieceType.Queen:
                        promoteToType = typeof(Queen);
                        break;
                    
                    // Unsupported types
                    case PieceType.Pawn:
                    case PieceType.King:
                    default:
                        break;
                }

                Piece promotedPiece = PromotePiece(promoteToType, inSearch);
                if (promotedPiece)
                {
                    newMove.promotedPiece = promotedPiece;
                }
            }
            /*
            if (!inSearch)
            { 
                
                if ((ChessGameController.gameType == ChessGameController.GameType.Solo) || ((ChessGameController.gameType == ChessGameController.GameType.Ai) && 
                    (newMove.promotedPiece.team == TeamColor.White)) || ((ChessGameController.gameType == ChessGameController.GameType.AiWhite) && (newMove.promotedPiece.team == TeamColor.Black)))
                {
                    GameManagerStatic.promotion.Show();
                    isPromotion = false;
                }
                
            }
            */
        }

        lastPawnMove = move;
        return newMove;
    }

    public Move lastPawnMove;
    public bool CheckPromotion()
    {
        int endOfBoardYCoord = team == TeamColor.White ? Board.BOARD_SIZE_Y - 1 : 0;
        if (occupiedSquare.y == endOfBoardYCoord)
        {
            return true;
        }

        return false;
    }

    public override Piece PromotePiece(Type type, bool inSearch)
    {
        return board.PromotePiece(this, type, inSearch);
    }

    public List<Vector3Int> AttackableSquares()
    {
        List<Vector3Int> attackableSquares = new List<Vector3Int>();
        foreach(var dir in takeDirections)
        {
            // En Passant
            Vector3Int attackSquare = occupiedSquare + dir;
            if (board.CheckIfCoordinatesAreOnBoard(attackSquare))
            {
                Piece pieceOnSquare = board.GetPieceOnSquare(attackSquare);
                if (pieceOnSquare && pieceOnSquare.pieceType == PieceType.Pawn)
                {
                    Pawn pawn = (Pawn)pieceOnSquare;
                    if (pawn.enPassantCaptureAllowed)
                    {
                        attackableSquares.Add(attackSquare);
                    }
                }
            }

            // Normal Capture
            attackSquare += direction;
            if (board.CheckIfCoordinatesAreOnBoard(attackSquare))
            {
                Piece pieceOnSquare = board.GetPieceOnSquare(attackSquare);
                if (!pieceOnSquare) 
                { 
                    attackableSquares.Add(attackSquare);
                }
                else if (pieceOnSquare && !pieceOnSquare.IsFromSameTeam(this))
                {
                    attackableSquares.Add(attackSquare);
                }
            }
        }

        return attackableSquares;
        
    }
}
