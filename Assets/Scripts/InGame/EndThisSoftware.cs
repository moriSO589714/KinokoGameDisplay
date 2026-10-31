using System;
using UnityEngine;

public static class EndThisSoftware
{
    public static void DoEnd()
    {
# if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
# endif
    }
}
