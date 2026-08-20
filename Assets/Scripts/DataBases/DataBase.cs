using System.Collections.Generic;
using UnityEngine;

namespace DataBases
{
    public class DataBase<TKey, TValue>
    {
        private readonly Dictionary<TKey, TValue> _objectCache = new();

        /// <summary>
        /// Adds any object to the database.
        /// </summary>
        public void Register(TKey key, TValue value) => _objectCache[key] = value;

        /// <summary>
        /// Removes anny object based on the type.
        /// </summary>
        public void Unregister<TKey1>() where TKey1 : TKey => _objectCache.Remove((TKey)(object)typeof(TKey1));

        /// <summary>
        /// Get any object out the resolver as long there is any with the given type.
        /// </summary>
        /// <returns>if the type is in resolver the Value with that type, otherwise a default object.</returns>
        public TValue Resolve<TKey1>() where TKey1: TKey
        {
            TKey type = (TKey)(object)typeof(TKey1);
            if (_objectCache.TryGetValue(type, out TValue obj))
                return obj;
            Debug.LogWarning($"Object of type {type} not found in resolver.");
            return default;
        }

        public bool CheckKey<TKey1>() => _objectCache.ContainsKey((TKey)(object)typeof(TKey1));
    }
}