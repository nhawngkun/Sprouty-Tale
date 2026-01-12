using UnityEngine;
using DG.Tweening;

public class PotPiece : JumpablePiece
{
    [Header("Kéo Object vào đây")]
    public GameObject seedVisual;  // Object hạt nhỏ
    public GameObject plantVisual; // Object cây to
    public GameObject vfx;         // Hiệu ứng nổ khi mọc cây

    private bool hasPlant = false;

    protected override void Start()
    {
        pieceType = GridPieceType.Pot;
        base.Start();

        // Ẩn hết visuals ban đầu
        if (seedVisual != null) seedVisual.SetActive(false);
        if (plantVisual != null) plantVisual.SetActive(false);
        if (vfx != null) vfx.SetActive(false);
    }

    // Nếu có cây rồi thì KHÔNG nhảy qua được nữa (Chặn đường)
    public override bool CanBeJumpedOver => !hasPlant;

    public override void OnJumpOver(PlayerGridController player)
    {
        // Nếu đã có cây HOẶC Player KHÔNG có hạt -> Chỉ nhảy qua bình thường
        if (hasPlant || !player.hasSeed)
        {
            base.OnJumpOver(player);
            return;
        }

        // --- LOGIC TRỒNG CÂY ---
        Debug.Log("Chậu: Nhận hạt -> Bùm -> Mọc cây!");
        player.hasSeed = false; // Lấy mất hạt của player
        hasPlant = true;        // Đánh dấu chậu đã có cây

        // 1. BAY HẠT TỪ NGƯỜI PLAYER VÀO CHẬU
        if (seedVisual != null)
        {
            seedVisual.SetActive(true);
            seedVisual.transform.position = player.transform.position; // Xuất phát từ Player

            // Bay theo đường parabol vào chậu
            seedVisual.transform.DOJump(transform.position, 0.5f, 1, 0.4f)
                .OnComplete(() =>
                {
                    // Bay xong thì ẩn hạt đi
                    seedVisual.SetActive(false);

                    // 2. CHẠY VFX (Sau khi hạt biến mất)
                    if (vfx != null)
                    {
                        vfx.SetActive(true);
                        DOVirtual.DelayedCall(1.5f, () => vfx.SetActive(false));
                    }

                    // 3. ĐỢI 0.5s RỒI MỚI MỌC CÂY
                    DOVirtual.DelayedCall(0.5f, () =>
                    {
                        GrowPlant(player);
                    });
                });
        }
        else
        {
            // Nếu không có visual hạt thì mọc luôn
            GrowPlant(player);
        }
    }

    private void GrowPlant(PlayerGridController player)
    {
        if (plantVisual != null)
        {
            plantVisual.SetActive(true);

            // Reset scale về 0
            plantVisual.transform.localScale = Vector3.zero;

            // Hiệu ứng phình to ra
            plantVisual.transform.DOScale(0.24f, 0.15f).SetEase(Ease.OutBack)
                .OnComplete(() =>
                {
                    // ✅ KHÓA DI CHUYỂN CỦA PLAYER
                    if (player != null)
                    {
                        player.LockMovement();
                    }

                    // --- GỌI GAME MANAGER: WIN ---
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.TriggerWin();
                    }
                });
        }
    }

    // Khi Player húc vào cây đã mọc
    public void OnHit()
    {
        transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f);
    }
}