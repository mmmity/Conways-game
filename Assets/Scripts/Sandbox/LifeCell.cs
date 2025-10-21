using UnityEngine;

public class LifeCell : MonoBehaviour
{
    public Color deadColor;
    public Color aliveColor;
    public bool isAlive = false;
    public bool nextState = false;
    public int team = 0;
    public int nextTeam = 0;
    public int x = 0;
    public int y = 0;
    public LifeGrid parentGrid;
    bool isHovered = false;

    void Start()
    {
        if (SandboxParametersVault.randomInit)
        {
            nextState = Random.Range(0, 2) == 1;
        }
        ResetState();
    }
    public void DoUpdate()
    {
        int aliveNeighbors = CalcAliveNeighbors();
        if (isAlive && (aliveNeighbors < 2 || aliveNeighbors > 3))
        {
            nextState = false;
        }

        if (!isAlive && aliveNeighbors == 3)
        {
            nextState = true;
        }
    }

    public void OnMouseEnter()
    {
        isHovered = true;
        ResetState();
    }

    public void OnMouseExit()
    {
        isHovered = false;
        ResetState();
    }

    public void OnMouseDown()
    {
        if (!parentGrid.onPause) return;
        nextState = !isAlive;
        ResetState();
        Debug.Log("Pressed on something");
    }

    public void ResetState()
    {
        isAlive = nextState;
        Color currentColor = deadColor;
        if (isAlive) currentColor = aliveColor;

        if (isHovered) {
            currentColor.r += 0.1f;
            currentColor.b += 0.1f;
            currentColor.g += 0.1f;
        }

        gameObject.GetComponent<Renderer>().material.color = currentColor;
    }
    
    int CalcAliveNeighbors()
    {
        int aliveNeighbors = 0;
        if (x > 0 && parentGrid.gridArray[x - 1, y].GetComponent<LifeCell>().isAlive) aliveNeighbors++;
        if (x > 0 && y > 0 && parentGrid.gridArray[x - 1, y - 1].GetComponent<LifeCell>().isAlive) aliveNeighbors++;
        if (y > 0 && parentGrid.gridArray[x, y - 1].GetComponent<LifeCell>().isAlive) aliveNeighbors++;
        if (x < SandboxParametersVault.rows - 1 && parentGrid.gridArray[x + 1, y].GetComponent<LifeCell>().isAlive) aliveNeighbors++;
        if (x < SandboxParametersVault.rows - 1 && y > 0 && parentGrid.gridArray[x + 1, y - 1].GetComponent<LifeCell>().isAlive) aliveNeighbors++;
        if (x < SandboxParametersVault.rows - 1 && y < SandboxParametersVault.columns - 1 && parentGrid.gridArray[x + 1, y + 1].GetComponent<LifeCell>().isAlive) aliveNeighbors++;
        if (x > 0 && y < SandboxParametersVault.columns - 1 && parentGrid.gridArray[x - 1, y + 1].GetComponent<LifeCell>().isAlive) aliveNeighbors++;
        if (y < SandboxParametersVault.columns - 1 && parentGrid.gridArray[x, y + 1].GetComponent<LifeCell>().isAlive) aliveNeighbors++;

        return aliveNeighbors;
    }
}
