using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class WordSearchGenerator : MonoBehaviour
{
    public GameObject letterPrefab;     // GridSquare prefab
    public Transform gridParent;        // WordsGrid
    public int rows = 12;
    public int columns = 10;

    // ARRASTE TODAS AS 26 LETRINHAS AQUI NO INSPECTOR!!!
    [Header("Arraste todas as 26 letras (A até Z) aqui:")]
    public List<Sprite> alphabetSprites = new List<Sprite>();

    private void Start()
    {
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        // Limpa tudo
        foreach (Transform child in gridParent)
            Destroy(child.gameObject);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                GameObject obj = Instantiate(letterPrefab, gridParent);
                Image img = obj.GetComponent<Image>();

                // Pega uma letra aleatória da lista que você arrastou
                int randomIndex = Random.Range(0, alphabetSprites.Count);
                img.sprite = alphabetSprites[randomIndex];
            }
        }

        Canvas.ForceUpdateCanvases();
    }
}