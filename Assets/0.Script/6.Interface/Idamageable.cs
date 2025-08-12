using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float damage = 0, Transform other = null);
}