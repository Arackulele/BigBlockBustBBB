using System.Collections.Generic;
using UnityEngine;

public class DiamondStage : Stage
{
    public override Rarity rarity { get => Rarity.Rare; }
    
    public override string name => "Sky with diamonds";

    public override string description() => "A diagonal with 5 or more blocks in it is also cleared.";

    public override double pointsmod => 1.35;

    public override Theme Theme { get => AssetLoader.Instance.DiamondStage_Theme; }

    public override List<Vector2Int> GetAdditionalClearableBlocks(bool[,] gridMap)
    {
        var clearableBlocks = new HashSet<Vector2Int>();
        if (gridMap == null)
            return new List<Vector2Int>();

        int width = gridMap.GetLength(0);
        int height = gridMap.GetLength(1);

        for (int startX = 0; startX < width; startX++)
        {
            CheckDiagonal(gridMap, startX, 0, 1, 1, clearableBlocks);
            CheckDiagonal(gridMap, startX, 0, -1, 1, clearableBlocks);
        }

        for (int startY = 1; startY < height; startY++)
        {
            CheckDiagonal(gridMap, 0, startY, 1, 1, clearableBlocks);
            CheckDiagonal(gridMap, width - 1, startY, -1, 1, clearableBlocks);
        }

        return new List<Vector2Int>(clearableBlocks);
    }

    private static void CheckDiagonal(bool[,] gridMap, int startX, int startY, int stepX, int stepY,
        HashSet<Vector2Int> clearableBlocks)
    {
        int width = gridMap.GetLength(0);
        int height = gridMap.GetLength(1);
        int x = startX;
        int y = startY;
        int runLength = 0;
        int runStartX = x;
        int runStartY = y;

        while (x >= 0 && x < width && y >= 0 && y < height)
        {
            if (gridMap[x, y])
            {
                if (runLength == 0)
                {
                    runStartX = x;
                    runStartY = y;
                }

                runLength++;
                if (runLength == 5)
                {
                    int clearX = runStartX;
                    int clearY = runStartY;
                    for (int i = 0; i < runLength; i++)
                    {
                        clearableBlocks.Add(new Vector2Int(clearX, clearY));
                        clearX += stepX;
                        clearY += stepY;
                    }
                }
                else if (runLength > 5)
                {
                    clearableBlocks.Add(new Vector2Int(x, y));
                }
            }
            else
            {
                runLength = 0;
            }

            x += stepX;
            y += stepY;
        }
    }
}
