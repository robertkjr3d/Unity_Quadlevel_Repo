using System;
using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using System.Linq;
using System.IO;
using UnityEngine;

[RequireComponent(typeof(PiecesCreator))]
[Serializable]
public class ChessGameController : MonoBehaviour, ISaveable
{
    public static Piece[,,,] ofPieces;
    public enum GameState
    {
        Init, Play, WaitingForInput, AiSearch, Finished, StopAI, PlayThrough
    }

    public enum GameType
    {
        Solo,
        Ai,
        AiWhite
    }

    public static GameType gameType;

    [SerializeField] private BoardLayout[] startingBoardLayout;
    [SerializeField] private Board board;
    [SerializeField] private ChessUIManager UIManager;
    [SerializeField] private AIController aiController;
    [SerializeField] private GameObject Drawing;
    [SerializeField] private GameObject btBack;
    [SerializeField] private GameObject btRt;
    [SerializeField] private GameObject btWayBack;
    [SerializeField] private GameObject btWayRt;
    [SerializeField] private GameObject btPlay;
    [SerializeField] private GameObject txPaused;

    [SerializeField] bool lockFrameRate = true;
    [SerializeField] bool autoRotateCamera = true;

    public Board Board => board;

    private PiecesCreator pieceCreator;
    public ChessPlayer WhitePlayer { get; private set; }
    public ChessPlayer BlackPlayer { get; private set; }
    public ChessPlayer ActivePlayer { get; private set; }
    public ChessPlayer Player { get; private set; }
    //private List<ISaveable> saveableObjects;

    public GameState state;
    public GameState original;

    public static string GameFileName;
    public static bool initDone = false;
    public static Stack<Move> GameHistory { get; set; }
    public static Stack<Move> forwardGameHistory { get; set; }

    private Dictionary<int, Piece> pieceWithId;
    private Vector2 resolution;

    private void Awake()
    {
        resolution = new Vector2(0, 0);
        SetDependencies();
        CreatePlayers();
    }

    private void SetDependencies()
    {
        if (lockFrameRate) 
        { 
            QualitySettings.vSyncCount = 0;  // VSync must be disabled
            Application.targetFrameRate = 8;
        }
        else
        {
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = -1;
        }

        //if (ChessGameController.GameFileName == null)
          //  ChessGameController.GameFileName = Application.persistentDataPath + "/" + "saved.json";
        if (SaveManager.Instance) 
        { 
            SaveManager.Instance.RegisterSaveable(this);
        }
        else
        {
            Debug.LogWarning("Scene was not loaded from Main Menu, saving will not work");
        }

        pieceCreator = GetComponent<PiecesCreator>();
        btBack = GameObject.Find("btBack");
        btBack.SetActive(false);
        btRt = GameObject.Find("btBack (1)");
        btRt.SetActive(false);
        btPlay = GameObject.Find("btPlay");
        btPlay.SetActive(false);
        btWayBack = GameObject.Find("btBack (2)");
        btWayBack.SetActive(false);
        btWayRt = GameObject.Find("btBack (3)");
        btWayRt.SetActive(false);
        txPaused = GameObject.Find("txPaused");
        txPaused.SetActive(false);
        setresolution();
    }

    private void CreatePlayers()
    {
        WhitePlayer = new ChessPlayer(TeamColor.White, board);
        BlackPlayer = new ChessPlayer(TeamColor.Black, board);

        WhitePlayer.opponent = BlackPlayer;
        BlackPlayer.opponent = WhitePlayer;
    }

    private void Start()
    {
        if (initDone == false && SaveManager.Instance && SaveManager.Instance.GameData.moved != null && SaveManager.Instance.GameData.moved.Count > 0)
        {
            initDone = true;
            Drawing.SetActive(false);
            SaveManager.Instance.gameObject.SetActive(false);
            ResumeSavedGame();
        }
        else 
        { 
            StartNewGame();
        }
    }

    // Update is called once per frame
    private void Update()
    {
        setresolution();
    }

    private void setresolution()
    {
        if (resolution.x != Screen.width || resolution.y != Screen.height)
        {
            if (btWayBack != null)
            {
                if (btWayBack.transform.position.y >= (btBack.transform.position.y - 95))
                {
                    var tempVector = btWayBack.transform.position;
                    var tempVector2 = btWayRt.transform.position;
                    tempVector.y = btBack.transform.position.y - 95;
                    tempVector2.y = tempVector.y;
                    btWayBack.transform.position = tempVector;
                    btWayRt.transform.position = tempVector2;
                }
            }
            resolution.x = Screen.width;
            resolution.y = Screen.height;
        }
    }


    IEnumerator ReplayLoadedGame()
    {
        List<Move> LoadedMoves = SaveManager.Instance.GameData.moved;

        GenerateAllPossiblePlayerMoves(ActivePlayer);

        yield return null;

        Queue<Move> movesQueue = new Queue<Move>(LoadedMoves);

        int currentTurn = 0;
        int turnsInHistory = movesQueue.Count;

        while (movesQueue.Count > 0)
        {
            Move move = movesQueue.Dequeue();

            move.movedPiece = pieceWithId[move.pieceId];

            if (move.capturedPieceId != -1)
            {
                move.capturedPiece = pieceWithId[move.capturedPieceId];
            }

            if (move.enPassantPieceId != -1)
            {
                move.enPassantPiece = pieceWithId[move.enPassantPieceId];
            }

            if (move.castlePieceId != -1)
            {
                move.castlePiece = pieceWithId[move.castlePieceId];
            }

            board.MakeMove(move, true, false);

            currentTurn++;
            LoadingPanel.Instance.UpdateProgress(currentTurn, turnsInHistory);

            yield return null;
        }

        LoadingPanel.Instance.Hide();
        if (state != GameState.Finished)
        {
            GenerateAllPossiblePlayerMoves(ActivePlayer);
            SetGameState(GameState.Play);
        }

        if (gameType == GameType.Solo)
        {
            if (ActivePlayer == BlackPlayer)
            {
                Vector3 pos = new Vector3(-2.981f, -15.0f, 0.0f);
                foreach (Camera c in Camera.allCameras)
                {
                    //Rotate the board for optimum position for playing Black
                    System.Diagnostics.Debug.WriteLine("rotated for 180degrees for black...");
                    c.transform.RotateAround(pos, transform.up, -180f);
                }
            }

            Drawing.SetActive(true);
        }

        if (gameType == GameType.AiWhite) //Auto-rotate the board, and get the AI to play white's first turn
        {
            Player = BlackPlayer;
            Vector3 pos = new Vector3(-2.981f, -15.0f, 0.0f);
            foreach (Camera c in Camera.allCameras)
            { //Rotate the board for optimum position for playing Black
                System.Diagnostics.Debug.WriteLine("rotated for 180degrees for black...");
                c.transform.RotateAround(pos, transform.up, -180f);
            }

            if (ActivePlayer == WhitePlayer)
                aiController.CheckMoves();
        }

        if (gameType == GameType.Ai)
        {
            if (ActivePlayer == BlackPlayer)
                aiController.CheckMoves();
        }
    }

    private void ResumeSavedGame()
    {
        LoadingPanel.Instance.Show();

        SetGameState(GameState.Init);
        GameHistory = new Stack<Move>();
        forwardGameHistory = new Stack<Move>();
        UIManager.HideUI();
        board.SetDependencies(this);
        CreatePiecesFromLayout(startingBoardLayout);

        ActivePlayer = WhitePlayer;
        //ActivePlayer = BlackPlayer;

        Player = WhitePlayer;
        //Player = BlackPlayer;

        StartCoroutine(ReplayLoadedGame());
    }

    private void StartNewGame()
    {
        SetGameState(GameState.Init);
        GameHistory = new Stack<Move>();
        forwardGameHistory = new Stack<Move>();
        UIManager.HideUI();
        board.SetDependencies(this);
        CreatePiecesFromLayout(startingBoardLayout);

        ActivePlayer = WhitePlayer;
        //ActivePlayer = BlackPlayer;

        Player = WhitePlayer;
        //Player = BlackPlayer;
        GenerateAllPossiblePlayerMoves(ActivePlayer);
        SetGameState(GameState.Play);
        if (gameType != GameType.Solo) //Allow the Declare-Draw button (in two-player mode)
            Drawing.SetActive(false);
        if (gameType == GameType.AiWhite) //Auto-rotate the board, and get the AI to play white's first turn
        {
            Player = BlackPlayer;
            Vector3 pos = new Vector3(-2.981f, -15.0f, 0.0f);
            foreach (Camera c in Camera.allCameras)
            { //Rotate the board for optimum position for playing Black
                System.Diagnostics.Debug.WriteLine("rotated for 180degrees for black...");
                c.transform.RotateAround(pos, transform.up, -180f);
            }
            aiController.CheckMoves();
        }
    }

    public void SetGameState(GameState state)
    {
        this.state = state;
    }

    public void PauseGame()
    {
        SetGameState(GameState.WaitingForInput);
    }

    public void ResumeGame()
    {
        SetGameState(GameState.Play);
    }

    [System.Serializable]
    public struct SaveData
    {
        public string GameTypeing;
        public string WhiteToMove; //Who's turn is it?
        public string states; // What is the current state of the game
        public List<Move> moved;

        public SaveData(GameType gameType, bool IsWhiteToMove, GameState state, Stack<Move> moves)
        {
            this.GameTypeing = Enum.GetName(typeof(GameType), gameType);
            this.WhiteToMove = IsWhiteToMove == true ? "White" : "Black";
            this.states = Enum.GetName(typeof(GameState), state);
            var movescopy = new Stack<Move>(new Stack<Move>(moves));
            Stack<Move> rev = new Stack<Move>();
            while (movescopy.Count != 0)
                rev.Push(movescopy.Pop());
            this.moved = rev.ToList<Move>();
            //this.moved = moves;
        }
    }

    public void leftside()
    {
        StartCoroutine(leftside2());
    }

    IEnumerator leftside2()
    {
        btPlay.SetActive(false);
        if (state == GameState.AiSearch) // In this situation, we need to remove the current move, before the AI plays.  And change the current player.
        {
            aiController.CancelSearch();
            yield return new WaitForSeconds(1);
        }
        if (state == GameState.Finished)
            UIManager.OnTurnOff();
        if (state != GameState.PlayThrough)
        {
            original = state;
            SetGameState(GameState.PlayThrough);
            //MasterGameHistory = GameHistory;  //Re-Save the Master Stack...
        }
        //initiate special onscreen takeback
        //yield return new WaitForSeconds(1);
        Move m;
        m = GameHistory.Pop();
        forwardGameHistory.Push(m);
        board.UndoMove(m, true, false);
        btRt.SetActive(true);
        txPaused.SetActive(true);
        if (forwardGameHistory.Count > 1)
            btWayRt.SetActive(true);
        if (GameHistory.Count == 0)
            btBack.SetActive(false);
        if (GameHistory.Count == 1)
            btWayBack.SetActive(false);
    }

    public void leftway()
    {
        StartCoroutine(leftway2());
    }

    IEnumerator leftway2()
    {
        btPlay.SetActive(false);
        Debug.Log("GameState is " + state.ToString()); //is it 3?
        if (state == GameState.AiSearch) // In this situation, we need to remove the current move, before the AI plays.  And change the current player.
        {
            aiController.CancelSearch();
            yield return new WaitForSeconds(1);
        }
        if (state == GameState.Finished)
            UIManager.OnTurnOff();
        if (state != GameState.PlayThrough)
        {
            original = state;
            SetGameState(GameState.PlayThrough);
            //MasterGameHistory = GameHistory;  //Re-Save the Master Stack...
        }
        //yield return new WaitForSeconds(1);
        Move m;
        while (GameHistory.Count > 0)
        {
            m = GameHistory.Pop();
            forwardGameHistory.Push(m);
            board.UndoMove(m, true, false);
            btRt.SetActive(true);
            txPaused.SetActive(true);
            if (forwardGameHistory.Count > 1)
                btWayRt.SetActive(true);
        }
        btWayBack.SetActive(false);
        btBack.SetActive(false);
    }

    public void rightside()
    {
        StartCoroutine(rightside2());
    }

    IEnumerator rightside2()
    {
        btBack.SetActive(true);
        Move m = forwardGameHistory.Pop();
        board.MakeMove(m, true, false);
        if (forwardGameHistory.Count == 0)
        {
            yield return null; //new WaitForSeconds(1);
            alltheway();
        }
        else if (forwardGameHistory.Count == 1)
            btWayRt.SetActive(false);
    }

    public void rightway()
    {
        StartCoroutine(rightway2());
    }

    IEnumerator rightway2()
    {
        btBack.SetActive(true);
        while (forwardGameHistory.Count > 0)
        {
            Move m = forwardGameHistory.Pop();
            board.MakeMove(m, true, false);
            string t = "";
        }
        yield return null;
        //yield return new WaitForSeconds(1);
        alltheway();
    }

    private void alltheway()
    {
        btRt.SetActive(false);
        btWayRt.SetActive(false);
        txPaused.SetActive(false);
        //this is going to be complicated
        if (state != GameState.Finished)
        {
            if ((gameType == GameType.Ai && !this.IsWhiteToMove) || (gameType == GameType.AiWhite && this.IsWhiteToMove))
            { //Show that game is paused...
                txPaused.SetActive(true);
                btPlay.SetActive(true);
            }
            else
                SetGameState(original);
        }
    }

    public void UnPause()
    {
        SetGameState(GameState.AiSearch);
        txPaused.SetActive(false);
        btPlay.SetActive(false);
        aiController.CheckMoves();
    }



    public void SaveGame()
    {
        string filename;
        //SaveManager sv = new SaveManager();
        if (GameFileName == null)
        {
            string original = Application.persistentDataPath + "/" + "saved.json";
            GameFileName = original;
            while (File.Exists(GameFileName))
            {
                filename = Path.GetFileNameWithoutExtension(original) + RandomString() + ".json";
                GameFileName = Application.persistentDataPath + "/" + filename;
            }
        }

        SaveData saveData = new SaveData(gameType, IsWhiteToMove, state, GameHistory);
        string saveJSON = JsonUtility.ToJson(saveData);
        //string filepath = Application.persistentDataPath + "/save.json";
        using (StreamWriter sw = new StreamWriter(GameFileName))
        {
            sw.WriteLine(saveJSON);
        }
    }

    public string RandomString()
    {
        string myString = "";
        const string glyphs = "abcdefghijklmnopqrstuvwxyz0123456789"; //add the characters you want
        //Then after declaring your string variable(here myString), do this:

        int charAmount = UnityEngine.Random.Range(1, 3); //set those to the minimum and maximum length of your string
        for (int i = 0; i < charAmount; i++)
        {
            myString += glyphs[UnityEngine.Random.Range(0, glyphs.Length)];
        }
        return myString;
    }

    public bool IsGameInProgress()
    {
        if (state == GameState.StopAI)
            SetGameState(GameState.Play);
        return state == GameState.Play;
    }

    private void CreatePiecesFromLayout(BoardLayout[] layouts)
    {
        pieceWithId = new Dictionary<int, Piece>();

        foreach (BoardLayout layout in layouts) 
        { 
            for (int i = 0; i < layout.GetPiecesCount(); i++)
            {
                Vector3Int squareCoords = layout.GetSquareCoordsAtIndex(i);
                TeamColor team = layout.GetSquareTeamColorAtIndex(i);
                string typeName = layout.GetSquarePieceNameAtIndex(i);

                Type type = Type.GetType(typeName);
                CreatePieceAndInitialize(squareCoords, team, type, false);
            }
        }
    }

    public int pieceId = 0;

    public void TakeBackPromotedPiece()
    {
        pieceWithId.Remove(pieceId);
        pieceId--;
    }


    private int num;
    public Piece CreatePieceAndInitialize(Vector3Int squareCoords, TeamColor team, Type type, bool inSearch)
    {
        pieceId++;
        ChessPlayer player = team == TeamColor.White ? WhitePlayer : BlackPlayer;
        Piece newPiece = pieceCreator.CreatePiece(type).GetComponent<Piece>();
        newPiece.SetData(squareCoords, team, board, player, pieceId);

        Material teamMaterial = pieceCreator.GetTeamMaterial(team);
        newPiece.SetMaterial(teamMaterial);

        board.SetPieceOnBoard(squareCoords, newPiece);

        ChessPlayer currentPlayer = team == TeamColor.White ? WhitePlayer : BlackPlayer;
        currentPlayer.AddPiece(newPiece, inSearch);

        pieceWithId.Add(pieceId, newPiece);

        return newPiece;
    }

    private void GenerateAllPossiblePlayerMoves(ChessPlayer player)
    {
        player.GenerateAllPossibleMoves();
        player.CheckEnPassant();
    }

    public bool IsTeamTurnActive(TeamColor team)
    {
        return ActivePlayer.team == team;
    }

    public void EndTurn(bool inSearch, bool changeActive)
    {
    	//if (state != GameState.WaitingForInput)  hopefully this old bug is not there again
        GenerateAllPossiblePlayerMoves(ActivePlayer);
        GenerateAllPossiblePlayerMoves(GetOpponentToPlayer(ActivePlayer));

        int val = CheckIfGameIsFinished(inSearch);
        if (val == 1 || val == 3)
        {
            if (val == 1 && !inSearch)
            {
                EndGame();
                return;
            }
            else if (val == 3 && !inSearch)
            {
                DeclareDraw(" (insufficient material)");
                return;
            }
            else if (changeActive)
                ChangeActiveTeam();
        }
        else if (changeActive)
            ChangeActiveTeam();

        if (gameType == GameType.Ai && (state != GameState.Init && state != GameState.PlayThrough)) 
        { 
            if(!inSearch && ActivePlayer.team == TeamColor.Black)
            {
                aiController.CheckMoves();
            }
        }
        else if (gameType == GameType.AiWhite && (state != GameState.Init && state != GameState.PlayThrough))
        {
            if (!inSearch && ActivePlayer.team == TeamColor.White)
            {
                aiController.CheckMoves();
            }
        }
        
        else if (!inSearch) //TODO: add the switch sides after as a yes/no setting (in later version...)
        {  //Switch sides after each turn... Robert Koernke 11/15/2021
            if ((state != GameState.Init && state != GameState.PlayThrough) && autoRotateCamera) 
            { 
                Vector3 pos = new Vector3(-2.981f, -15.0f, 0.0f);
                foreach (Camera c in Camera.allCameras)
                    c.transform.RotateAround(pos, transform.up, -180.0f);
            }
        }

        if (!inSearch)
        {
            if (GameHistory.Count > 0)
            {
                btBack.SetActive(true);
                if (GameHistory.Count > 1)
                    btWayBack.SetActive(true);
            }
            NotationPanel.Instance.UpdateNotation();
            if (state != GameState.PlayThrough)
                SaveGame();
        }

    }

    public void LikeEndTurn()
    {
        if (CheckIfGameIsFinished(false) == 1)
        {
            EndGame();
            return;
        }
        else
        {
            //ChangeActiveTeam();
        }
    }

    public static readonly int[,,] boardints =
    {
            {
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
            },
            {
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
            },
            {
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
            },
            {
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
                { 0,  1,  0,  1   },
                { 1 , 0 , 1  , 0    },
            },
        };


    public bool IsCheck { get; private set; }

    public int CheckIfGameIsFinished(bool inSearch)
    {
        IsCheck = false;

        Piece[] kingAttackingPieces = ActivePlayer.GetPieceAtackingOppositePiceOfType<King>();
        if (kingAttackingPieces.Length > 0)
        {
            IsCheck = true;

            ChessPlayer oppositePlayer = GetOpponentToPlayer(ActivePlayer);
            Piece attackedKing = oppositePlayer.GetPiecesOfType<King>().FirstOrDefault();

            oppositePlayer.RemoveMovesEnablingAttakOnPieceOfType<King>(ActivePlayer, attackedKing);

            int avaliableKingMoves = attackedKing.avaliableMoves.Count;

            if (avaliableKingMoves == 0)
            {
                bool canCoverKing = oppositePlayer.CanHidePieceFromAttack<King>(ActivePlayer);
                if (!canCoverKing)
                {
                    if (!inSearch)
                    {
                        //Move m = board.ChessController.GameHistory.Pop();
                        Move m = GameHistory.Pop();
                        if (!m.notation.EndsWith("++"))
                            m.notation += "++"; //Checkmate symbol
                        GameHistory.Push(m);
                        //board.ChessController.GameHistory.Push(m);
                    }
                    return 1;
                }
            }

            if (!inSearch) 
            {  // Add check plus sign
                //Move m = board.ChessController.GameHistory.Pop();
                Move m = GameHistory.Pop();
                if (!m.notation.EndsWith("+"))
                    m.notation += "+"; //Check symbol
                //board.ChessController.GameHistory.Push(m);
                GameHistory.Push(m);

                if (state != GameState.Init) 
                { 
                    UIManager.OnCheck();
                }
            }
        }

        // Check if 5-times the same position.  Draw will be forced!

        // not-active sufficiency  .... active suffiency...
        // Check if insufficient material 
        if (!SuffiencientMaterial(ActivePlayer))
            if (!SuffiencientMaterial(GetOpponentToPlayer(ActivePlayer)))
            {
                if (!inSearch)
                {
                    Move m = GameHistory.Pop();
                    if (!m.notation.EndsWith("="))
                        m.notation += "="; //Draw symbol
                    GameHistory.Push(m);
                }
                return 3;
            }
        return 0;
    }

    private bool SuffiencientMaterial(ChessPlayer player)
    {
        // 
        // Any Pawns? 1 is enough
        // Any Rooks? 1 is enough
        // Any Queens? 1 is enough
        // Knights (How many 2?)
        // Bishops (You need 2, but on opposite colors)
        bool sufficient = false;
        Piece[] pawns = player.GetPiecesOfType<Pawn>();
        if (pawns.Count() > 0)
            sufficient = true;
        else
        { //No pawns
            Piece[] rooks = player.GetPiecesOfType<Rook>();
            if (rooks.Count() > 0)
                sufficient = true;
            else //No Rooks
            {
                Piece[] queens = player.GetPiecesOfType<Queen>();
                if (queens.Count() > 0)
                    sufficient = true;
                else //No Queens either
                { // Ok lets see how many knights and bishops we have
                    Piece[] knights = player.GetPiecesOfType<Knight>();
                    Piece[] bishops = player.GetPiecesOfType<Bishop>();
                    int knightsbishCount = knights.Count() + bishops.Count();
                    switch (knightsbishCount)
                    {
                        case 2:
                            // We are dealing with just two pieces and the Kings.
                            if (bishops.Count() == 2) //oh oh we just have two bishops
                            { //Determine color of the square... of 0 and 1
                                if (boardints[bishops[0].occupiedSquare.x, bishops[0].occupiedSquare.y, bishops[0].occupiedSquare.z] !=
                                    boardints[bishops[1].occupiedSquare.x, bishops[1].occupiedSquare.y, bishops[1].occupiedSquare.z])
                                    sufficient = true; // The two bishops stand on different colors
                            }
                            else // OK, we are left with a Knight and a bishop passed, or two knights... I'm going to let two knights go here.
                                sufficient = true;
                            break;
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                        case 7:
                        case 8: // 3 or more... we are good!
                            sufficient = true;
                            break;
                    }
                }
            }
        } //Can you checkmate with two same color bishops and two kings?  i doubt it.?!?  The forking factor is huge with Knights. Endgames with just bishops? I guess I haven't seen enough of them.  There is a whole new game notion with having two-kings.
        //Yes it has been tested... All of the above are true cases in the standard-variant of the game.

        return sufficient;
    }

    /// <summary>
    /// Button only available only in two-player mode
    /// </summary>
    public void DeclareDraw()
    {
        DeclareDraw("");
    }

    public void DeclareDraw(string s)
    {
        SetGameState(GameState.Finished);

        Move m = GameHistory.Pop();
        m.notation += "= " + "\r\n" + "Draw Declared";
        GameHistory.Push(m);

        float wins = PlayerPrefs.GetFloat(Consts.PLAYER_WINS_COUNT, 0) + .5f;
        int gamesPlayed = PlayerPrefs.GetInt(Consts.PLAYER_GAME_COUNT, 0) + 1;

        PlayerPrefs.SetFloat(Consts.PLAYER_WINS_COUNT, wins);
        PlayerPrefs.SetInt(Consts.PLAYER_GAME_COUNT, gamesPlayed);

        UIManager.OnGameFinished("Draw" + s);
        SaveGame();
    }

    private void EndGame()
    {
        SetGameState(GameState.Finished);
        
        float wins = PlayerPrefs.GetFloat(Consts.PLAYER_WINS_COUNT, 0) + 1;
        int gamesPlayed = PlayerPrefs.GetInt(Consts.PLAYER_GAME_COUNT, 0) + 1;
        
        PlayerPrefs.SetFloat(Consts.PLAYER_WINS_COUNT, wins);
        PlayerPrefs.SetInt(Consts.PLAYER_GAME_COUNT, gamesPlayed);

        UIManager.OnGameFinished(ActivePlayer.team.ToString() + " won");
        SaveGame();
    }

    public void RestartGame()
    {
        if (!IsWhiteToMove && (gameType == GameType.Solo || gameType == GameType.AiWhite))
        { //Here most likely we need to move the board around...
            Vector3 pos = new Vector3(-2.981f, -15.0f, 0.0f);
            foreach (Camera c in Camera.allCameras)
                c.transform.RotateAround(pos, transform.up, -180.0f);
        }
        DestroyPieces();
        board.OnGameRestarted();
        WhitePlayer.OnGameRestarted();
        BlackPlayer.OnGameRestarted();
        StartNewGame();
    }

    public void UndoMove()
    {
        if (state == GameState.Init)
        {
            Debug.Log("Game inializing");
            return;
        }

        if (GameHistory.Count > 0)
        {
            Move m;
            if (((gameType == GameType.Ai) && state == GameState.Play) || ((gameType == GameType.AiWhite) && state == GameState.Play))
            {
                // Remove AI Move
                m = GameHistory.Pop();
                board.UndoMove(m, false, false);

                // Now remove the player's move
                m = GameHistory.Pop();
                board.UndoMove(m, false, false);
            }
            else if (state == GameState.AiSearch)
            {
                // In this situation, we need to remove the current move, before the AI plays.  And change the current player.
                aiController.CancelSearch();
                SetGameState(GameState.StopAI);
            }
            else //just remove 
            {
                m = GameHistory.Pop();
                board.UndoMove(m, true, false);
            }
        }
    }

    public void JustUndoMove(Move n)
    {
        Move m;
        m = GameHistory.Pop();
        board.UndoMove(m, true, false);
        board.MakeMove(n, false, false);
    }

    public void DestroyPieces()
    {
        DestroyTeamPieces(WhitePlayer);
        DestroyTeamPieces(BlackPlayer);
    }

    private void DestroyTeamPieces(ChessPlayer player)
    {
        foreach(Piece p in player.activePieces)
        {
            Destroy(p.gameObject);
        }
    }

    public bool IsWhiteToMove { get; private set; }

    public void ChangeActiveTeam()
    {
        ActivePlayer = ActivePlayer == WhitePlayer ? BlackPlayer : WhitePlayer;
        IsWhiteToMove = ActivePlayer == WhitePlayer;
    }

    private ChessPlayer GetOpponentToPlayer(ChessPlayer player)
    {
        return player == WhitePlayer ? BlackPlayer : WhitePlayer;
    }

    internal void OnPieceRemoved(Piece piece, bool inSearch)
    {
        ChessPlayer pieceOwner = (piece.team == TeamColor.White) ? WhitePlayer : BlackPlayer;
        pieceOwner.RemovePiece(piece, inSearch);
    }

    internal void RemoveMovesEnablingAttakOnPieceOfType<T>(Piece piece) where T : Piece
    {
        ActivePlayer.RemoveMovesEnablingAttakOnPieceOfType<T>(GetOpponentToPlayer(ActivePlayer), piece);
    }

    public void OnSaveGameButton()
    {
        if (state == GameState.Play) 
        {
            //popup dialog to ask with what name...
            renamePanel.Instance2.txFileName = ChessGameController.GameFileName;
            renamePanel.Instance2.Show();

            //SaveManager.Instance.SaveGame();
        }
        else
        {
            Debug.Log("Save unsupported in this state");
        }
    }


    void ISaveable.SaveData(GameSaveData data)
    {
        Debug.Log("Saving data");

        //data.GameHistory = GameHistory;

        if (GameHistory != null) 
        { 
            List<Move> gameMoves = new List<Move>(GameHistory);
            gameMoves.Reverse();
            data.moved = gameMoves;
        }
    }

    public void LoadData(GameSaveData data)
    {

    }
}


