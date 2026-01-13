using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

[System.Serializable]
public class FileDataHandler
{
    private string dataPath = "";
    private string filename = "";

    public FileDataHandler(string dataPath, string filename)
    {
        this.dataPath = dataPath;
        this.filename = filename;
    }

    public GameSaveData Load()
    {
        //string fullPath = Path.Combine(dataPath, filename);
        string fullPath = Path.Combine(dataPath, ChessGameController.GameFileName);

        GameSaveData loadedData = null;
        
        if (File.Exists(fullPath))
        {
            try
            {
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                        //JsonSerializer serializer = new JsonSerializer();
                        //loadedData = (GameSaveData)serializer.Deserialize(reader, typeof(GameSaveData));
                    }
                }

                loadedData = JsonUtility.FromJson<GameSaveData>(dataToLoad);
            }
            catch (Exception e)
            {
                Debug.LogError("Error when loading data from file: " + fullPath + "\n" + e);
            }
        }

        return loadedData;
    }

    public void Save(GameSaveData data)
    {
        //string fullPath = Path.Combine(dataPath, filename);
        string fullPath = Path.Combine(dataPath, ChessGameController.GameFileName);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            string dataToStore = JsonUtility.ToJson(data, true);

            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Error when trying to save data to file: " + fullPath + "\n" + e);
        }
    }
}
