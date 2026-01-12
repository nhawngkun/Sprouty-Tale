using UnityEngine;
using DG.Tweening;

public class JumpablePiece : GridPiece
{
    public override bool CanBeJumpedOver => true;

    // [THAY ĐỔI] Thêm tham số 'player' vào hàm này
    public virtual void OnJumpOver(PlayerGridController player)
    {
        // Mặc định rung nhẹ
        transform.DOPunchScale(Vector3.one * 0.1f, 0.2f, 10, 1);
    }
}