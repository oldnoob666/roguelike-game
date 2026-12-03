using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event/CharacterEventSO")]
public class EnemyDeadSO : ScriptableObject
{
    public UnityAction  OnEventRised;

    public void EventRised()
    {
        OnEventRised?.Invoke();
    }

}