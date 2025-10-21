using UnityEngine;
using UnityEngine.SceneManagement; 
public class PvPPrep : MonoBehaviour
{
    public void OnRowsChange(float value)
    {
        PvPParametersVault.rows = Mathf.RoundToInt(value);
    }

    public void OnColumnsChange(float value)
    {
        PvPParametersVault.columns = Mathf.RoundToInt(value);
    }

    public void OnWinnerChange(int value)
    {
        PvPParametersVault.winner = value;
    }

    public void MoveOn()
    {
        SceneManager.LoadScene("PvP");
    }
}