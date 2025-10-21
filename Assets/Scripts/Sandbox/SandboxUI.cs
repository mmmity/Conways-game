using UnityEngine;
using UnityEngine.SceneManagement;

public class SandboxUI : MonoBehaviour
{
    public Transform SwitchingButton1;
    public Transform SwitchingButton2;

    public void MainMenu()
    {
        SandboxParametersVault.Reset();
        SceneManager.LoadScene("Menu");
    }

    public void SwitchPauseResume()
    {
        Vector3 tmp = SwitchingButton1.position;
        SwitchingButton1.position = SwitchingButton2.position;
        SwitchingButton2.position = tmp;
    }
}
