using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] Text soundButtonText;

    private void Awake()
    {
        string soundStatus = PlayerPrefs.GetString(Consts.SOUND_SETTING, "ON");

        soundButtonText.text = "SOUND " + soundStatus;
    }

    public void OnSoundButton()
    {
        string soundStatus = PlayerPrefs.GetString(Consts.SOUND_SETTING, "ON");
        if (soundStatus == "ON")
        {
            soundStatus = "OFF";
        }
        else
        {
            soundStatus = "ON";
        }

        soundButtonText.text = "SOUND " + soundStatus;

        PlayerPrefs.SetString(Consts.SOUND_SETTING, soundStatus);
    }
}
