using UnityEngine;
using DG.Tweening;

public class SproutPiece : JumpablePiece
{
    [Header("Kéo Object vào đây")]
    public GameObject sproutVisual; // Model mầm
    public GameObject flowerVisual; // Model hoa
    public GameObject vfx;          // Hiệu ứng nổ

    private bool isGrown = false;

    protected override void Start()
    {
        pieceType = GridPieceType.Sprout;
        base.Start();
        if (sproutVisual != null) sproutVisual.SetActive(true);
        if (flowerVisual != null) flowerVisual.SetActive(false);
        if (vfx != null) vfx.SetActive(false);
    }

    public override bool CanBeJumpedOver => !isGrown;

    public override void OnJumpOver(PlayerGridController player)
    {
        if (isGrown) return;
        
        Debug.Log("🌱 Mầm biến hình!");
        isGrown = true;

        // ✅ THÊM ĐIỂM KHI NỞ HOA
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(GameManager.Instance.pointsPerSprout);
        }

        // 1. Bật VFX
        if (vfx != null)
        {
            vfx.SetActive(false);
            vfx.SetActive(true);
            DOVirtual.DelayedCall(1.0f, () => 
            {
                if (vfx != null) vfx.SetActive(false);
            });
        }

        // 2. Đợi 0.2s -> Đổi Mầm thành Hoa
        DOVirtual.DelayedCall(0.2f, () => 
        {
            if (sproutVisual != null) sproutVisual.SetActive(false);
            if (flowerVisual != null)
            {
                flowerVisual.SetActive(true);
                flowerVisual.transform.localScale = Vector3.zero;
                flowerVisual.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
            }
        });
    }

    public void OnHit()
    {
        if (isGrown && flowerVisual != null)
            flowerVisual.transform.DOPunchRotation(new Vector3(15, 0, 15), 0.3f);
    }
}