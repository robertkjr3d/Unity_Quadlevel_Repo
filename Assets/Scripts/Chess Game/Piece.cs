using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using static BoardRepresentation;
using UnityEngine;

[RequireComponent(typeof(MaterialSetter))]
[RequireComponent(typeof(IObjectTweener))]
public abstract class Piece : MonoBehaviour
{
	public int id;
	public Move lastMove;

	[SerializeField] private MaterialSetter materialSetter;

	public bool enPassantCaptureAllowed;

	public PieceType pieceType;

	public ChessPlayer owner;

	public int pieceValue;
	public bool IsActive { get; private set; }

	public Board board { protected get; set; }
	public Vector3Int occupiedSquare { get; set; }
    public int squareIndex { get; set; }
    public TeamColor team { get; set; }
	public bool hasMoved; //{ get; set; }

	public List<Move> avaliableMoves;

	private IObjectTweener tweener;

	public abstract List<Move> SelectAvaliableSquares();

	public void ClearMoveList()
	{ 
		if (avaliableMoves.Count > 0)
			avaliableMoves.Clear();
    }

	public void SetActive(bool active, bool inSearch)
    {
		IsActive = active;

		if (!inSearch) 
		{ 
			gameObject.SetActive(active);
		}

		if (active)
        {
			SelectAvaliableSquares();
		}
		else
        {
			ClearMoveList();
		}
    }

	private void Awake()
	{
		avaliableMoves = new List<Move>();
		tweener = GetComponent<IObjectTweener>();
		materialSetter = GetComponent<MaterialSetter>();
		IsActive = true;
		hasMoved = false;
	}

	public void SetMaterial(Material selectedMaterial)
	{
		materialSetter.SetSingleMaterial(selectedMaterial);
	}

	public bool IsFromSameTeam(Piece piece)
	{
		return team == piece.team;
	}

	public Move CanMoveTo(Vector3Int move)
	{
		return avaliableMoves.FirstOrDefault(x=> x.newCoords == move);
	}

	public virtual Move MovePiece(Move move, bool inSearch)
	{
		Vector3Int newCoords = move.newCoords;

		lastMove = move;

        // The following TODO was written by ITSoftExpert and I haven't figured out why.  
		//board.UpdateBoardOnPieceMove(newCoords, occupiedSquare, this, null); // TODO this is wrong
		occupiedSquare = newCoords;
		hasMoved = true;
		if (!inSearch) 
		{
			Vector3 targetPosition = board.CalculatePositionFromCoords(newCoords);
			tweener.MoveTo(transform, targetPosition);
			AudioManager.Instance.PlayMoveSound();
		}
		return move;
	}


	protected void TryToAddMove(Move move)
	{
		avaliableMoves.Add(move);
	}

	public virtual void SetData(Vector3Int coords, TeamColor team, Board board, ChessPlayer player, int pieceId)
	{
		this.owner = player;
		this.team = team;
		occupiedSquare = coords;
        squareIndex = IndexFromCoord(coords);
		this.board = board;
		this.id = pieceId;

        switch (pieceType)
        {
            case PieceType.Pawn:
				pieceValue = PieceValues.PAWN_VALUE;
                break;
            case PieceType.Bishop:
				pieceValue = PieceValues.BISHOP_VALUE;
				break;
            case PieceType.Knight:
				pieceValue = PieceValues.KNIGHT_VALUE;
				break;
            case PieceType.Rook:
				pieceValue = PieceValues.ROOK_VALUE;
				break;
            case PieceType.Queen:
				pieceValue = PieceValues.QUEEN_VALUE;
				break;
            case PieceType.King:
				pieceValue = PieceValues.KING_VALUE;
				break;
            default:
				pieceValue = 0;
				Debug.LogWarning("Piece type not detected");
				break;
        }

        transform.position = board.CalculatePositionFromCoords(coords);
	}

	public bool IsAttackingPieceOfType<T>() where T : Piece
	{
		foreach (var square in avaliableMoves)
		{
			if (board.GetPieceOnSquare(square.newCoords) is T) 
			{ 
				return true;
			}
		}

		return false;
	}

	public virtual Piece PromotePiece(Type type, bool v) { return null; }
}