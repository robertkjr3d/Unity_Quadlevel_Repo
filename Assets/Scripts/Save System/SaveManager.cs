using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Config")]
    [SerializeField] string fileName = "saved.json";
    [SerializeField] bool loadOnStart = true;
    //Dropdown m_Dropdown;
    public Text TextBox;

    public GameSaveData GameData { get; private set; }
   
    private List<ISaveable> saveableObjects;

    private FileDataHandler dataHandler;

    private void Awake()
    {
        Instance = this;

        //Find the last .json file in the directory..
        //GameObject temp = GameObject.Find("SavedGameFoundPanel");
        //Transform houseTransform = temp.GetComponent<Transform>();

        //var dropdown = houseTransform.GetComponent<Dropdown>();
        //dropdown.options.Clear();
        var dirInfo = new DirectoryInfo(Application.persistentDataPath);
        var files2 = dirInfo.GetFiles("*.json")
                                                  .ToList();
        if (files2.Count > 0)
        {
            dirInfo = new DirectoryInfo(Application.persistentDataPath);
            var myfile = (from f in dirInfo.GetFiles("*.json") orderby f.LastWriteTime descending select f).First();
            string[] files = Directory.GetFiles(Application.persistentDataPath, "*.json");
            //List<string> filesList = files.ToList();
            //dropdown.AddOptions(filesList);

            //var myFile = Directory.GetFiles(Application.persistentDataPath, "*.json").OrderByDescending(f => f.lastwr).First();
            fileName = myfile.FullName;
            ChessGameController.GameFileName = fileName;
            initialize(fileName);
        }
        else
        {
            fileName = Application.persistentDataPath + "/" + "saved.json";
            ChessGameController.GameFileName = fileName;
            initialize(fileName);
        }

        DontDestroyOnLoad(this);
    }

    public void initialize(string fileName)
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        saveableObjects = new List<ISaveable>();
    }

    private void Start()
    {
        if (loadOnStart)
        {
            try
            {
                LoadGame();
            }
            catch { }
        }
    }

    public void NewGame(ChessGameController.GameType gameType, bool IsWhiteToMove, ChessGameController.GameState state, List<Move> gh)
    {
        GameData = new GameSaveData(gameType, IsWhiteToMove, state, gh);
    }

    public bool LoadGame()
    {
        bool data = true;
        Debug.Log("Trying to load game..");

        GameData = dataHandler.Load();

        if (GameData == null)
        {
            Debug.Log("No saved game was found");
            data = false;
        }
        return data;
    }

    public void SaveGame()
    {
        Debug.Log("Trying to save game..");
       
        foreach (ISaveable savedObject in saveableObjects)
        {
            savedObject.SaveData(GameData);
        }

        dataHandler.Save(GameData);
    }

    public void RegisterSaveable(ISaveable obj)
    {
        saveableObjects.Add(obj);
    }
}
