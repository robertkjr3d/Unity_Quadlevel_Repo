using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveable
{
    void SaveData(GameSaveData data);
    void LoadData(GameSaveData data);
}
