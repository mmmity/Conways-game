using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PvPGrid : MonoBehaviour
{
    public GameObject gridPrefab;
    public float updatePeriod = 0.02f;
    float speedMultiplier = 0.2f;
    float currentTimer = 0f;
    public GameObject[,] gridArray;

    public int currentPlayerTurn = 1;
    public int player1Score = 0;
    public int player2Score = 0;

    public bool active = false;
    public TextMeshProUGUI errorMessage;

    public void StartSimulation()
    {
        if (active)
        {
            errorMessage.text = "Simulation already in progress";
            return;
        }
        if (player1Score != player2Score)
        {
            errorMessage.text = "Player scores should be equal";
            return;
        }
        if (player1Score == 0)
        {
            errorMessage.text = "You should put some cells here";
            return;
        }
        active = true;
    }

    public void SetSpeedMultiplier(float value)
    {
        speedMultiplier = value;
    }

    void Start()
    {
        gridArray = new GameObject[PvPParametersVault.rows, PvPParametersVault.columns];
        if (gridPrefab)
        {
            GenerateGrid();
        }
        else
        {
            Debug.LogError("Missing grid prefab");
        }
    }

    void GenerateGrid()
    {
        Renderer renderer = GetComponent<Renderer>();
        float allWidth = renderer.bounds.size.x;
        float allHeight = renderer.bounds.size.z;
        Vector3 position = gameObject.transform.position;

        float oneWidth = allWidth / PvPParametersVault.columns;
        float oneHeight = allHeight / PvPParametersVault.rows;

        Renderer prefabRenderer = gridPrefab.GetComponent<Renderer>();
        float prefabWidth = prefabRenderer.bounds.size.x;
        float prefabHeight = prefabRenderer.bounds.size.z;
        Vector3 prefabNextScale = new Vector3(oneWidth / prefabWidth, 1, oneHeight / prefabHeight);

        for (int i = 0; i < PvPParametersVault.rows; i++)
        {
            for (int j = 0; j < PvPParametersVault.columns; ++j)
            {
                GameObject obj = Instantiate(gridPrefab, position + new Vector3(oneWidth * (j - (PvPParametersVault.columns / 2f) + 0.5f), 0.1f, oneHeight * (i - (PvPParametersVault.rows / 2f) + 0.5f)), Quaternion.identity);
                obj.transform.SetParent(gameObject.transform);
                obj.transform.localScale = Vector3.Scale(obj.transform.localScale, prefabNextScale);
                obj.GetComponent<PvPCell>().x = i;
                obj.GetComponent<PvPCell>().y = j;
                obj.GetComponent<PvPCell>().parentGrid = this;
                gridArray[i, j] = obj;
            }
        }
    }

    void DoUpdate()
    {
        if (!active) return;

        for (int i = 0; i < PvPParametersVault.rows; i++)
        {
            for (int j = 0; j < PvPParametersVault.columns; j++)
            {
                gridArray[i, j].GetComponent<PvPCell>().DoUpdate();
            }
        }

        for (int i = 0; i < PvPParametersVault.rows; i++)
        {
            for (int j = 0; j < PvPParametersVault.columns; j++)
            {
                gridArray[i, j].GetComponent<PvPCell>().ResetState();
            }
        }

        if (player1Score == 0 || player2Score == 0)
        {
            EndSimulation();
        }
    }

    void Update()
    {
        currentTimer += Time.deltaTime;
        if (currentTimer >= updatePeriod / speedMultiplier)
        {
            currentTimer = 0f;
            DoUpdate();
        }
    }
    
    public void EndSimulation()
    {
        if (!active)
        {
            errorMessage.text = "Simulation not yet begun";
            return;
        }

        if (player1Score == player2Score)
        {
            PvPParametersVault.winner = 0;
        }
        else if (player1Score > player2Score)
        {
            PvPParametersVault.winner = 1;
        }
        else
        {
            PvPParametersVault.winner = 2;
        }

        PvPParametersVault.p1Score = player1Score;
        PvPParametersVault.p2Score = player2Score;
        
        SceneManager.LoadScene("PvPResults");
    }
}
