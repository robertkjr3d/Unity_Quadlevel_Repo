using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardIndex : MonoBehaviour
{
    [SerializeField] int boardIndex;

    public int GetIndex()
    {
        return boardIndex;
    }
}
