using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

class PvPResults : MonoBehaviour
{
    public TextMeshProUGUI finalMessage;
    public TextMeshProUGUI p1Score;
    public TextMeshProUGUI p2Score;

    void Start()
    {
        if (PvPParametersVault.winner == 0)
        {
            finalMessage.text = "It is a draw!";
        }
        else
        {
            finalMessage.text = "Player " + PvPParametersVault.winner + " wins!";
        }
        p1Score.text = PvPParametersVault.p1Score.ToString();
        p2Score.text = PvPParametersVault.p2Score.ToString();
    }
    public void MainMenu()
    {
        PvPParametersVault.Reset();
        SceneManager.LoadScene("Menu");
    }
}