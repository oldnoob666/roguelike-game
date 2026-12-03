using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class Score : MonoBehaviour
{
    public EnemyDeadSO EnemyDeadSO;
    [SerializeField] private TMP_Text ScoreText;
    private int i;

    private void OnEnable()
    {
        EnemyDeadSO.OnEventRised += EnemyDie;
        
    }

    private void OnDisable()
    {
        EnemyDeadSO.OnEventRised -= EnemyDie;
    }

    private void Start()
    {
        ScoreText.text = $"Score:{i}";
    }
    private void EnemyDie()
    {
        i++;
        ScoreText.text = $"Score:{i}";
    }
}
