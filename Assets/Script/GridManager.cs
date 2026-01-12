using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("1. CẤU HÌNH KÍCH THƯỚC")]
    [Range(1, 20)] public int width = 5;
    [Range(1, 20)] public int height = 5;
    public float cellSize = 1f;
    public float spacing = 0f;

    [Header("2. HIỂN THỊ")]
    public bool showGrid = true;
    public Color gridColor = Color.red;
    
    [Header("3. TẠO SÀN (Kéo Prefab vào đây)")]
    public GameObject tilePrefab; 

    private Dictionary<Vector2Int, GridPiece> piecesMap = new Dictionary<Vector2Int, GridPiece>();

    void Awake()
    {
        if (Application.isPlaying) Instance = this;
    }

    // --- THÊM MỚI: Tự động tạo sàn khi bấm Play ---
    void Start()
    {
        if (Application.isPlaying)
        {
            GenerateFloor(); // <--- TỰ ĐỘNG TẠO SÀN Ở ĐÂY
        }
    }

    // =========================================================
    // LOGIC CHECK BIÊN GIỚI (QUAN TRỌNG)
    // =========================================================
    
    // Hàm kiểm tra xem tọa độ có nằm trong Grid không
    public bool IsInBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
    }

    public bool IsCellEmpty(Vector2Int pos)
    {
        // 1. Nếu ra ngoài biên giới -> Coi như không trống (bị chặn)
        if (!IsInBounds(pos)) return false;

        // 2. Nếu trong biên giới -> Check xem có vật cản không
        return !piecesMap.ContainsKey(pos);
    }

    // ... (Các hàm Register, MovePiece giữ nguyên) ...
    public void RegisterPiece(GridPiece piece)
    {
        if (piecesMap.ContainsKey(piece.gridPos)) piecesMap.Remove(piece.gridPos);
        piecesMap[piece.gridPos] = piece;
    }

    public void MovePieceInMap(GridPiece piece, Vector2Int oldPos, Vector2Int newPos)
    {
        if (piecesMap.ContainsKey(oldPos) && piecesMap[oldPos] == piece)
            piecesMap.Remove(oldPos);
        piecesMap[newPos] = piece;
    }

    public GridPiece GetPieceAt(Vector2Int pos)
    {
        return piecesMap.ContainsKey(pos) ? piecesMap[pos] : null;
    }

    // ... (Các hàm chuyển đổi tọa độ giữ nguyên) ...
    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        float x = gridPos.x * (cellSize + spacing);
        float z = gridPos.y * (cellSize + spacing);
        return new Vector3(x, 0, z) + transform.position;
    }

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 local = worldPos - transform.position;
        int x = Mathf.RoundToInt(local.x / (cellSize + spacing));
        int y = Mathf.RoundToInt(local.z / (cellSize + spacing));
        return new Vector2Int(x, y);
    }

    // =========================================================
    // VISUALS
    // =========================================================
    [ContextMenu("Generate Floor Objects")]
    private void GenerateFloor()
    {
        // 1. Dọn dẹp sàn cũ (Logic cũ)
        Transform oldHolder = transform.Find("BoardHolder");
        if (oldHolder != null) 
        {
            if (Application.isPlaying) Destroy(oldHolder.gameObject);
            else DestroyImmediate(oldHolder.gameObject);
        }

        GameObject holder = new GameObject("BoardHolder");
        holder.transform.parent = transform;
        holder.transform.localPosition = Vector3.zero;

        // --- [MỚI] BƯỚC 2: QUÉT TẤT CẢ Ô NƯỚC ĐANG CÓ TRONG SCENE ---
        // Mục đích: Lập danh sách "danh sách đen" những tọa độ đã có nước để không xây sàn vào đó
        HashSet<Vector2Int> waterPositions = new HashSet<Vector2Int>();
        
        // Tìm tất cả các object có script WaterPiece
        WaterPiece[] waters = FindObjectsOfType<WaterPiece>();
        foreach (var w in waters)
        {
            // Quy đổi vị trí thế giới của ô nước sang tọa độ Grid (x, y)
            Vector2Int pos = WorldToGrid(w.transform.position);
            waterPositions.Add(pos);
        }

        // --- BƯỚC 3: TẠO SÀN (TRÁNH Ô NƯỚC RA) ---
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int currentPos = new Vector2Int(x, y);

                // [QUAN TRỌNG] Nếu vị trí này đã có nước -> BỎ QUA (continue)
                if (waterPositions.Contains(currentPos)) 
                {
                    continue; 
                }

                // Nếu không có nước -> Tạo sàn như bình thường
                Vector3 pos = GridToWorld(currentPos);
                pos.y -= 0.18f; // Điều chỉnh độ cao sàn (giữ nguyên thông số cũ của bạn)
                
                GameObject tile = Instantiate(tilePrefab, pos, Quaternion.identity);
                tile.transform.parent = holder.transform;
                tile.name = $"Tile_{x}_{y}";
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!showGrid) return;
        Gizmos.color = gridColor;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Gizmos.DrawWireCube(GridToWorld(new Vector2Int(x, y)), new Vector3(cellSize, 0.1f, cellSize));
            }
        }
        // Vẽ khung bao quanh
        Gizmos.color = Color.yellow;
        Vector3 min = GridToWorld(new Vector2Int(0, 0));
        Vector3 max = GridToWorld(new Vector2Int(width - 1, height - 1));
        Gizmos.DrawWireCube((min + max) / 2f, new Vector3(width * cellSize, 0.2f, height * cellSize));
    }
}