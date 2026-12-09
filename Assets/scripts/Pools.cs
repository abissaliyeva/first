using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public class Pooled : MonoBehaviour
{
    internal ObjectPool<GameObject> owner;
    internal bool inPool;

    public void Release()
    {
        if (inPool) return;
        if (owner == null) { Destroy(gameObject); return; }
        inPool = true;
        owner.Release(gameObject);
    }
}

public static class Pools
{
    static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        pools.Clear();
        SceneManager.sceneUnloaded -= OnUnload;
        SceneManager.sceneUnloaded += OnUnload;
    }

    static void OnUnload(Scene s) { pools.Clear(); }

    public static GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = null;
            pool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    var go = Object.Instantiate(prefab);
                    var p = go.GetComponent<Pooled>();
                    if (!p) p = go.AddComponent<Pooled>();
                    p.owner = pool;
                    go.SetActive(false);
                    return go;
                },
                actionOnRelease: go => go.SetActive(false),
                actionOnDestroy: go => { if (go) Object.Destroy(go); },
                collectionCheck: false, defaultCapacity: 16, maxSize: 64);
            pools[prefab] = pool;
        }

        var obj = pool.Get();
        obj.transform.SetPositionAndRotation(pos, rot);
        obj.GetComponent<Pooled>().inPool = false;
        obj.SetActive(true);
        return obj;
    }

    public static void Despawn(GameObject go)
    {
        var p = go.GetComponent<Pooled>();
        if (p) p.Release(); else Object.Destroy(go);
    }
}