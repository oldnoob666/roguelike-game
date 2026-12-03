using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EXPManager : MonoBehaviour
{
    public EnemyDeadSO EnemyDead;
    public int Exp;
    public PlayerStats PlayerStats;
    public BulletNumberController BulletNumberController;

    private void OnEnable()
    {
        EnemyDead.OnEventRised += ExpUp;
    }

    private void OnDisable()
    {
        EnemyDead.OnEventRised -= ExpUp;
    }


    private void ExpUp()
    {
        Exp++;
        BulletNumberController.RestoreBullet(10);
        if (Exp % 3 == 0)
        {
            Bonus();
        }
    }


    private void Bonus()
    {
        const float healthBonus = 10f;
        const float ammoBonus = 10f;

        PlayerStats.AddHealth(healthBonus);
        if (PlayerStats.TryGetComponent<CharacterHealth>(out var health) && !health.IsDead)
        {
            health.RestoreHealth(healthBonus);
        }

        PlayerStats.AddbulletsNumber(ammoBonus);
        BulletNumberController.RestoreBullet(ammoBonus);
        PlayerStats.AddDamage(10);
    }
}
