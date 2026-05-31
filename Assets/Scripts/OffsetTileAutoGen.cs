using UnityEngine;
using UnityEngine.Tilemaps;

public class SubGridAutoGenerator : MonoBehaviour
{
    [Header("Tilemaps")]
    public Tilemap baseTilemap;
    public Tilemap subTilemap;

    [Header("Base terrain")]
    public TileBase grassTile;

    [Header("Sub-grid parts")]
    public TileBase cornerBL;
    public TileBase cornerBR;
    public TileBase cornerTL;
    public TileBase cornerTR;
    public TileBase edgeBottom;
    public TileBase edgeTop;
    public TileBase edgeLeft;
    public TileBase edgeRight;
    public TileBase full;

    [ContextMenu("Rebuild Sub Grid")]
    public void RebuildSubGrid()
    {
        subTilemap.ClearAllTiles();

        BoundsInt bounds = baseTilemap.cellBounds;

        for (int y = bounds.yMin - 1; y <= bounds.yMax; y++)
        {
            for (int x = bounds.xMin - 1; x <= bounds.xMax; x++)
            {
                Vector3Int p = new Vector3Int(x, y, 0);
                TileBase result = ResolveTile(p);

                if (result != null)
                    subTilemap.SetTile(p, result);
            }
        }
    }

    TileBase ResolveTile(Vector3Int p)
    {
        bool bl = IsGrass(p);
        bool br = IsGrass(p + new Vector3Int(1, 0, 0));
        bool tl = IsGrass(p + new Vector3Int(0, 1, 0));
        bool tr = IsGrass(p + new Vector3Int(1, 1, 0));

        int mask = 0;
        if (bl) mask |= 1;
        if (br) mask |= 2;
        if (tl) mask |= 4;
        if (tr) mask |= 8;

        switch (mask)
        {
            case 0: return null;
            case 1: return cornerBL;
            case 2: return cornerBR;
            case 4: return cornerTL;
            case 8: return cornerTR;
            case 3: return edgeBottom;
            case 12: return edgeTop;
            case 5: return edgeLeft;
            case 10: return edgeRight;
            case 15: return full;
            default: return null;
        }
    }

    bool IsGrass(Vector3Int pos)
    {
        return baseTilemap.GetTile(pos) == grassTile;
    }
}