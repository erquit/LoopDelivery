using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1000)]   // runs before the other scripts on the object
public class PersistentObject : MonoBehaviour
{
    // one entry per persistent object, keyed by its name
    static readonly Dictionary<string, PersistentObject> alive = new();

    void Awake()
    {
        if (alive.TryGetValue(name, out var existing) && existing != null)
        {
            gameObject.SetActive(false);   // this copy's other scripts never run
            Destroy(gameObject);
            return;
        }
        alive[name] = this;
        DontDestroyOnLoad(gameObject);
    }
}