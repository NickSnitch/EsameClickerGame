using UnityEngine;

public class EnemyQuick : EnemyBase
{
    private void Reset()
    {
        speed = 4f;
        maxHp = 2;
        coinsOnDeath = 7;
    }
}

