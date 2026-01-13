using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;


public class renamePanel : MonoBehaviour
{
    public static renamePanel Instance2 { get; private set; }

    //public Dropdown dropdown;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] Text txf;
    public string txFileName = "";
    //public bool showing = false;
    private InputField inputfield;
    //Action<bool> action;

    // Start is called before the first frame update
    void Start()
    {
        //txf.text = txFileName;
        //txf.text = ChessGameController.GameFileName;
    }

    // Update is called once per frame
    void Update()
    {
        Instance2 = this;
    }

    public void Awake()
    {
        inputfield = transform.Find("txf").GetComponent<InputField>();
        //if (!showing)
          //  txf.text = Path.GetFileNameWithoutExtension(ChessGameController.GameFileName);
    }

    public void Show()
    {
        //this.action = action;
        inputfield.text = Path.GetFileNameWithoutExtension(ChessGameController.GameFileName);
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        //showing = true;
    }

    public void Hide()
    {
        //showing = false;
        string filename = txf.text + ".json";
        ChessGameController.GameFileName = Application.persistentDataPath + "/" + filename;

        List<ISaveable> saveableObjects = new List<ISaveable>();
        FileDataHandler dataHandler = new FileDataHandler(Application.persistentDataPath, filename);

        GameSaveData GameData = dataHandler.Load();
        foreach (ISaveable savedObject in saveableObjects)
        {
            savedObject.SaveData(GameData);
        }

        dataHandler.Save(GameData);

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

}
