using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using static BoardRepresentation;
using static System.Math;

public class AIController : MonoBehaviour
{
    const int iMateScore = 100000;
    const int positiveInfinity = 9999999;
    const int negativeInfinity = -positiveInfinity;

    const int maxMoveCount = 500;

    const int capturedPieceValueMultiplier = 10;
    const int squareControlledByOpponentPawnPenalty = 350;

    public event System.Action<Move> onSearchComplete;

    #region Inspector

    [SerializeField] ChessGameController chessController;
    [SerializeField] int searchDepth = 5;
    [SerializeField] bool useFactory = true;

    #endregion

    #region Private Fields

    Move invalidMove;
    int[] moveScores;

    bool moveFound;
    Move move;

    Move bestMoveThisIteration;
    int bestEvalThisIteration;
    Move bestMove;
    private int bestEval;

    //Board boardClone;

    #endregion

    #region Setup

    public void Awake()
    {
        moveScores = new int[maxMoveCount];
        onSearchComplete += OnSearchComplete;
    }

    /// <summary>
    /// After the the move is found the AIController plays here
    /// </summary>
    public void Update()
    {
        if (moveFound)
        {
            moveFound = false;
            lock (this)
            {
                if (CANCEL)
                {
                    Debug.Log("Move Canceled, undo");
                    CANCEL = false;
                    chessController.UndoMove();
                }
                else
                {
                    Debug.Log("Move found");
                    chessController.Board.MakeMove(move, true, false);
                    chessController.SetGameState(ChessGameController.GameState.Play);
                }
            }
            
        }
    }

    void OnSearchComplete(Move move)
    {
        moveFound = true;
        this.move = move;
    }

    public void CheckMoves()
    {
        CANCEL = false;
        chessController.SetGameState(ChessGameController.GameState.AiSearch);
        StartThreadedSearch();
    }

    
    void StartThreadedSearch()
    {
        if (useFactory)
        {
            //Task.Factory.StartNew(() => StartSearch(), TaskCreationOptions.LongRunning);

            Task.Factory.StartNew(
                () => 
                {
                    StartSearch();
                    // Do some work that may throw.
                    // This code runs on the Threadpool.
                    // Any exceptions will be propagated
                    // to continuation tasks and awaiters
                    // for observation.
                }
                ).ContinueWith(
                (a) =>
                {
                // Handle your exception here.
                // This code runs on the thread
                // that started the worker task.
                if (a.Exception != null)
                    {
                        foreach (var ex in a.Exception.InnerExceptions)
                        {
                            // Try to handle or throw.
                            throw (ex.InnerException);
                        }
                    }
                },
                CancellationToken.None,
                TaskContinuationOptions.None,
                TaskScheduler.FromCurrentSynchronizationContext()
            );
        }
        else
        {
            StartSearch();
            //Thread thread = new Thread(new ThreadStart(StartSearch), 100000);
            //thread.Start();
        }
    }

    bool CANCEL;
    public void CancelSearch()
    {
        CANCEL = true;
    }


    public void StartSearch()
    {
        bestEvalThisIteration = bestEval = 0;
        bestMoveThisIteration = bestMove = invalidMove;

        //Added a cloned board... 4/12/2022
        //boardClone = chessController.Board;
        searchDepth = 2;

        Debug.Log("Search started");
        SearchMoves(searchDepth, 0, negativeInfinity, positiveInfinity);

        System.Diagnostics.Debug.WriteLine("bestmove found = " + bestMoveThisIteration.movedPiece.pieceType.ToString() + bestMoveThisIteration.newCoords.x + "," + bestMoveThisIteration.newCoords.y + "," + bestMoveThisIteration.newCoords.z);
        bestMove = bestMoveThisIteration;
        bestEval = bestEvalThisIteration;

        System.Diagnostics.Debug.WriteLine("search completed");
        Debug.Log("Search completed");

        //if (!CANCEL) 
        { 
            onSearchComplete?.Invoke(bestMove);
        }
        //else
        {

        }
    }

    public void RandomMove(ChessPlayer player)
    {
        List<Move> possibleMoves = new List<Move>();

        foreach (Piece p in player.activePieces)
        {
            player.RemoveIllegalMoves(p);
            foreach (Move move in p.avaliableMoves)
            {
                possibleMoves.Add(move);
            }
        }

        Move randomMove = possibleMoves[Random.Range(0, possibleMoves.Count)];
        //chessController.Board.MakeMove(randomMove, false);

        move = randomMove;
        moveFound = true;

    }

    #endregion


    #region Search


    //int SearchMoves2(int depth, int plyFromRoot, int alpha, int beta)
    //{
    //    if (plyFromRoot > 0)
    //    {
    //        // Skip this position if a mating sequence has already been found earlier in
    //        // the search, which would be shorter than any mate we could find from here.
    //        // This is done by observing that alpha can't possibly be worse (and likewise
    //        // beta can't  possibly be better) than being mated in the current position.

    //        alpha = Max(alpha, -iMateScore + plyFromRoot);
    //        beta = Min(beta, iMateScore - plyFromRoot);

    //        if (alpha >= beta)
    //        {
    //            return alpha;
    //        }
    //    }

    //    //System.Diagnostics.Debug.WriteLine("Search Depth =" + depth);
    //    if (depth == 0) /// QuiescenceSearch
    //    {
    //        //System.Diagnostics.Debug.WriteLine("makes it here");
    //        return SearchAllCaptures(alpha, beta);
    //    }
    //    //System.Diagnostics.Debug.WriteLine("and here");

    //    bool removethoseVectors = false;
    //    bool removethoseVectors2 = false;
    //    bool removethoseVectors3 = false;
    //    bool removethoseVectors4 = false;
    //    bool move5 = false;
    //    List<string> notes = null;
    //    //TODO --- might try to introduce some randdomness in the future 
    //    //But this makes repairs to the opening 
    //    //Robert Koernke 11/15/2021
    //    if (depth == searchDepth)
    //    {
    //        int openingMoveCount = chessController.GameHistory.Count;
    //        if (openingMoveCount < 12)
    //        { // We are in the opening
    //            int x, y, z, oldy;
    //            var value = chessController.GameHistory.ToArray();
    //            List<Move> hist = chessController.GameHistory.ToList();

    //            //notes = boardClone.convertToNotation(hist);
    //            //notes = chessController.Board.convertToNotation(hist);

    //            //Scan for moves...
    //            bool step1 = false;
    //            foreach (Move m in hist)
    //                if (m.notation.Contains("2b4") || m.notation.Contains("3c4"))
    //                {
    //                    step1 = true;
    //                    break;
    //                }
    //            if (step1)
    //            {
    //                foreach (Move m in hist)
    //                    if (m.notation.Contains("2b5") || m.notation.Contains("3c5"))
    //                    {
    //                        if (ChessGameController.gameType == ChessGameController.GameType.AiWhite)
    //                        {
    //                            removethoseVectors = true;
    //                            break;
    //                        }
    //                        else
    //                        {
    //                            //removethoseVectors4 = true;
    //                            //lets check if black has just thrust his King pawn...
    //                            if (m.notation.Contains("2b5") && m.notation.Contains("2c5") && m.notation.Contains("3b5"))
    //                            {

    //                            }
    //                            else
    //                            {
    //                                removethoseVectors3 = true;
    //                                break;
    //                            }

    //                        }
    //                    }
    //            }

    //            switch (openingMoveCount)
    //            {
    //                case 1:
    //                    Move m = (Move)value[0]; //First Response Move 
    //                    if (m.movedPiece.pieceType.ToString() == "Pawn" && m.newCoords.y == 3 && (m.newCoords.z == 1 || m.newCoords.z == 2) && (m.newCoords.x == 1 || m.newCoords.x == 2))
    //                    { //One of the four center pawns is opened .... lets match it
    //                        x = m.oldCoords.x;
    //                        oldy = 7 - m.oldCoords.y;
    //                        y = 7 - m.newCoords.y;
    //                        z = m.oldCoords.z;
    //                        Vector3Int fromSquare = new Vector3Int(x, oldy, z);
    //                        Vector3Int toSquare = new Vector3Int(x, y, z);
    //                        //Piece piece = boardClone.GetPieceOnSquare(fromSquare);
    //                        Piece piece = chessController.Board.GetPieceOnSquare(fromSquare);
    //                        Move p = new Move(piece, fromSquare, toSquare, null);
    //                        bestEvalThisIteration = 5;
    //                        bestMoveThisIteration = p;
    //                        return 5;
    //                    }
    //                    break;
    //            }

    //        }
    //    }

    //    int[] imoves = GenerateMoves2(false);
    //    //List<Move> moves = GenerateMoves(false);
    //    OrderMoves(moves);

    //    // Detect checkmate and stalemate when no legal moves are available
    //    if (moves.Count == 0)
    //    {
    //        if (chessController.IsCheck)
    //        {
    //            int mateScore = iMateScore - plyFromRoot;
    //            System.Diagnostics.Debug.WriteLine(-mateScore);
    //            return -mateScore;
    //        }
    //        //System.Diagnostics.Debug.WriteLine("no moves found");
    //        return 0;
    //    }

    //    //Correct opening logic..... Robert Koernke 11/15/2021
    //    if (removethoseVectors)
    //    {
    //        Vector3Int d = new Vector3Int(2, 3, 1);
    //        Vector3Int d2 = new Vector3Int(1, 3, 2); //prevents queen-pawn thrusts or sacrifice
    //        List<Move> coordsToRemove = new List<Move>();
    //        foreach (Move move in moves)
    //            if (move.newCoords == d || move.newCoords == d2)
    //                coordsToRemove.Add(move);
    //        foreach (var coords in coordsToRemove)
    //            moves.Remove(coords);
    //    }

    //    if (removethoseVectors3)
    //    {
    //        Vector3Int d = new Vector3Int(2, 4, 1);
    //        Vector3Int d2 = new Vector3Int(1, 4, 2); //prevents queen-pawn thrusts or sacrifice
    //        List<Move> coordsToRemove = new List<Move>();
    //        foreach (Move move in moves)
    //            if (move.newCoords == d || move.newCoords == d2)
    //                coordsToRemove.Add(move);
    //        foreach (var coords in coordsToRemove)
    //            moves.Remove(coords);
    //    }

    //    if (removethoseVectors4)
    //    {
    //        Vector3Int d2 = new Vector3Int(2, 4, 2); //prevents queen-pawn thrusts or sacrifice
    //        List<Move> coordsToRemove = new List<Move>();
    //        foreach (Move move in moves)
    //            if (move.newCoords == d2)
    //                coordsToRemove.Add(move);
    //        foreach (var coords in coordsToRemove)
    //            moves.Remove(coords);
    //    }

    //    //Correct opening logic..... Robert Koernke 12/9/2021
    //    if (removethoseVectors2)
    //    {
    //        Vector3Int d = new Vector3Int(2, 4, 1);
    //        Vector3Int d2 = new Vector3Int(1, 4, 2); //prevents queen-pawn thrusts or sacrifice
    //        List<Move> coordsToRemove = new List<Move>();
    //        foreach (Move move in moves)
    //        {
    //            if (move.newCoords == d || move.newCoords == d2)
    //                coordsToRemove.Add(move);
    //            if (move5)
    //            {
    //                //List<string> currentMoves = boardClone.convertToNotation(move);
    //                List<string> currentMoves = chessController.Board.convertToNotation(move);
    //                var lastMove = notes.ElementAt(0);
    //                var currentMove = currentMoves.ElementAt(0);
    //                if ((lastMove.ToString() == "B2d4" && currentMove == "N2b6") || (lastMove.ToString() == "B3a4" && currentMove == "N3c6")) //Prevent Knight sacrifice
    //                    coordsToRemove.Add(move);
    //            }
    //        }
    //        foreach (var coords in coordsToRemove)
    //            moves.Remove(coords);
    //    }

    //    foreach (Move move in moves)
    //    {
    //        //if (move.oldCoords.y == 1 && move.oldCoords.x == 0 && move.oldCoords.z == 0 && move.newCoords.y == 3 && move.newCoords.z == 0)
    //        //{
    //        //  string t = "";
    //        //}
    //        //Move m = boardClone.MakeMove(move, true, true);
    //        //int eval = -SearchMoves(depth - 1, plyFromRoot + 1, -beta, -alpha);
    //        //boardClone.UndoMove(m, true, true);
    //        Move m = chessController.Board.MakeMove(move, true, true);
    //        int eval = -SearchMoves(depth - 1, plyFromRoot + 1, -beta, -alpha);
    //        chessController.Board.UndoMove(m, true, true);

    //        if (CANCEL)
    //        {
    //            return alpha;
    //        }

    //        if (eval >= beta)
    //        {
    //            return beta;
    //        }

    //        if (eval > alpha)
    //        {

    //            alpha = eval;

    //            if (plyFromRoot == 0)
    //            {
    //                bestMoveThisIteration = move;
    //                bestEvalThisIteration = eval;
    //            }
    //        }

    //    }

    //    return alpha;
    //}


    int SearchMoves(int depth, int plyFromRoot, int alpha, int beta)
    {
        if (plyFromRoot > 0)
        {
            // Skip this position if a mating sequence has already been found earlier in
            // the search, which would be shorter than any mate we could find from here.
            // This is done by observing that alpha can't possibly be worse (and likewise
            // beta can't  possibly be better) than being mated in the current position.

            alpha = Max(alpha, -iMateScore + plyFromRoot);
            beta = Min(beta, iMateScore - plyFromRoot);
            
            if (alpha >= beta)
            {
                return alpha;
            }
        }

        //System.Diagnostics.Debug.WriteLine("Search Depth =" + depth);
        if (depth == 0) /// QuiescenceSearch
        {
            //System.Diagnostics.Debug.WriteLine("makes it here");
            return SearchAllCaptures(alpha, beta);
        }
        //System.Diagnostics.Debug.WriteLine("and here");

        bool removethoseVectors = false;
        bool removethoseVectors2 = false;
        bool removethoseVectors3 = false;
        bool removethoseVectors4 = false;
        bool move5 = false;
        List<string> notes = null;
        //TODO --- might try to introduce some randdomness in the future 
        //But this makes repairs to the opening 
        //Robert Koernke 11/15/2021
        if (depth == searchDepth)
        {
            int openingMoveCount = ChessGameController.GameHistory.Count;
            if (openingMoveCount < 12)
            { // We are in the opening
                int x, y, z, oldy;
                var value = ChessGameController.GameHistory.ToArray();
                List<Move> hist = ChessGameController.GameHistory.ToList();
                //notes = boardClone.convertToNotation(hist);
                notes = chessController.Board.convertToNotation(hist);

                    //Scan for moves...
                bool step1 = false;
                   foreach (string item in notes)
                        if (item.Contains("2b4") || item.Contains("3c4"))
                            step1 = true;
                if (step1)
                {
                    foreach (string item in notes)
                        if (item.Contains("2b5") || item.Contains("3c5"))
                        {
                            if (ChessGameController.gameType == ChessGameController.GameType.AiWhite)
                                removethoseVectors = true;
                            else
                            {
                                //removethoseVectors4 = true;

                                //lets check if black has just thrust his King pawn...

                                if (item.Contains("2b5") && item.Contains("2c5") && item.Contains("3b5"))
                                {

                                }
                                else
                                    removethoseVectors3 = true;

                            }

                        }
                }

                                           

                switch (openingMoveCount)
                {
                    case 1:
                        Move m = (Move)value[0]; //First Response Move 
                        if (m.movedPiece.pieceType.ToString() == "Pawn" && m.newCoords.y == 3 && (m.newCoords.z == 1 || m.newCoords.z == 2) && (m.newCoords.x == 1 || m.newCoords.x == 2))
                        { //One of the four center pawns is opened .... lets match it
                            x = m.oldCoords.x;
                            oldy = 7 - m.oldCoords.y;
                            y = 7 - m.newCoords.y;
                            z = m.oldCoords.z;
                            Vector3Int fromSquare = new Vector3Int(x, oldy, z);
                            Vector3Int toSquare = new Vector3Int(x, y, z);
                            //Piece piece = boardClone.GetPieceOnSquare(fromSquare);
                            Piece piece = chessController.Board.GetPieceOnSquare(fromSquare);
                            Move p = new Move(piece, fromSquare, toSquare, null);
                            bestEvalThisIteration = 5;
                            bestMoveThisIteration = p;
                            return 5;
                        }
                        break;
                }

            }
        }

        List<Move> moves = GenerateMoves(false);
        OrderMoves(moves);

        // Detect checkmate and stalemate when no legal moves are available
        if (moves.Count == 0)
        {            
            if (chessController.IsCheck)
            {
                int mateScore = iMateScore - plyFromRoot;
                System.Diagnostics.Debug.WriteLine(-mateScore);
                return -mateScore;
            }
            //System.Diagnostics.Debug.WriteLine("no moves found");
            return 0;
        }

        //Correct opening logic..... Robert Koernke 11/15/2021
        if (removethoseVectors) 
        {
            Vector3Int d = new Vector3Int(2, 3, 1); 
            Vector3Int d2 = new Vector3Int(1, 3, 2); //prevents queen-pawn thrusts or sacrifice
            List<Move> coordsToRemove = new List<Move>();
            foreach (Move move in moves)
                if (move.newCoords == d || move.newCoords == d2)
                    coordsToRemove.Add(move);
            foreach (var coords in coordsToRemove)
                moves.Remove(coords);
        }

        if (removethoseVectors3)
        {
            Vector3Int d = new Vector3Int(2, 4, 1);
            Vector3Int d2 = new Vector3Int(1, 4, 2); //prevents queen-pawn thrusts or sacrifice
            List<Move> coordsToRemove = new List<Move>();
            foreach (Move move in moves)
                if (move.newCoords == d || move.newCoords == d2)
                    coordsToRemove.Add(move);
            foreach (var coords in coordsToRemove)
                moves.Remove(coords);
        }

        if (removethoseVectors4)
        {
            Vector3Int d2 = new Vector3Int(2, 4, 2); //prevents queen-pawn thrusts or sacrifice
            List<Move> coordsToRemove = new List<Move>();
            foreach (Move move in moves)
                if (move.newCoords == d2)
                    coordsToRemove.Add(move);
            foreach (var coords in coordsToRemove)
                moves.Remove(coords);
        }

        //Correct opening logic..... Robert Koernke 12/9/2021
        if (removethoseVectors2)
        {
            Vector3Int d = new Vector3Int(2, 4, 1);
            Vector3Int d2 = new Vector3Int(1, 4, 2); //prevents queen-pawn thrusts or sacrifice
            List<Move> coordsToRemove = new List<Move>();
            foreach (Move move in moves)
            {
                if (move.newCoords == d || move.newCoords == d2)
                    coordsToRemove.Add(move);
                if (move5)
                {
                    //List<string> currentMoves = boardClone.convertToNotation(move);
                    List<string> currentMoves = chessController.Board.convertToNotation(move);
                    var lastMove = notes.ElementAt(0);
                    var currentMove = currentMoves.ElementAt(0);
                    if ((lastMove.ToString() == "B2d4" && currentMove == "N2b6") || (lastMove.ToString() == "B3a4" && currentMove == "N3c6")) //Prevent Knight sacrifice
                        coordsToRemove.Add(move);
                }
            }
            foreach (var coords in coordsToRemove)
                moves.Remove(coords);
        }

        foreach (Move move in moves)
        {
            //if (move.oldCoords.y == 1 && move.oldCoords.x == 0 && move.oldCoords.z == 0 && move.newCoords.y == 3 && move.newCoords.z == 0)
            //{
            //  string t = "";
            //}
            //Move m = boardClone.MakeMove(move, true, true);
            //int eval = -SearchMoves(depth - 1, plyFromRoot + 1, -beta, -alpha);
            //boardClone.UndoMove(m, true, true);
            Move m = chessController.Board.MakeMove(move, true, true);
            int eval = -SearchMoves(depth - 1, plyFromRoot + 1, -beta, -alpha);
            chessController.Board.UndoMove(m, true, true);

            if (CANCEL)
            {
                return alpha;
            }

            if (eval >= beta)
            {
                return beta;
            }

            if (eval > alpha)
            {
                
                alpha = eval;

                if (plyFromRoot == 0)
                {
                    bestMoveThisIteration = move;
                    bestEvalThisIteration = eval;
                }
            }

        }

        return alpha;
    }

    int SearchAllCaptures(int alpha, int beta)
    {
        int eval = Evaluate();

        if (eval >= beta)
        {
            //System.Diagnostics.Debug.WriteLine("returning beta");
            return beta;
        }

        if (eval > alpha)
        {
            alpha = eval;
        }

        List<Move> capturesMoves = GenerateMoves(true);

        OrderMoves(capturesMoves);

        foreach (Move move in capturesMoves)
        {
            //Move m  = boardClone.MakeMove(move, true, true);
            //eval = -SearchAllCaptures(-beta, -alpha);
            //boardClone.UndoMove(m, true, true);
            Move m = chessController.Board.MakeMove(move, true, true);
            eval = -SearchAllCaptures(-beta, -alpha);
            chessController.Board.UndoMove(m, true, true);

            if (CANCEL)
            {
                return alpha;
            }

            if (eval >= beta)
            {
                //System.Diagnostics.Debug.WriteLine("returning beta");
                return beta;
            }
            if (eval > alpha)
            {
                alpha = eval;
            }
        }

        //System.Diagnostics.Debug.WriteLine("returning alpha");
        return alpha;
    }

    #endregion

    #region MoveGeneration

    //public int[] GenerateMoves2(bool onlyCaptures)
    //{
    //    List<int> moves = new List<int>();
    //    //List<Move> moves = new List<Move>();

    //    ChessPlayer currentPlayer = chessController.ActivePlayer;

    //    foreach (Piece p in currentPlayer.activePieces)
    //    {
    //        if (!p.IsActive)
    //        {
    //            continue;
    //        }

    //        currentPlayer.RemoveIllegalMoves(p);

    //        foreach (Move move in p.avaliableMoves)
    //        {
    //            //Piece enemyPiece = boardClone.GetPieceOnSquare(move.newCoords);
    //            Piece enemyPiece = chessController.Board.GetPieceOnSquare(move.newCoords);
    //            if (onlyCaptures)
    //            {
    //                if (enemyPiece)
    //                {
    //                    if (!p.IsFromSameTeam(enemyPiece) && enemyPiece.IsActive)
    //                    {
    //                        moves.Add(move);
    //                    }
    //                }
    //            }
    //            else
    //            {
    //                if (enemyPiece)
    //                {
    //                    if (!p.IsFromSameTeam(enemyPiece) && enemyPiece.IsActive)
    //                    {
    //                        moves.Add(move);
    //                    }
    //                }
    //                else
    //                {
    //                    moves.Add(move);
    //                }
    //            }
    //        }
    //    }

    //    return moves;
    //}

    public List<Move> GenerateMoves(bool onlyCaptures)
    {
        List<Move> moves = new List<Move>();
        //Vector3Int d = new Vector3Int(2, 0, 2);

        ChessPlayer currentPlayer = chessController.ActivePlayer;
        
        foreach (Piece p in currentPlayer.activePieces)
        {
            if (!p.IsActive)
            {
                continue;
            }

            currentPlayer.RemoveIllegalMoves(p);

            foreach (Move move in p.avaliableMoves)
            {
                //Piece enemyPiece = boardClone.GetPieceOnSquare(move.newCoords);
                Piece enemyPiece = chessController.Board.GetPieceOnSquare(move.newCoords);
                if (onlyCaptures)
                {
                    if (enemyPiece)
                    {
                        if (!p.IsFromSameTeam(enemyPiece) && enemyPiece.IsActive)
                        {
                            moves.Add(move);
                        }
                    }
                }
                else
                {
                    if (enemyPiece)
                    {
                        if (!p.IsFromSameTeam(enemyPiece) && enemyPiece.IsActive)
                        {
                            moves.Add(move);
                        }
                    }
                    else
                    {
                        moves.Add(move);
                    }
                }
            }
        }

        return moves;
    }

    public void OrderMoves(List<Move> moves)
    {
        if (moves.Count < 1)
        {
            return;
        }

        moves.First().movedPiece.owner.opponent.GeneratePawnAttackMap();

        for (int i = 0; i < moves.Count; i++)
        {
            int score = 0;
            if (moves[i].movedPiece.GetType() == typeof(Pawn)) //Cheat code to eliminate bug (with possible pawn-promotion...)
                moves[i].movedPiece.pieceType = PieceType.Pawn;

            Piece movingPiece = moves[i].movedPiece;
            Piece capturedPiece = moves[i].capturedPiece;

            if (capturedPiece != null)
            {
                score = capturedPieceValueMultiplier * capturedPiece.pieceValue - movingPiece.pieceValue;
            }

            if (movingPiece.pieceType == PieceType.Pawn)
            {
                Pawn pawn = (Pawn)movingPiece;
                if (pawn.CheckPromotion()) 
                {
                    score += PieceValues.QUEEN_VALUE;
                }
            }
            else
            {
                if (movingPiece.owner.opponent.PawnAttackMap.Contains(move.newCoords))
                {
                    score -= squareControlledByOpponentPawnPenalty;
                }
            }

            moveScores[i] = score;
        }

        Sort(moves);
    }

    void Sort(List<Move> moves)
    {
        for (int i = 0; i < moves.Count - 1; i++)
        {
            for (int j = i + 1; j > 0; j--)
            {
                int swapIndex = j - 1;
                if (moveScores[swapIndex] < moveScores[j])
                {
                    (moves[j], moves[swapIndex]) = (moves[swapIndex], moves[j]);
                    (moveScores[j], moveScores[swapIndex]) = (moveScores[swapIndex], moveScores[j]);
                }
            }
        }
    }

    #endregion

    #region Evaluation

    public int Evaluate()
    {
        int whiteEval = 0;
        int blackEval = 0;

        int whiteMaterial = CountMaterial(chessController.WhitePlayer);
        int blackMaterial = CountMaterial(chessController.BlackPlayer);

        int whiteMaterialWithoutPawns = whiteMaterial - chessController.WhitePlayer.GetActivePawns() * PieceValues.PAWN_VALUE;
        int blackMaterialWithoutPawns = blackMaterial - chessController.BlackPlayer.GetActivePawns() * PieceValues.PAWN_VALUE;
        float whiteEndgamePhaseWeight = EndgamePhaseWeight(whiteMaterialWithoutPawns);
        float blackEndgamePhaseWeight = EndgamePhaseWeight(blackMaterialWithoutPawns);

        whiteEval += whiteMaterial;
        blackEval += blackMaterial;

        whiteEval += EvaluatePieceSquareTables(chessController.WhitePlayer, blackEndgamePhaseWeight);
        blackEval += EvaluatePieceSquareTables(chessController.BlackPlayer, whiteEndgamePhaseWeight);

        int eval = whiteEval - blackEval;
        int perspective = (chessController.IsWhiteToMove) ? 1 : -1;
        return eval * perspective;
    }

    const float endgameMaterialStart = PieceValues.ROOK_VALUE * 2 + PieceValues.BISHOP_VALUE + PieceValues.KNIGHT_VALUE;
    float EndgamePhaseWeight(int materialCountWithoutPawns)
    {
        const float multiplier = 1 / endgameMaterialStart;
        return 1 - Min(1, materialCountWithoutPawns * multiplier);
    }

    public int CountMaterial(ChessPlayer player)
    {
        int material = 0;

        foreach (Piece piece in player.activePieces)
        {
            if (piece.IsActive) 
            { 
                material += piece.pieceValue;
            }
        }

        return material;
    }

    int EvaluatePieceSquareTables(ChessPlayer player, float endgamePhaseWeight)
    {
        int value = 0;
        bool isWhite = player.team == TeamColor.White;

        value += EvaluatePieceSquareTable(PieceSquareValues.pawns, player.Pawns, isWhite);
        value += EvaluatePieceSquareTable(PieceSquareValues.rooks, player.Rooks, isWhite);
        value += EvaluatePieceSquareTable(PieceSquareValues.knights, player.Knights, isWhite);
        value += EvaluatePieceSquareTable(PieceSquareValues.bishops, player.Bishops, isWhite);
        value += EvaluatePieceSquareTable(PieceSquareValues.queens, player.Queens, isWhite);
        //value += EvaluatePieceSquareTable(PieceSquareValues.queenEarly, player.Queens, isWhite);

        int kingEarlyPhase = PieceSquareValues.Read(PieceSquareValues.kingMiddle, player.Kings.First().occupiedSquare, isWhite);
        value += (int)(kingEarlyPhase * (1 - endgamePhaseWeight));

        return value;
    }

    static int EvaluatePieceSquareTable(int[,,] table, HashSet<Piece> pieces, bool isWhite)
    {
        int value = 0;

        foreach(Piece piece in pieces)
        {
            if (piece.IsActive) 
            {
                value += PieceSquareValues.Read(table, piece.occupiedSquare, isWhite);
            }
        }

        return value;
    }

    #endregion
}
