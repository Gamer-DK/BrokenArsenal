using System.Threading.Tasks;
using System;
using UnityEngine;
public interface ITakeDamage
{
    float Health { get; }
    event Action<GameObject> OnDamageTaken;
    Task TakeDamage(float damage, GameObject source);
}