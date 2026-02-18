using UnityEngine;

public class EnemyStrong : EnemyBase
{
    private void Reset()
    {
        speed = 2f;
        maxHp = 4;
        coinsOnDeath = 8;
    }
}

