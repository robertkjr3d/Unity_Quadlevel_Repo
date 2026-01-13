using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using static BoardRepresentation;
using UnityEngine;

[System.Serializable]
public class ChessPlayer
{
	public TeamColor team { get; set; }
	public Board board { get; set; }
	public HashSet<Piece> activePieces { get; private set; }

	public ChessPlayer opponent;

	public HashSet<Piece> Pawns { get; private set; }
	public HashSet<Piece> Rooks { get; private set; }
	public HashSet<Piece> Knights { get; private set; }
	public HashSet<Piece> Bishops { get; private set; }
	public HashSet<Piece> Queens { get; private set; }
	public HashSet<Piece> Kings { get; private set; }

	public HashSet<Vector3Int> PawnAttackMap { get; private set; }

	public ChessPlayer(TeamColor team, Board board)
	{
		activePieces = new HashSet<Piece>();

		Pawns = new HashSet<Piece>();
		Rooks = new HashSet<Piece>();
		Knights = new HashSet<Piece>();
		Bishops = new HashSet<Piece>();
		Queens = new HashSet<Piece>();
		Kings = new HashSet<Piece>();

		PawnAttackMap = new HashSet<Vector3Int>();

		this.board = board;
		this.team = team;
	}

	public void AddPiece(Piece piece, bool inSearch)
	{
		activePieces.Add(piece);
		piece.SetActive(true, inSearch);

		if (!inSearch)
		{
			if (piece.pieceType == PieceType.Pawn)
			{
				Pawns.Add(piece);
			}
			else if (piece.pieceType == PieceType.Rook)
			{
				Rooks.Add(piece);
			}
			else if (piece.pieceType == PieceType.Knight)
			{
				Knights.Add(piece);
			}
			else if (piece.pieceType == PieceType.Bishop)
			{
				Bishops.Add(piece);
			}
			else if (piece.pieceType == PieceType.Queen)
			{
				Queens.Add(piece);
			}
			else if (piece.pieceType == PieceType.King)
			{
				Kings.Add(piece);
			}
		}
	}

	public void UndoCapture(Piece piece, bool inSearch)
	{
		piece.owner.AddPiece(piece, inSearch);
		//piece.SetActive(true, inSearch);
	}

	public void UndoPromotion(Piece piece)
	{
		if (activePieces.Contains(piece))
		{
			activePieces.Remove(piece);
		}
	}

	public void RemovePiece(Piece piece, bool inSearch)
	{
		piece.SetActive(false, inSearch);

		if (!inSearch)
		{
			if (piece.pieceType == PieceType.Pawn)
			{
				Pawns.Remove(piece);
			}
			else if (piece.pieceType == PieceType.Rook)
			{
				Rooks.Remove(piece);
			}
			else if (piece.pieceType == PieceType.Knight)
			{
				Knights.Remove(piece);
			}
			else if (piece.pieceType == PieceType.Bishop)
			{
				Bishops.Remove(piece);
			}
			else if (piece.pieceType == PieceType.Queen)
			{
				Queens.Remove(piece);
			}
			else if (piece.pieceType == PieceType.King)
			{
				Kings.Remove(piece);
			}

			activePieces.Remove(piece);
		}

	}

	public void GenerateAllPossibleMoves()
	{
		foreach (var piece in activePieces)
		{
			if (board.HasPiece(piece))
			{
				if (piece.IsActive)
				{
    			    piece.SelectAvaliableSquares();
				}
				else
				{
					piece.ClearMoveList();
				}
			}
		}
	}

	public void GeneratePawnAttackMap()
	{
		PawnAttackMap.Clear();

		foreach (Pawn p in Pawns)
		{
			if (p.IsActive)
			{
				foreach(var v in p.AttackableSquares())
                {
					PawnAttackMap.Add(v);
				}
			}
		}
	}

	public int GetActivePawns()
	{
		int pawns = 0;

		foreach (Piece p in Pawns)
		{
			if (p.IsActive)
			{
				pawns++;
			}
		}

		return pawns;
	}

	public Piece[] GetPieceAtackingOppositePiceOfType<T>() where T : Piece
	{
		return activePieces.Where(p => p.IsAttackingPieceOfType<T>()).ToArray();
	}

	public void CheckEnPassant()
	{
		foreach (Pawn p in Pawns)
		{
			p.CheckEnPassant();
		}
	}

	public Piece[] GetPiecesOfType<T>() where T : Piece
	{
		return activePieces.Where(p => p is T).ToArray();
	}

	public void RemoveIllegalMoves(Piece p)
	{
		RemoveMovesEnablingAttakOnPieceOfType<King>(opponent, p);
	}

	public void RemoveMovesEnablingAttakOnPieceOfType<T>(ChessPlayer opponent, Piece selectedPiece) where T : Piece
	{
        List<Move> coordsToRemove = new List<Move>();

		coordsToRemove.Clear();

		foreach (var coords in selectedPiece.avaliableMoves) 
		{
            if (board.ChessController.IsCheck && coords.castlePiece)
            {
				coordsToRemove.Add(coords);
			}

			Piece pieceOnCoords = board.GetPieceOnSquare(coords.newCoords);
			board.UpdateBoardOnPieceMove(coords.newCoords, selectedPiece.occupiedSquare, selectedPiece, null);
			opponent.GenerateAllPossibleMoves();

			if (opponent.CheckIfIsAttacigPiece<T>())
			{
				coordsToRemove.Add(coords);
			}

			board.UpdateBoardOnPieceMove(selectedPiece.occupiedSquare, coords.newCoords, selectedPiece, pieceOnCoords);
		}

		foreach (var coords in coordsToRemove)
		{
			selectedPiece.avaliableMoves.Remove(coords);
		}

        //Check if queenside castle spots are actually legal: // Added by Robert 11/11/2021 Might be a a better way 
        if (selectedPiece.pieceType == PieceType.King)
        {
            int y = (selectedPiece.team == TeamColor.White) ? 0 : 7;
            bool foundxcastlemove = false;
            bool foundxnormalmove = false;
            bool foundzcastlemove = false;
            bool foundznormalmove = false;
            Move queenxcastle = new Move();
            Move queenzcastle = new Move();
            foreach (var coords in selectedPiece.avaliableMoves)
            {
                if (coords.newCoords.y == y)
                {
                    string square = "";
                    if (Math.Abs(coords.newCoords.x - coords.oldCoords.x) > 1)
                    {
                        foundxcastlemove = true;
                        queenxcastle = coords;
                    }
                    else
                        square = SquareNameFromCoordinate(coords.newCoords);
                    if ((coords.newCoords.x == 1 && coords.oldCoords.x == 2 && coords.oldCoords.z == 2) || (coords.newCoords.x == 2 && coords.oldCoords.x == 1 && coords.oldCoords.z == 1))
                    {
                        foundxnormalmove = true;
                    }
                    if (Math.Abs(coords.newCoords.z - coords.oldCoords.z) > 1)
                    {
                        foundzcastlemove = true;
                        queenzcastle = coords;
                    }
                    if ((coords.newCoords.z == 1 && coords.oldCoords.z == 2 && coords.oldCoords.x == 2) || (coords.newCoords.z == 2 && coords.oldCoords.z == 1 && coords.oldCoords.x == 1))
                    {
                        foundznormalmove = true;
                    }
                }
            }
            if (foundxcastlemove) //If castle is possible, we must be able to move to the normal spot
                if (!foundxnormalmove)
                    selectedPiece.avaliableMoves.Remove(queenxcastle);
            if (foundzcastlemove)
                if (!foundznormalmove)
                    selectedPiece.avaliableMoves.Remove(queenzcastle);
        }
    }

	internal bool CheckIfIsAttacigPiece<T>() where T : Piece
	{
		foreach (var piece in activePieces)
		{
			if (board.HasPiece(piece) && piece.IsAttackingPieceOfType<T>())
				return true;
		}
		return false;
	}

	public bool CanHidePieceFromAttack<T>(ChessPlayer opponent) where T : Piece
	{
		foreach (var piece in activePieces)
		{
			if (!piece.IsActive)
            {
				continue;
            }

			foreach (var coords in piece.avaliableMoves)
			{
				// THIS NEEDS TO BE FIXED -- not sure why this comment was left by the Indian guy (Robert 11/10/2021)
                // may have figured out as of 12/13/2021
				Piece pieceOnCoords = board.GetPieceOnSquare(coords.newCoords);
				board.UpdateBoardOnPieceMove(coords.newCoords, piece.occupiedSquare, piece, null);
				opponent.GenerateAllPossibleMoves();
				if (!opponent.CheckIfIsAttacigPiece<T>())
				{
					board.UpdateBoardOnPieceMove(piece.occupiedSquare, coords.newCoords, piece, pieceOnCoords);
					return true;
				}
				board.UpdateBoardOnPieceMove(piece.occupiedSquare, coords.newCoords, piece, pieceOnCoords);
			}
		}
		return false;
	}

	internal void OnGameRestarted()
	{
		activePieces.Clear();
	}

}