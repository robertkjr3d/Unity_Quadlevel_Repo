using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.IO;

public class SavedGameFoundPanel : MonoBehaviour
{
    private void Awake()
    {
        //Find the last .json file in the directory..
        //GameObject temp = GameObject.Find("Saved Game Found Panel");
        //Transform houseTransform = temp.GetComponent<Transform>();

        Dropdown dd = GameObject.Find("Dropdown").GetComponent<Dropdown>();
        dd.options.Clear();
        var dirInfo = new DirectoryInfo(Application.persistentDataPath);
        //var myfile = (from f in dirInfo.GetFiles("*.json") orderby f.LastWriteTime descending select f).First();
        //string[] files = Directory.GetFiles(Application.persistentDataPath, "*.json");

        var files = dirInfo.GetFiles("*.json")
                                                  .OrderByDescending(f => f.LastWriteTime)
                                                  .ToList();
        List<string> filesList = new List<string>();
        foreach (FileInfo f in files)
        {
            if (f.Length > 20)
                filesList.Add(Path.GetFileNameWithoutExtension(f.Name));
        }
        //List<string> filesList = files.ToList();
        dd.AddOptions(filesList);

        //var myFile = Directory.GetFiles(Application.persistentDataPath, "*.json").OrderByDescending(f => f.lastwr).First();
        //fileName = myfile.FullName;

        //dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        //saveableObjects = new List<ISaveable>();

        //DontDestroyOnLoad(this);
    }

    public void OnResumeButton()
    {
        //Dropdown dd = GameObject.Find("Dropdown").GetComponent<Dropdown>();
        //ChessGameController.GameFileName = dd.;
    }
}
