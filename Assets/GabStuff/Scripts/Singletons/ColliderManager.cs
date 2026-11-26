
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using Unity.VisualScripting.FullSerializer;
using System;

enum AssembleyStatus
{
    Normal,
    ForceOff,
    ForceOn,
}

class ColliderAssembley
{
    private Collider OriginalCollider;
    private Collider WorldSideCollider;
    private Collider SpiritSideCollider;
    private bool portalled;
    private bool grabbed;
    private AssembleyStatus status;

    public ColliderAssembley(Collider oc)
    {
        OriginalCollider = oc;
    }
}

public class ColliderManager
{
    #region Singleton
    private static ColliderManager _instance;

    private ColliderManager() { }

    public static ColliderManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new ColliderManager();
            }
            return _instance;
        }
    }
    #endregion

    private Dictionary<GameObject, ColliderAssembley>_colliderAssembleys;

    public bool TryAddColliderAssembley(GameObject gameObject)
    {
        if (_colliderAssembleys.ContainsKey(gameObject))
            return false;

        //_colliderAssembleys.Add(gameObject, new ColliderAssembley());

        return true;
    }
}
