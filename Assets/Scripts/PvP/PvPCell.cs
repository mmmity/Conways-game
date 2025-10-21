using UnityEngine;

public class PvPCell : MonoBehaviour
{
    public Color deadColor;
    public Color p1Color;
    public Color p2Color;
    public int team = 0;
    public int nextTeam = 0;
    public int x = 0;
    public int y = 0;
    public PvPGrid parentGrid;
    bool isHovered = false;

    void Start()
    {
        ResetState();
    }
    public void DoUpdate()
    {
        Vector3Int neighbors = CalcNeighbors();

        // Debug.Log(neighbors.x + " dead, " + neighbors.y + " team 1, " + neighbors.z + " team 2");

        if (team != 0 && (neighbors.x > 6 || neighbors.x < 5))
        {
            nextTeam = 0;
        }

        if (team == 0 && neighbors.x == 5)
        {
            nextTeam = neighbors.y > neighbors.z ? 1 : 2;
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
        if (parentGrid.active || team != 0) return;

        nextTeam = parentGrid.currentPlayerTurn;
        parentGrid.currentPlayerTurn = 3 - parentGrid.currentPlayerTurn;

        ResetState();
    }

    public void ResetState()
    {
        if (team == 1) parentGrid.player1Score--;
        else if (team == 2) parentGrid.player2Score--;

        team = nextTeam;

        if (team == 1) parentGrid.player1Score++;
        else if (team == 2) parentGrid.player2Score++;

        Color currentColor = deadColor;
        
        switch (team)
        {
            case 0:
                currentColor = deadColor;
                break;
            case 1:
                currentColor = p1Color;
                break;
            case 2:
                currentColor = p2Color;
                break;
        }

        if (isHovered) {
            currentColor.r += 0.1f;
            currentColor.b += 0.1f;
            currentColor.g += 0.1f;
        }

        gameObject.GetComponent<Renderer>().material.color = currentColor;
    }
    
    Vector3Int CalcNeighbors()
    {
        int[] outArray = new int[3];

        if (x > 0) outArray[parentGrid.gridArray[x - 1, y].GetComponent<PvPCell>().team]++;
        else outArray[0]++;
        if (x > 0 && y > 0) outArray[parentGrid.gridArray[x - 1, y - 1].GetComponent<PvPCell>().team]++;
        else outArray[0]++;
        if (y > 0) outArray[parentGrid.gridArray[x, y - 1].GetComponent<PvPCell>().team]++;
        else outArray[0]++;
        if (x < PvPParametersVault.rows - 1) outArray[parentGrid.gridArray[x + 1, y].GetComponent<PvPCell>().team]++;
        else outArray[0]++;
        if (x < PvPParametersVault.rows - 1 && y > 0) outArray[parentGrid.gridArray[x + 1, y - 1].GetComponent<PvPCell>().team]++;
        else outArray[0]++;
        if (x < PvPParametersVault.rows - 1 && y < PvPParametersVault.columns - 1) outArray[parentGrid.gridArray[x + 1, y + 1].GetComponent<PvPCell>().team]++;
        else outArray[0]++;
        if (x > 0 && y < PvPParametersVault.columns - 1) outArray[parentGrid.gridArray[x - 1, y + 1].GetComponent<PvPCell>().team]++;
        else outArray[0]++;
        if (y < PvPParametersVault.columns - 1) outArray[parentGrid.gridArray[x, y + 1].GetComponent<PvPCell>().team]++;
        else outArray[0]++;

        return new Vector3Int(outArray[0], outArray[1], outArray[2]);
    }
}
