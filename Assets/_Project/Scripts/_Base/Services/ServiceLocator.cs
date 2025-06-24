using UnityEngine;


using System;
using System.Collections.Generic;
using UnityEngine;

public class ServiceLocator : MonoBehaviour
{

    private static ServiceLocator _instance;
    private static readonly object _lock = new object();
    private static bool _applicationIsQuitting = false;

    public static ServiceLocator Instance
    {
        get
        {
            // possible that ServiceLocator is destroyed on application quit, but some script will access it in his OnDestroy
            if (_applicationIsQuitting)
            {
                Debug.LogWarning($"[Singleton] Instance {typeof(ServiceLocator)} already destroyed on application quit. Won't create again - returning null.");
                return null;
            }

            lock (_lock)
            {
                if (_instance == null)
                {
                    print("Create ServiceLocator");
                    _instance = new GameObject("ServiceLocator").AddComponent<ServiceLocator>();
                    DontDestroyOnLoad(_instance);
                }
                return _instance;
            }
        }
    }

    private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();


    // Методы Register, Unregister, Get здесь НЕ статические.
    public void Register<T>(T service)
    {
        services[typeof(T)] = service;
    }
    public T Get<T>()
    {
        print("Get " + typeof(T) + " " + services.Count);
        if (services.TryGetValue(typeof(T), out var service))
        {
            return (T)service;
        }
        return default;
    }

    void OnDestroy()
    {
        _applicationIsQuitting = true;
    }
}
