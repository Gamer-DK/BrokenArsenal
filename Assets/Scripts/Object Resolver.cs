using System;
using System.Collections.Generic;
using Debug = UnityEngine.Debug;

//Standaard Object Resolver for resolving dependencies in character classes without using Unity's built-in dependency injection or service locator patterns. This allows for more flexible and decoupled code, making it easier to manage and test character components. 
//(weet niet meer wanneer, waar en of ik dit script heb gescreven, maar het is mijn go to in meerdere projecten geworden voor het beheren van dependencies)
public class ObjectResolver
{
    private readonly Dictionary<Type, object> _objectCache = new();

    /// <summary>
    /// Adds any object to the resolver.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="obj"></param>
    public void Register<T>(T obj) => _objectCache[typeof(T)] = obj;

    /// <summary>
    /// Removes anny object based on the type.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public void Unregister<T>() => _objectCache.Remove(typeof(T));

    /// <summary>
    /// Get any object out the resolver as long there is any with the given type.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>if the type of object is in resolver the object with that type, otherwise a default object.</returns>
    public T Resolve<T>()
    {
        Type type = typeof(T);
        if (_objectCache.TryGetValue(type, out object obj))
            return (T)obj;
        Debug.LogWarning($"Object of type {type} not found in resolver.");
        return default;
    }

    public bool Check<T>() => _objectCache.ContainsKey(typeof(T));
}
