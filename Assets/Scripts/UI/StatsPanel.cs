using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatsPanel : MonoBehaviour
{
    [SerializeField] Text winsText;
    [SerializeField] Text gamesPlayedText;
    [SerializeField] Text winPercent;

    private void Awake()
    {
        int wins = PlayerPrefs.GetInt(Consts.PLAYER_WINS_COUNT, 0);
        int games = PlayerPrefs.GetInt(Consts.PLAYER_GAME_COUNT, 0);

        float winRate = 0f;
        if (games > 0 && wins > 0) 
            winRate = (float) games / wins;

        gamesPlayedText.text = "Games played " + games;
        winsText.text = "Wins " + wins;
        winPercent.text = "Win percentage " + winRate.ToString("N2") + "%";
    }
}
