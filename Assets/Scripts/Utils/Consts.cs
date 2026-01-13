using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics.Contracts;

public static class Consts
{
    public static readonly string PLAYER_WINS_COUNT = "PLAYER_WINS_COUNT";
    public static readonly string PLAYER_GAME_COUNT = "PLAYER_GAME_COUNT";

    public static readonly string SOUND_SETTING = "SOUND_SETTING";

    public static Stack<T> Clone<T>(this Stack<T> stack)
    {
        Contract.Requires(stack != null);
        return new Stack<T>(new Stack<T>(stack));
    }
}
