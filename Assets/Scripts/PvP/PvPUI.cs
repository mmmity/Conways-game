using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PvPUI : MonoBehaviour
{
    public TextMeshProUGUI p1Score;
    public TextMeshProUGUI p2Score;

    public PvPGrid grid;

    void Update()
    {
        p1Score.text = grid.player1Score.ToString();
        p2Score.text = grid.player2Score.ToString();
    }
}
