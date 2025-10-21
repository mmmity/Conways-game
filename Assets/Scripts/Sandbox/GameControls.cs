using UnityEngine;

public class GameControls : MonoBehaviour
{

    public LifeGrid lifeGrid;
    public SandboxUI sandboxUI;

    void OnJump()
    {
        lifeGrid.onPause = !lifeGrid.onPause;
        sandboxUI.SwitchPauseResume();
        Debug.Log("Doing jump");
    }
}
