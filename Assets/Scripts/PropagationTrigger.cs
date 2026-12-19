using System;
using UnityEngine;

public class PropagationTrigger : MonoBehaviour
{
    public Action detectedPlayerAction;
    public Action detectedEnemyAction;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerEntity>(out var player))
        {
            detectedPlayerAction?.Invoke();
        }
        else if (other.TryGetComponent<EnemyEntity>(out var enemy)) 
        {
            detectedEnemyAction?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerEntity>(out var player))
        {
            detectedPlayerAction?.Invoke();
        }
        else if (other.TryGetComponent<EnemyEntity>(out var enemy))
        {
            detectedEnemyAction?.Invoke();
        }
    }
}
