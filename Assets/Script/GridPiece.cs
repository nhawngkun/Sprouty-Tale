using UnityEngine;

public enum GridPieceType 
{ 
    None, 
    Player, 
    Wall, 
    Chest, 
    Sprout, 
    Pot, 
    Enemy,
    Flower,
    Water // <--- THÊM MỚI VÀO ĐÂY
}

[ExecuteInEditMode]
public class GridPiece : MonoBehaviour
{
    // ... (Giữ nguyên code cũ của GridPiece) ...
    public Vector2Int gridPos;
    public GridPieceType pieceType;
    protected GridManager manager;
    public virtual bool CanBeJumpedOver => false; 

    protected virtual void Start()
    {
        if (Application.isPlaying)
        {
            manager = GridManager.Instance;
            if (manager != null)
            {
                gridPos = manager.WorldToGrid(transform.position);
                transform.position = manager.GridToWorld(gridPos);
                manager.RegisterPiece(this);
            }
        }
    }

    // ... (Giữ nguyên phần Update snap grid) ...
    void Update()
    {
        if (!Application.isPlaying && transform.hasChanged)
        {
            if (manager == null) manager = FindObjectOfType<GridManager>();
            if (manager != null)
            {
                gridPos = manager.WorldToGrid(transform.position);
                Vector3 snapPos = manager.GridToWorld(gridPos);
                transform.position = new Vector3(snapPos.x, transform.position.y, snapPos.z);
            }
        }
    }
}