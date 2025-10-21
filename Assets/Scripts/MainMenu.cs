using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void RunSandbox()
    {
        SceneManager.LoadScene("SandboxPreparation");
    }

    public void RunPvP()
    {
        SceneManager.LoadScene("PvPPreparation");
    }

    public void Exit()
    {
        Application.Quit();
    }
}
