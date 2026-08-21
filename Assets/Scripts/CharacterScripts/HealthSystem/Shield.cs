using UnityEngine;
    using System;
    using UnityEngine.Serialization;

    public class Shield:HP
    {
        [SerializeField] private float shieldPoints;

        protected override void TakeDamage(Character attacker, float  damage)
        {
            if (shieldPoints <= 0)
                base.TakeDamage(attacker, damage);
            else
                shieldPoints -= damage;
        }
    }