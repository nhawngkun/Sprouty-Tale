using UnityEngine;
using DG.Tweening; // Dùng để rung tường khi húc vào

public class WallPiece : GridPiece
{
    protected override void Start()
    {
        pieceType = GridPieceType.Wall; // Định danh là Tường
        base.Start();
    }

    // Tường chắc chắn KHÔNG THỂ nhảy qua
    public override bool CanBeJumpedOver => false;
    
    // Hiệu ứng khi Player húc đầu vào tường
    public void OnHit()
    {
        // Rung nhẹ tường
        transform.DOPunchScale(Vector3.one * 0.1f, 0.2f, 10, 1);
    }
}