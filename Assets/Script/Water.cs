using UnityEngine;
using DG.Tweening;

public class WaterPiece : GridPiece
{
    [Header("Cài đặt Bèo")]
    public bool hasLilyPad = false;   // Có bèo hay không
    public GameObject lilyPadVisual;  // Model cái lá bèo

    [Header("Hiệu ứng VFX")]
    public GameObject submergeVfx;    // Hiệu ứng nước bắn lên khi chìm
    public GameObject resurfaceVfx;   // Hiệu ứng nước tỏa ra khi nổi lên
    
    [Header("Cài đặt hồi bèo")]
    [Tooltip("Số bước Player phải đi thêm sau khi rời bèo để bèo hồi lại")]
    public int stepsToRecover = 2;    // Mặc định 2 bước

    private bool isSubmerged = false; // Trạng thái đang lặn
    private int remainingSteps = 0;   // Số bước còn lại để hồi

    protected override void Start()
    {
        pieceType = GridPieceType.Water;
        base.Start();
        
        // Ẩn VFX lúc đầu
        if (submergeVfx != null) submergeVfx.SetActive(false);
        if (resurfaceVfx != null) resurfaceVfx.SetActive(false);
        
        UpdateVisual();
    }

    // Chỉ nhảy lên được nếu: Có Bèo VÀ Bèo đang KHÔNG chìm
    public bool CanLandOn()
    {
        return hasLilyPad && !isSubmerged;
    }

    // 1. Hàm gọi khi Player rời đi -> Bèo chìm
    public void Submerge()
    {
        if (!hasLilyPad) return;

        isSubmerged = true;
        remainingSteps = stepsToRecover; // Đặt số bước cần đi

        // VFX: Nước bắn lên
        PlayVfx(submergeVfx);

        // Visual: Thu nhỏ bèo lại (hoặc ẩn đi)
        if (lilyPadVisual != null)
        {
            lilyPadVisual.transform.DOScale(0, 0.3f).SetEase(Ease.InBack)
                .OnComplete(() => lilyPadVisual.SetActive(false));
        }
    }

    // 2. Hàm này được gọi từ Player mỗi khi Player di chuyển xong
    public void OnPlayerMoved()
    {
        if (!isSubmerged) return; // Nếu chưa chìm thì không cần đếm
        
        remainingSteps--;
        
        if (remainingSteps <= 0)
        {
            Resurface(); // Hồi bèo
        }
    }

    // 3. Hàm nổi lên bèo
    private void Resurface()
    {
        isSubmerged = false;
        remainingSteps = 0;

        // VFX: Nước tỏa ra
        PlayVfx(resurfaceVfx);

        // Visual: Hiện lại và phình to ra
        if (lilyPadVisual != null)
        {
            lilyPadVisual.SetActive(true);
            lilyPadVisual.transform.DOScale(0.125f, 0.1f).SetEase(Ease.OutBack);
        }
    }

    // Hàm phụ trợ để bật tắt VFX gọn gàng
    private void PlayVfx(GameObject vfxObj)
    {
        if (vfxObj != null)
        {
            vfxObj.SetActive(false); // Reset
            vfxObj.SetActive(true);  // Bật
            // Tự tắt sau 1 giây
            DOVirtual.DelayedCall(1.0f, () => vfxObj.SetActive(false));
        }
    }

    private void UpdateVisual()
    {
        if (lilyPadVisual != null) 
            lilyPadVisual.SetActive(hasLilyPad);
    }
}