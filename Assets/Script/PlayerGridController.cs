using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
public class PlayerGridController : GridPiece
{
[Header("Cài đặt Visual")]
public Animator animator;
[Header("Cài đặt Di chuyển")]
public float moveDuration = 0.3f;

[Header("Độ cao nhảy")]
public float highJumpPower = 1.0f;
public float walkJumpPower = 0.3f;

[Tooltip("Khoảng cách tối đa có thể nhảy quét tìm bèo (ví dụ 3 ô)")]
public int maxJumpScan = 3;

[Header("Túi đồ (Inventory)")]
public bool hasSeed = false;

// ✅ THÊM: TIMEOUT ĐỂ TRÁNH BỊ TREO
[Header("Debug")]
[Tooltip("Thời gian chờ tối đa cho Enemy (giây)")]
public float enemyMoveTimeout = 2f;

// --- Trạng thái ---
private bool isMoving = false;
private bool waitingForEnemies = false;
private bool isGameWon = false; // ✅ THÊM: Khóa di chuyển khi win
private List<IEnemy> enemies = new List<IEnemy>();
private int enemiesMovedCount = 0;
private WaterPiece currentLilyPad = null;

// ✅ THÊM: Biến để track timeout
private float enemyWaitTimer = 0f;

protected override void Start()
{
    pieceType = GridPieceType.Player;
    base.Start();
    FindAllEnemies();
}

void Update()
{
    // ✅ Nếu đã win thì không cho di chuyển nữa
    if (isGameWon) return;

    // ✅ THÊM: Kiểm tra timeout khi đang chờ Enemy
    if (waitingForEnemies)
    {
        enemyWaitTimer += Time.deltaTime;
        if (enemyWaitTimer >= enemyMoveTimeout)
        {
            Debug.LogWarning("⚠️ Enemy timeout! Force reset waiting state.");
            waitingForEnemies = false;
            enemyWaitTimer = 0f;
        }
    }

    // Nếu đang di chuyển hoặc đang đợi quái đi thì không nhận Input
    if (isMoving || waitingForEnemies) return;

    // Keyboard controls
    if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) TryMove(Vector2Int.up);
    else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) TryMove(Vector2Int.down);
    else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) TryMove(Vector2Int.left);
    else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) TryMove(Vector2Int.right);
}

// ✅ THÊM: Hàm public để UI có thể gọi
public void TryMoveFromUI(Vector2Int direction)
{
    // Nếu đã win hoặc đang di chuyển -> không cho phép
    if (isGameWon || isMoving || waitingForEnemies) return;
    
    TryMove(direction);
}

// ✅ THÊM: Hàm để khóa/mở khóa di chuyển khi win
public void LockMovement()
{
    isGameWon = true;
    Debug.Log("🔒 Player movement locked (Game Won)");
}

public void UnlockMovement()
{
    isGameWon = false;
    Debug.Log("🔓 Player movement unlocked");
}

private void FindAllEnemies()
{
    enemies.Clear();
    EnemyPiece[] normalEnemies = FindObjectsOfType<EnemyPiece>();
    foreach (EnemyPiece enemy in normalEnemies) enemies.Add(enemy);
    EnemyProPiece[] proEnemies = FindObjectsOfType<EnemyProPiece>();
    foreach (EnemyProPiece proEnemy in proEnemies) enemies.Add(proEnemy);

    // ✅ LOG ĐỂ DEBUG
    Debug.Log($"🔍 Found {enemies.Count} enemies in scene");
}

private void TryMove(Vector2Int dir)
{
    Vector3 rot = Vector3.zero;
    if (dir == Vector2Int.down) rot = new Vector3(0, 180, 0);
    else if (dir == Vector2Int.left) rot = new Vector3(0, -90, 0);
    else if (dir == Vector2Int.right) rot = new Vector3(0, 90, 0);
    transform.DORotate(rot, 0.1f);

    if (TryLongJumpWater(dir)) return;

    Vector2Int targetPos = gridPos + dir;
    if (!manager.IsInBounds(targetPos)) return;

    GridPiece pieceInFront = manager.GetPieceAt(targetPos);

    if (pieceInFront == null)
    {
        // ✅ PHÁT SOUND KHI DI CHUYỂN
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(2);
        }
        
        MoveTo(targetPos, moveDuration, false);
    }
    else if (pieceInFront.CanBeJumpedOver)
    {
        Vector2Int jumpTarget = gridPos + (dir * 2);
        if (manager.IsInBounds(jumpTarget) && manager.GetPieceAt(jumpTarget) == null)
        {
            // ✅ PHÁT SOUND KHI NHẢY QUA
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayVFXSound(2);
            }
            
            if (pieceInFront is JumpablePiece) (pieceInFront as JumpablePiece).OnJumpOver(this);
            MoveTo(jumpTarget, moveDuration, true);
        }
        else 
        {
            // ✅ PHÁT SOUND KHI VA CHẠM
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayVFXSound(3);
            }
            DoBump(dir);
        }
    }
    else
    {
        // ✅ PHÁT SOUND KHI VA CHẠM VỚI VẬT KHÔNG THỂ NHẢY QUA
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(3);
        }
        
        if (pieceInFront is WallPiece) (pieceInFront as WallPiece).OnHit();
        if (pieceInFront is ChestPiece) (pieceInFront as ChestPiece).OnHit();
        if (pieceInFront is PotPiece) (pieceInFront as PotPiece).OnHit();
        DoBump(dir);
    }
}

private bool TryLongJumpWater(Vector2Int dir)
{
    for (int i = 1; i <= maxJumpScan; i++)
    {
        Vector2Int scanPos = gridPos + (dir * i);
        if (!manager.IsInBounds(scanPos)) break;

        GridPiece scannedPiece = manager.GetPieceAt(scanPos);

        if (i == 1 && scannedPiece != null && !(scannedPiece is WaterPiece)) return false;

        if (scannedPiece is WaterPiece)
        {
            WaterPiece water = scannedPiece as WaterPiece;
            if (water.CanLandOn())
            {
                if (water == currentLilyPad) continue;
                
                // ✅ PHÁT SOUND KHI NHẢY NƯỚC
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlayVFXSound(2);
                }
                
                MoveTo(scanPos, moveDuration, true);
                return true;
            }
            continue;
        }

        if (scannedPiece == null && currentLilyPad != null)
        {
            // ✅ PHÁT SOUND KHI NHẢY TỪ BÈO RA ĐẤT
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayVFXSound(2);
            }
            
            MoveTo(scanPos, moveDuration, true);
            return true;
        }

        if (scannedPiece == null && currentLilyPad == null && i == 1) return false;
    }

    return false;
}

private void MoveTo(Vector2Int pos, float duration, bool isHighJump)
{
    isMoving = true;

    if (animator != null) animator.SetBool("Jump", true);

    if (currentLilyPad != null)
    {
        manager.RegisterPiece(currentLilyPad);
        currentLilyPad.Submerge();
        currentLilyPad = null;
    }

    GridPiece targetPiece = manager.GetPieceAt(pos);
    if (targetPiece is WaterPiece)
    {
        currentLilyPad = targetPiece as WaterPiece;
    }

    manager.MovePieceInMap(this, gridPos, pos);
    gridPos = pos;

    Vector3 worldPos = manager.GridToWorld(pos);
    if (currentLilyPad != null) worldPos.y += 0.05f;

    float currentJumpPower = isHighJump ? highJumpPower : walkJumpPower;

    transform.DOJump(worldPos, currentJumpPower, 1, duration)
        .SetEase(Ease.Linear)
        .OnComplete(() =>
        {
            if (animator != null) animator.SetBool("Jump", false);
            isMoving = false;
            NotifyAllWaterPieces();
            OnPlayerFinishedMoving();
        });
}

private void NotifyAllWaterPieces()
{
    WaterPiece[] allWaters = FindObjectsOfType<WaterPiece>();
    foreach (WaterPiece water in allWaters)
    {
        water.OnPlayerMoved();
    }
}

private void DoBump(Vector2Int dir)
{
    if (isMoving) return;
    isMoving = true;
    transform.DOPunchPosition(new Vector3(dir.x, 0, dir.y) * 0.2f, 0.2f, 10, 1)
        .OnComplete(() => isMoving = false);
}

private void OnPlayerFinishedMoving()
{
    // ✅ Dọn dẹp enemy null/dead
    enemies.RemoveAll(e => e == null || (e as MonoBehaviour) == null);

    // ✅ LOG DEBUG
    Debug.Log($"🎮 Player finished moving. Active enemies: {enemies.Count}");

    // ✅ Nếu không có enemy -> KHÔNG CHỜ, cho phép đi tiếp luôn
    if (enemies.Count == 0)
    {
        Debug.Log("✅ No enemies, player can move immediately");
        return;
    }

    // ✅ Reset timer và bắt đầu chờ
    waitingForEnemies = true;
    enemiesMovedCount = 0;
    enemyWaitTimer = 0f;

    Debug.Log("⏳ Waiting for enemies to move...");

    // Ra lệnh cho tất cả Enemy di chuyển
    foreach (IEnemy enemy in enemies)
    {
        if (enemy != null && (enemy as MonoBehaviour) != null)
        {
            enemy.TryMoveTowardsPlayer();
        }
        else
        {
            // ✅ Nếu enemy null -> Tự động count luôn
            Debug.LogWarning("⚠️ Found null enemy, auto-counting");
            OnEnemyFinishedMoving();
        }
    }
}

// Hàm này được Enemy gọi khi nó đi xong
public void OnEnemyFinishedMoving()
{
    enemiesMovedCount++;

    // ✅ LOG DEBUG
    Debug.Log($"👾 Enemy finished! ({enemiesMovedCount}/{enemies.Count})");

    // Khi tất cả enemy đã báo cáo xong -> Player được đi tiếp
    if (enemiesMovedCount >= enemies.Count)
    {
        Debug.Log("✅ All enemies moved! Player can move again");
        waitingForEnemies = false;
        enemyWaitTimer = 0f;
    }
}

// ✅ THÊM: Hàm debug để test
[ContextMenu("Force Unlock Player")]
private void ForceUnlockPlayer()
{
    waitingForEnemies = false;
    isMoving = false;
    enemyWaitTimer = 0f;
    Debug.Log("🔓 Force unlocked player movement");
}
}