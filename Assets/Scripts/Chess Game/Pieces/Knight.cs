using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knight : Piece
{
	Vector3Int[] offsets = new Vector3Int[]
	{
		new Vector3Int(2, 1, 0),
		new Vector3Int(2, -1, 0),
		new Vector3Int(1, 2, 0),
		new Vector3Int(1, -2, 0),
		new Vector3Int(-2, 1, 0),
		new Vector3Int(-2, -1, 0),
		new Vector3Int(-1, 2, 0),
		new Vector3Int(-1, -2, 0),

		new Vector3Int(0, 2, -1),
		new Vector3Int(0, 2, 1),		
		new Vector3Int(0, -2, -1),
		new Vector3Int(0, -2, 1),
		new Vector3Int(0, -1, -2),
		new Vector3Int(0, -1, 2),       
		new Vector3Int(0, 1, -2),
		new Vector3Int(0, 1, 2),
	};

	public override List<Move> SelectAvaliableSquares()
	{
		avaliableMoves.Clear();

		for (int i = 0; i < offsets.Length; i++)
		{
			Vector3Int nextCoords = occupiedSquare + offsets[i];

			if (!board.CheckIfCoordinatesAreOnBoard(nextCoords))
			{
				continue;
			}

			Piece piece = board.GetPieceOnSquare(nextCoords);

			Move move = new Move(this, occupiedSquare, nextCoords, piece);

			if (piece == null || !piece.IsFromSameTeam(this)) 
			{ 
				TryToAddMove(move);
			}
		}
		return avaliableMoves;
	}
}
