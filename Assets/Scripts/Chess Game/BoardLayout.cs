using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum TeamColor
{
    Black, White
}

//public enum PieceType
//{
  //  Pawn = 2, Bishop = 5, Knight = 3, Rook = 6, Queen = 7, King = 1
//}

public enum PieceType
{
    Pawn, Bishop, Knight, Rook, Queen, King
}


[CreateAssetMenu(menuName = "Scriptable Objects/Board/Layout")]
public class BoardLayout : ScriptableObject
{
    [Serializable]
    private class BoardSquareSetup
    {
        public Vector3Int position;
        public PieceType pieceType;
        public TeamColor teamColor;
    }

    [SerializeField] private BoardSquareSetup[] boardSquares;

    public int GetPiecesCount()
    {
        return boardSquares.Length;
    }


    public Vector3Int GetSquareCoordsAtIndex(int index)
    {
        return new Vector3Int(boardSquares[index].position.x - 1, boardSquares[index].position.y - 1, boardSquares[index].position.z);
    }
    public string GetSquarePieceNameAtIndex(int index)
    {
        return boardSquares[index].pieceType.ToString();
    }
    public TeamColor GetSquareTeamColorAtIndex(int index)
    {
        return boardSquares[index].teamColor;
    }

}
