using UnityEngine;


public class Enemy1 : EnemyBase
{
    private void Reset()
    {
        speed = 3f;
        maxHp = 3;
        coinsOnDeath = 5;
    }
}