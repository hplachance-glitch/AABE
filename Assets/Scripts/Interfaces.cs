/**
Defines shared interfaces for damage, interactions, and enemy attacks.
Establishes common behavior across different GameObjects without
requiring knowledge of their specific implementations, promoting
polymorphism and reducing dependencies between scripts.
**/
using UnityEngine;

// interface for IDamagable
public interface IDamageable
{
    void TakeDamage(int damage);
}

// interface for IInteractable
public interface IInteractable
{
    void Interact();
}

// interface for IEnemyAttack
public interface IEnemyAttack
{
    float AttackRange { get; }

    void Attack(Transform target);
}
