
using UnityEngine;
using System;

public class SamuraiManager : MonoBehaviour
{
    public static event Action OnSamuraiComplete;

    public int solveCount = 0;
    public bool isSolved = false;

    public void SamuraiSolved()
    {
        if (isSolved)
            return;

        solveCount++;

        if (solveCount == 4)
        {
            isSolved = true;
            OnSamuraiComplete?.Invoke();
        }
    }
}
