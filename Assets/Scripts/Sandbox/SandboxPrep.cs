using UnityEngine;
using UnityEngine.SceneManagement; 
public class SandboxPrep : MonoBehaviour
{
    public void OnRowsChange(float value)
    {
        SandboxParametersVault.rows = Mathf.RoundToInt(value);
    }

    public void OnColumnsChange(float value)
    {
        SandboxParametersVault.columns = Mathf.RoundToInt(value);
    }

    public void OnRandomInitChange(bool value)
    {
        SandboxParametersVault.randomInit = value;
    }

    public void MoveOn()
    {
        SceneManager.LoadScene("Sandbox");
    }
}