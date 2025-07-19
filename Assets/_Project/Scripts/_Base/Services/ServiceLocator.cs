using UnityEngine;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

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

    private static readonly Dictionary<Type, object> _servicesGlobal = new Dictionary<Type, object>();

    private static readonly Dictionary<Type, object> _servicesLocal = new Dictionary<Type, object>();

    public static void FullReset()
    {
        Debug.Log("Reset ServiceLocator");
        _servicesGlobal.Clear();
        _servicesLocal.Clear();
        _applicationIsQuitting = false;
    }

    public static void ResetLocal()
    {
        _servicesLocal.Clear();
    }


    // Методы Register, Unregister, Get здесь НЕ статические.
    public void RegisterLocal<T>(T service)
    {
        _servicesLocal[typeof(T)] = service;
    }
    public T GetLocal<T>()
    {
        print("Get " + typeof(T) + " " + _servicesLocal.Count);
        if (_servicesLocal.TryGetValue(typeof(T), out var service))
        {
            return (T)service;
        }
        return default;
    }

    public void RegisterGlobal<T>(T service)
    {
        _servicesGlobal[typeof(T)] = service;
    }

    public T GetGlobal<T>()
    {
        print("Get " + typeof(T) + " " + _servicesGlobal.Count);
        if (_servicesGlobal.TryGetValue(typeof(T), out var service))
        {
            return (T)service;
        }
        return default;
    }

    void OnDestroy()
    {
        _applicationIsQuitting = true;
    }

    public IEnumerable<T> GetAllGlobalServices<T>()
    {
        return _servicesGlobal.Values.OfType<T>();
    }

    public IEnumerable<T> GetAllLocalServices<T>()
    {
        return _servicesLocal.Values.OfType<T>();
    }
}

