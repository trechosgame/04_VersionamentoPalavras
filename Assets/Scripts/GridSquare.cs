using UnityEngine;

public class GridSquare : MonoBehaviour
{
    public int row, col;

    public void SetPosition(int r, int c)
    {
        row = r;
        col = c;
    }
}