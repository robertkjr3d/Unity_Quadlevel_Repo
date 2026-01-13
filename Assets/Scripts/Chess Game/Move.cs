using System;
using UnityEngine;
using static BoardRepresentation;

[System.Serializable]
public struct Move
{
    public Piece movedPiece;
    public int pieceId;

    public Vector3Int oldCoords;
    public Vector3Int newCoords;
    public Piece capturedPiece;
    public int capturedPieceId;


    public string notation;
    public bool hasMoved;
    public int squareIndex;

    public bool isPromotion;
    public Piece promotedPiece;
    public PieceType promotedPieceType;

    public Piece enPassantPiece;
    public int enPassantPieceId;
    public Vector3Int enPassantPosition;

    public Piece castlePiece;
    public int castlePieceId;
    public Vector3Int castlePosition;
    public Vector3Int castleNewPosition;

    public Move(Piece p, Vector3Int from, Vector3Int to, Piece capturedPiece)
    {
        movedPiece = p;
        pieceId = p.id;

        oldCoords = from;
        newCoords = to;

        hasMoved = p.hasMoved;
        notation = "";
        squareIndex = IndexFromCoord(to);

        this.capturedPiece = capturedPiece;
        capturedPieceId = capturedPiece ? capturedPiece.id : -1;

        isPromotion = false;
        promotedPiece = null;
        promotedPieceType = default;

        enPassantPiece = null;
        enPassantPieceId = -1;
        enPassantPosition = Vector3Int.left;

        castlePiece = null;
        castlePieceId = -1;
        castlePosition = Vector3Int.left;
        castleNewPosition = Vector3Int.left;
    }

    public Move(Piece p, int from, int to, Piece capturedPiece)
    {
        movedPiece = p;
        pieceId = p.id;
        //I'm hoping to eliminate the eventual need for these... the idea is to reduce the stress on the processor
        oldCoords = CoordFromIndex(from);
        newCoords = CoordFromIndex(to);

        hasMoved = p.hasMoved;
        notation = "";
        squareIndex = to;

        this.capturedPiece = capturedPiece;
        capturedPieceId = capturedPiece ? capturedPiece.id : -1;

        isPromotion = false;
        promotedPiece = null;
        promotedPieceType = default;

        enPassantPiece = null;
        enPassantPieceId = -1;
        enPassantPosition = Vector3Int.left;

        castlePiece = null;
        castlePieceId = -1;
        castlePosition = Vector3Int.left;
        castleNewPosition = Vector3Int.left;
    }

    public Move(Piece p, int from, int to, int clP, Piece cP)
    {
        movedPiece = p;
        pieceId = p.id;
        //I'm hoping to eliminate the eventual need for these... the idea is to reduce the stress on the processor
        oldCoords = CoordFromIndex(from);
        newCoords = CoordFromIndex(to);

        hasMoved = p.hasMoved;
        notation = "";
        squareIndex = to;

        this.capturedPiece = null;
        capturedPieceId = capturedPiece ? capturedPiece.id : -1;

        isPromotion = false;
        promotedPiece = null;
        promotedPieceType = default;

        enPassantPiece = null;
        enPassantPieceId = -1;
        enPassantPosition = Vector3Int.left;

        castlePiece = cP;
        castlePieceId = cP.id;
        //castlePos should be converted to a SquareIndex
        castlePosition = CoordFromIndex(clP);
        castleNewPosition = castlePosition;
    }

    public void ReverseMove()
    {
        Vector3Int temp = newCoords;
        newCoords = oldCoords;
        oldCoords = temp;
    }
}