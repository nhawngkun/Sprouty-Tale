using UnityEngine;

public interface IEnemy
{
    void TryMoveTowardsPlayer();
    bool IsMoving();
}