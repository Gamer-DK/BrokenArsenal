using System;
using System.Collections.Generic;
using UnityEngine;

namespace DataBases
{
    public class WeaponDataBase : MonoBehaviour
    {
        [SerializeField] private List<DataBaseKeyValuePair<BaseWeapon, WeaponData>> serializedDictionary;

        private DataBase<Type, WeaponData> weaponDataBase = new DataBase<Type, WeaponData>();
        private void Awake()
        {
            foreach (DataBaseKeyValuePair<BaseWeapon, WeaponData> keyValuePair in serializedDictionary)
            {
                if (keyValuePair.Key == null)
                {
                    Debug.LogWarning($"A key is null, there for the key, Value pair can not be added to the database");
                    continue;
                }
                if (keyValuePair.Value == null)
                {
                    Debug.LogWarning($"A Value is null, there for the key, Value pair can not be added to the database");
                    continue;
                }
                weaponDataBase.Register(keyValuePair.Key.GetType(), keyValuePair.Value);
            }
        }
        public void Register(BaseWeapon keyType, WeaponData valueType) => weaponDataBase.Register(keyType.GetType(), valueType);
        public WeaponData Resolve<TKey>() where TKey : Type => weaponDataBase.Resolve<TKey>();
    }
}
[System.Serializable]
public class DataBaseKeyValuePair<TKey, TValue>
{
    [SerializeField] private TKey key;
    [SerializeField] private TValue value;

    public TKey Key => key;
    public TValue Value => value;
}
