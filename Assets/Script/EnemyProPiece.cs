using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class EnemyProPiece : JumpablePiece, IEnemy
{
    [Header("Cài đặt Di chuyển")]
    public float moveSpeed = 0.3f;
    
    [Header("Kéo Object vào đây")]
    public GameObject enemyVisual;
    public GameObject flowerVisual;
    public GameObject vfx;
    
    private bool isGrown = false;
    private bool isMoving = false;
    private PlayerGridController player;

    protected override void Start() 
    { 
        pieceType = GridPieceType.Enemy; 
        base.Start();
        
        player = FindObjectOfType<PlayerGridController>();
        
        if (enemyVisual != null) enemyVisual.SetActive(true);
        if (flowerVisual != null) flowerVisual.SetActive(false);
        if (vfx != null) vfx.SetActive(false);
    }

    public override bool CanBeJumpedOver => !isGrown;

    public override void OnJumpOver(PlayerGridController player)
    {
        if (isGrown) return;

        Debug.Log("💥 Enemy Pro biến thành hoa!");
        isGrown = true;

        // ✅ THÊM ĐIỂM KHI GIẾT ENEMY PRO
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(GameManager.Instance.pointsPerEnemy);
        }

        if (vfx != null)
        {
            vfx.SetActive(true);
            DOVirtual.DelayedCall(1.0f, () => 
            {
                if (vfx != null) vfx.SetActive(false);
            });
        }

        DOVirtual.DelayedCall(0.2f, () => 
        {
            if (enemyVisual != null) enemyVisual.SetActive(false);
            
            if (flowerVisual != null)
            {
                flowerVisual.SetActive(true);
                flowerVisual.transform.localScale = Vector3.zero;
                flowerVisual.transform.DOScale(0.125f, 0.12f).SetEase(Ease.OutBack);
            }

            pieceType = GridPieceType.Flower;
        });
    }

    public void OnHit()
    {
        if (isGrown && flowerVisual != null)
            flowerVisual.transform.DOPunchRotation(new Vector3(15, 0, 15), 0.3f);
    }

    public void TryMoveTowardsPlayer()
    {
        if (isGrown)
        {
            NotifyPlayerFinished();
            return;
        }

        if (isMoving)
        {
            return;
        }

        if (player == null)
        {
            player = FindObjectOfType<PlayerGridController>();
            if (player == null)
            {
                NotifyPlayerFinished();
                return;
            }
        }

        List<Vector2Int> path = FindPathToPlayer();

        if (path != null && path.Count > 1)
        {
            Vector2Int nextPos = path[1];
            MoveToPosition(nextPos);
        }
        else
        {
            NotifyPlayerFinished();
        }
    }

    private void NotifyPlayerFinished()
    {
        if (player != null)
        {
            player.OnEnemyFinishedMoving();
        }
    }

    private List<Vector2Int> FindPathToPlayer()
    {
        if (manager == null || player == null) return null;

        Vector2Int start = gridPos;
        Vector2Int goal = player.gridPos;

        if (start == goal)
        {
            KillPlayer();
            return null;
        }

        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        frontier.Enqueue(start);
        cameFrom[start] = start;

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (frontier.Count > 0)
        {
            Vector2Int current = frontier.Dequeue();

            if (current == goal)
            {
                return ReconstructPath(cameFrom, start, goal);
            }

            foreach (Vector2Int dir in directions)
            {
                Vector2Int next = current + dir;

                if (!CanMoveTo(next)) continue;
                if (cameFrom.ContainsKey(next)) continue;

                frontier.Enqueue(next);
                cameFrom[next] = current;
            }
        }

        return null;
    }

    private bool CanMoveTo(Vector2Int pos)
    {
        if (!manager.IsInBounds(pos)) return false;
        if (pos == player.gridPos) return true;

        GridPiece piece = manager.GetPieceAt(pos);
        if (piece == null) return true;

        return false;
    }

    private List<Vector2Int> ReconstructPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start, Vector2Int goal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = goal;

        while (current != start)
        {
            path.Add(current);
            current = cameFrom[current];
        }
        path.Add(start);
        path.Reverse();
        return path;
    }

    private void MoveToPosition(Vector2Int newPos)
    {
        isMoving = true;

        Vector2Int dir = newPos - gridPos;
        Vector3 rot = Vector3.zero;
        if (dir == Vector2Int.up) rot = new Vector3(0, 0, 0);
        else if (dir == Vector2Int.down) rot = new Vector3(0, 180, 0);
        else if (dir == Vector2Int.left) rot = new Vector3(0, -90, 0);
        else if (dir == Vector2Int.right) rot = new Vector3(0, 90, 0);
        transform.DORotate(rot, 0.1f);

        manager.MovePieceInMap(this, gridPos, newPos);
        gridPos = newPos;
        Vector3 worldPos = manager.GridToWorld(newPos);

        transform.DOMove(worldPos, moveSpeed).SetEase(Ease.Linear).OnComplete(() => 
        {
            isMoving = false;
            
            if (newPos == player.gridPos)
            {
                KillPlayer();
            }
            else
            {
                NotifyPlayerFinished();
            }
        });
    }

    private void KillPlayer()
    {
        Debug.Log("💀 Player đã bị Enemy Pro giết!");
        
        if (player != null)
        {
            player.transform.DOScale(0, 0.5f).SetEase(Ease.InBack);
            player.transform.DORotate(new Vector3(0, 360, 0), 0.5f, RotateMode.FastBeyond360)
                .OnComplete(() => 
                {
                    player.gameObject.SetActive(false);
                    
                    NotifyPlayerFinished();
                    
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.TriggerLose();
                    }
                });
        }
        else
        {
            NotifyPlayerFinished();
        }

        transform.DOPunchScale(Vector3.one * 0.3f, 0.5f, 10, 1);
    }

    public bool IsMoving()
    {
        return isMoving;
    }
}