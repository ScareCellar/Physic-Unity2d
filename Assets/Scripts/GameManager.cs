using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int pointTotal = 0;

    [SerializeField]
    TextMeshProUGUI textMesh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textMesh.text = pointTotal.ToString("0000");
    }
    
    public void AddPoints(int points)
    {
        pointTotal += points;
    }

    private int GetPoints()
    {
        return pointTotal;
    }
}
