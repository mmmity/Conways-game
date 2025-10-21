using UnityEngine;
using UnityEngine.SceneManagement;

public static class SandboxParametersVault
{

    public static int rows = 5;
    public static int columns = 5;
    public static bool randomInit = true;

    public static void Reset()
    {
        rows = 5;
        columns = 5;
        randomInit = true;
    }
}


public static class PvPParametersVault
{
    public static int rows = 5;
    public static int columns = 5;
    public static int winner = 0;
    public static int p1Score = 0;
    public static int p2Score = 0;
    public static void Reset()
    {
        rows = 5;
        columns = 5;
        winner = 0;
        p1Score = 0;
        p2Score = 0;
    }
}