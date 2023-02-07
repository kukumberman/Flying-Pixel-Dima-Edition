using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public event Action OnBladeCollision;

    public event Action OnPickupCollision;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<BladeBehaviour>(out var blade))
        {
            OnBladeCollision?.Invoke();
        }
        else if (collision.TryGetComponent<PickableItem>(out var item))
        {
            OnPickupCollision?.Invoke();

            item.Pickup();
        }
    }
}
