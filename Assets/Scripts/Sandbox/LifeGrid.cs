using UnityEngine;

public class LifeGrid : MonoBehaviour
{
    public GameObject gridPrefab;
    public float updatePeriod = 0.02f;
    float speedMultiplier = 0.2f;
    float currentTimer = 0f;
    public GameObject[,] gridArray;

    public GameObject mouldModel;

    public bool onPause = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void PauseSimulation()
    {
        onPause = true;
    }

    public void ResumeSimulation()
    {
        onPause = false;
    }

    public void SetSpeedMultiplier(float value)
    {
        speedMultiplier = value;
    }

    void Start()
    {
        gridArray = new GameObject[SandboxParametersVault.rows, SandboxParametersVault.columns];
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

        float oneWidth = allWidth / SandboxParametersVault.columns;
        float oneHeight = allHeight / SandboxParametersVault.rows;

        Renderer prefabRenderer = gridPrefab.GetComponent<Renderer>();
        float prefabWidth = prefabRenderer.bounds.size.x;
        float prefabHeight = prefabRenderer.bounds.size.z;
        Vector3 prefabNextScale = new Vector3(oneWidth / prefabWidth, 1, oneHeight / prefabHeight);

        for (int i = 0; i < SandboxParametersVault.rows; i++)
        {
            for (int j = 0; j < SandboxParametersVault.columns; ++j)
            {
                GameObject obj = Instantiate(gridPrefab, position + new Vector3(oneWidth * (j - (SandboxParametersVault.columns / 2f) + 0.5f), 0.1f, oneHeight * (i - (SandboxParametersVault.rows / 2f) + 0.5f)), Quaternion.identity);
                obj.transform.SetParent(gameObject.transform);
                obj.transform.localScale = Vector3.Scale(obj.transform.localScale, prefabNextScale);
                obj.GetComponent<LifeCell>().x = i;
                obj.GetComponent<LifeCell>().y = j;
                obj.GetComponent<LifeCell>().parentGrid = this;
                gridArray[i, j] = obj;
            }
        }
    }

    void DoUpdate()
    {
        if (onPause) return;

        for (int i = 0; i < SandboxParametersVault.rows; i++)
        {
            for (int j = 0; j < SandboxParametersVault.columns; j++)
            {
                gridArray[i, j].GetComponent<LifeCell>().DoUpdate();
            }
        }

        for (int i = 0; i < SandboxParametersVault.rows; i++)
        {
            for (int j = 0; j < SandboxParametersVault.columns; j++)
            {
                gridArray[i, j].GetComponent<LifeCell>().ResetState();
            }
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
}
