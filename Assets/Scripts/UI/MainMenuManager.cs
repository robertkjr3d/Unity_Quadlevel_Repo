using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] CanvasGroup statsPanel;
    [SerializeField] CanvasGroup helpPanel;
    [SerializeField] CanvasGroup aboutPanel;
    [SerializeField] CanvasGroup settingsPanel;
    [SerializeField] CanvasGroup savedGameFoundPanel;

    public void Start()
    {
        //SaveManager.Instance.LoadGame();
        var dirInfo = new DirectoryInfo(Application.persistentDataPath);
        var files = dirInfo.GetFiles("*.json")
//                                                  .OrderByDescending(f => f.LastWriteTime)
                                                  .ToList();
        if (files.Count == 0)
        {
            savedGameFoundPanel.gameObject.SetActive(false);
            return;
        }

        if (SaveManager.Instance.GameData != null)
        {
            if (SaveManager.Instance.GameData.moved != null) 
            { 
                Debug.Log("Saved Game found");
                if (files.Count > 0)
                    OnSavedGameFound();
            }
        }
    }

    public void OnLoadGamesButton()
    {
        ChessGameController.initDone = false;
        Start();
    }
    
    public void Awake()
    {
        var bt = GameObject.Find("Load Games");
        bt.SetActive(false);
        QualitySettings.vSyncCount = 0;  // VSync must be disabled
        Application.targetFrameRate = 8;        
    }

    public void OnPlaySoloButton()
    {
        ChessGameController.gameType = ChessGameController.GameType.Solo;
        List<Move> mb = new List<Move>();
        SaveManager.Instance.NewGame(ChessGameController.gameType, true, ChessGameController.GameState.WaitingForInput, mb);
        SceneManager.LoadScene("Main");
    }

    public void OnPlayVsAIButton()
    {
        ChessGameController.gameType = ChessGameController.GameType.Ai;
        List<Move> mb = new List<Move>();
        SaveManager.Instance.NewGame(ChessGameController.gameType, true, ChessGameController.GameState.WaitingForInput, mb);
        SceneManager.LoadScene("Main");
    }

    public void OnPlayVsAIWhiteButton()
    {
        ChessGameController.gameType = ChessGameController.GameType.AiWhite;
        List<Move> mb = new List<Move>();
        SaveManager.Instance.NewGame(ChessGameController.gameType, true, ChessGameController.GameState.AiSearch, mb);
        SceneManager.LoadScene("Main");
    }

    public void OnResumeSavedGameButton()
    {
        //find your dropdown object
        Dropdown dd = GameObject.Find("Dropdown").GetComponent<Dropdown>();
        //get the selected index
        int menuIndex = dd.GetComponent<Dropdown>().value;
        //get all options available within this dropdown menu
        List<Dropdown.OptionData> menuOptions = dd.GetComponent<Dropdown>().options;
        ChessGameController.GameFileName = Application.persistentDataPath + "/" + menuOptions[menuIndex].text + ".json";

        //get the string value of the selected index
        //string value = menuOptions[menuIndex].text;
        if (SaveManager.Instance.LoadGame())
        {
            ChessGameController.initDone = false;
            if (SaveManager.Instance.GameData.GameTypeing == "Ai")
                ChessGameController.gameType = ChessGameController.GameType.Ai;
            if (SaveManager.Instance.GameData.GameTypeing == "Solo")
                ChessGameController.gameType = ChessGameController.GameType.Solo;
            if (SaveManager.Instance.GameData.GameTypeing == "AiWhite")
                ChessGameController.gameType = ChessGameController.GameType.AiWhite;
            var myStack = new Stack<Move>(SaveManager.Instance.GameData.moved);
            //Stack<Move> rev = new Stack<Move>();
            //while (myStack.Count != 0)
                //rev.Push(myStack.Pop());
            ChessGameController.GameHistory = myStack;
        }
        SceneManager.LoadScene("Main");
    }

    public void OnCancelSavedGameButton()
    {
        //this.gameObject.SetActive(false);
        string original = ChessGameController.GameFileName;
        string filename = original;
        while (File.Exists(filename))
        {
            filename = Path.GetFileNameWithoutExtension(original) + RandomString() + ".json";
            ChessGameController.GameFileName = Application.persistentDataPath + "/" + filename;
        }
        ChessGameController.GameHistory = new Stack<Move>();
        savedGameFoundPanel.gameObject.SetActive(false);
        //SaveManager.Instance.gameObject.SetActive(false);
        //SaveManager.Instance.Cancelb();
    }

    public string RandomString()
    {
        string myString = "";
        const string glyphs = "abcdefghijklmnopqrstuvwxyz0123456789"; //add the characters you want
        //Then after declaring your string variable(here myString), do this:

        int charAmount = Random.Range(1, 3); //set those to the minimum and maximum length of your string
        for (int i = 0; i < charAmount; i++)
        {
            myString += glyphs[Random.Range(0, glyphs.Length)];
        }
        return myString;
    }

    public void OnStatsButton()
    {
        Debug.Log("OnStatsButton");
        statsPanel.gameObject.SetActive(true);
    }

    public void OnHelpButton()
    {
        Debug.Log("OnHelpButton");
        //helpPanel.gameObject.SetActive(true);

    }

    public void OnAboutButton()
    {
        Debug.Log("OnAboutButton");
        aboutPanel.gameObject.SetActive(true);
    }

    public void OnSettingsButton()
    {
        Debug.Log("OnSettingsButton");
        settingsPanel.gameObject.SetActive(true);
    }

    public void OnExitButton()
    {
        Debug.Log("OnExitButton");
        Application.Quit();
    }

    public void OnSavedGameFound()
    {
        if (!ChessGameController.initDone)
            savedGameFoundPanel.gameObject.SetActive(true);
    }
}
