using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class NumBerBoardMaker_Editor : MonoBehaviour
{
    public GameObject numberPrefab;
    public float cellWidth = 1f;
    public float cellHeight = 1f;

    // 3×12 grid layout (American roulette order)
    private readonly int[,] gridNumbers = new int[,]
    {
        { 3,  6,  9, 12, 15, 18, 21, 24, 27, 30, 33, 36 }, // Top row
        { 2,  5,  8, 11, 14, 17, 20, 23, 26, 29, 32, 35 }, // Middle row
        { 1,  4,  7, 10, 13, 16, 19, 22, 25, 28, 31, 34 }  // Bottom row
    };

    private readonly string[,] gridColors = new string[,]
    {
        { "red",  "black",  "red", "red", "black", "red", "red", "black", "red", "red", "black", "red" }, // Top row
        { "black",  "red",  "black", "black", "red", "black", "black", "red", "black", "black", "red", "black" }, // Middle row
        { "red",  "black",  "red", "black", "black", "red", "red", "black", "red", "black", "black", "red" }  // Bottom row
    };
    private readonly int[] redNumbers =
    {
        1,3,5,7,9,12,14,16,18,19,21,23,25,27,30,32,34,36
    };

    [ContextMenu("Generate Grid")]
    public void GenerateGrid()
    {
        if (numberPrefab == null)
        {
            Debug.LogWarning("Assign numberPrefab first.");
            return;
        }

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            DestroyImmediate(transform.GetChild(i).gameObject);
#else
            Destroy(transform.GetChild(i).gameObject);
#endif
        }

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 12; col++)
            {
                int num = gridNumbers[row, col];
#if UNITY_EDITOR
                GameObject cell = (GameObject)PrefabUtility.InstantiatePrefab(numberPrefab, transform);
#endif
                cell.transform.localPosition = new Vector3(col * cellWidth, -row * cellHeight, 0);
                BetNum c = cell.GetComponent<BetNum>();
                c.Inititalize(gridNumbers[row, col], gridColors[row, col]);
                // Set number text
                var textMesh = cell.GetComponentInChildren<TextMesh>();
                if (textMesh != null)
                    textMesh.text = num.ToString();

                // Set color
                var renderer = cell.GetComponentInChildren<Renderer>();
                if (renderer != null)
                {
                    if (System.Array.Exists(redNumbers, r => r == num))
                        renderer.material.color = Color.red;
                    else
                        renderer.material.color = Color.black;
                }
            }
        }
    }
}
