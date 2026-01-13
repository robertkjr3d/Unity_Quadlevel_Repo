using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bishop : Piece
{
    private Vector3Int[] directions = new Vector3Int[]
    {
        new Vector3Int(1, 1, 0),
        new Vector3Int(1, -1, 0),
        new Vector3Int(-1, 1, 0),
        new Vector3Int(-1,- 1, 0),
        new Vector3Int(0, -1, 1),
        new Vector3Int(0, 1, 1),        
        new Vector3Int(0, -1, -1),
        new Vector3Int(0, 1, -1)
    };
    public override List<Move> SelectAvaliableSquares()
    {
        avaliableMoves.Clear();
        float range = Board.BOARD_SIZE_Y;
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
                { 
                    break;
                }
            }
        }

        return avaliableMoves;
    }
}
