using System.Threading.Tasks;
using System;
using UnityEngine;
public interface ITakeDamage
{
    float Health { get; }
    Task TakeDamage(float damage);
}