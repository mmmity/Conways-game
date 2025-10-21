using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowSliderValue : MonoBehaviour
{
    public int textIntValue = 5;

    void Start()
    {
        TextMeshProUGUI textMesh = gameObject.GetComponent<TextMeshProUGUI>();
        textMesh.text = textIntValue.ToString();
    }
    public void OnSliderValueChange(float value)
    {
        textIntValue = Mathf.RoundToInt(value);
        TextMeshProUGUI textMesh = gameObject.GetComponent<TextMeshProUGUI>();
        textMesh.text = textIntValue.ToString();
    }
}
