using UnityEngine;
using DG.Tweening;

public class ChestPiece : JumpablePiece
{
    [Header("Kéo Object vào đây")]
    public Transform lidObject;     // Nắp rương (để xoay)
    public GameObject seedInside;   // Hạt nằm trong rương
    public GameObject vfx;          // Hiệu ứng nổ

    private bool isOpen = false;

    protected override void Start()
    {
        pieceType = GridPieceType.Chest;
        base.Start();
        // Góc ban đầu của nắp là 108 (đóng)
        if (lidObject != null) lidObject.localEulerAngles = new Vector3(108, 0, 0);
        if (vfx != null) vfx.SetActive(false);
        if (seedInside != null) seedInside.SetActive(true);
    }

    // [THAY ĐỔI 1] Logic chặn: 
    // Nếu chưa mở (!isOpen) -> True (Nhảy qua được)
    // Nếu đã mở (isOpen) -> False (Chặn lại, không nhảy qua được nữa)
    public override bool CanBeJumpedOver => !isOpen;

    public override void OnJumpOver(PlayerGridController player)
    {
        if (isOpen) return;

        // [THAY ĐỔI 2] KHÔNG mở ngay lập tức.
        // Đợi Player nhảy xong (theo thời gian jumpSpeed) rồi mới chạy logic mở.
        
        //float delayTime = player.jumpSpeed; // Lấy tốc độ nhảy của Player làm thời gian chờ

        DOVirtual.DelayedCall(0.2f, () => 
        {
            // Bắt đầu logic mở rương tại đây (sau khi Player đã đáp đất)
            OpenChestLogic(player);
        });
    }

    // Hàm riêng xử lý việc mở rương
    private void OpenChestLogic(PlayerGridController player)
    {
        Debug.Log("Player đã đáp đất -> Rương bắt đầu mở!");
        isOpen = true; // Đánh dấu đã mở (từ giờ sẽ chặn đường)
        if (player != null)
            {
                player.hasSeed = true;
                Debug.Log("Player đã nhận được hạt mầm!");
            }

        // 1. Xoay nắp từ 108 về 11
        if (lidObject != null) 
            lidObject.DOLocalRotate(new Vector3(11, 0, 0), 0.5f).SetEase(Ease.OutBack);

        // 2. Bật VFX
        if (vfx != null)
        {
            vfx.SetActive(true);
            DOVirtual.DelayedCall(1.5f, () => vfx.SetActive(false));
        }

        // 3. Đợi thêm 2 giây nữa -> Đưa hạt cho Player
        DOVirtual.DelayedCall(1.0f, () => 
        {
            // Hạt trong rương biến mất
            if (seedInside != null) 
                seedInside.transform.DOScale(0, 0.3f).OnComplete(() => seedInside.SetActive(false));

            // Player nhận hạt
            
        });
    }

    // [THAY ĐỔI 3] Hàm xử lý khi Player húc vào rương ĐÃ MỞ
    public void OnHit()
    {
        // Rung rương nhẹ để báo hiệu bị khóa
        transform.DOPunchRotation(new Vector3(0, 0, 5), 0.3f);
    }
}