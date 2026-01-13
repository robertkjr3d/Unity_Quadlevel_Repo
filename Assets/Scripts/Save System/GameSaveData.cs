using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameSaveData
{
    public string GameTypeing;
    public string WhiteToMove;
    public string states;
   // public Stack<Move> GameHistory;
    public List<Move> moved;
    public GameSaveData(ChessGameController.GameType gameType, bool IsWhiteToMove, ChessGameController.GameState state, List<Move> gh)
    {
        this.GameTypeing = gameType.ToString();
        this.WhiteToMove = IsWhiteToMove == true ? "White" : "Black";
        this.states = Enum.GetName(typeof(ChessGameController.GameState), state);
        this.moved = gh;
    }
}
