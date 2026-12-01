using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public PlayerController owner;
    [HideInInspector] public MoveData currentMove;

    private HashSet<PlayerController> alreadyHit = new HashSet<PlayerController>();


    private void OnEnable()
    {
        alreadyHit.Clear();
    }

    public void TryHit(PlayerController target)
    {
        if (target == owner) return;
        if (currentMove == null) return;
        if (!alreadyHit.Add(target)) return;

        target.HPCaluteDamage(currentMove.damage);
    }

    public void TryPush(PlayerController target)
    {
        if (target == owner) return;
        if (currentMove == null) return;
        if (!alreadyHit.Add(target)) return;

        target.CalculatedPush(currentMove.pushForce);

    }
}