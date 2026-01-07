using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace ArtLake.Core
{
    // Interfaccia che gli oggetti poolabili devono implementare
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
        void SetPool(IObjectPool<GameObject> pool);
    }

    public class PoolManager : Singleton<PoolManager>
    {
        // Dizionario che lega un Prefab (chiave) al suo Pool (valore)
        // Usiamo l'InstanceID del prefab come chiave per velocità
        private Dictionary<int, IObjectPool<GameObject>> _pools = new Dictionary<int, IObjectPool<GameObject>>();

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            int key = prefab.GetInstanceID();

            // Se il pool non esiste, crealo
            if (!_pools.ContainsKey(key))
            {
                CreatePool(prefab, key);
            }

            // Prendi l'oggetto dal pool
            GameObject obj = _pools[key].Get();

            // Posizionalo
            obj.transform.SetPositionAndRotation(position, rotation);

            return obj;
        }

        private void CreatePool(GameObject prefab, int key, int defaultCapacity = 20, int maxSize = 100)
        {
            // Creiamo un nuovo ObjectPool usando le API di Unity
            // I parametri sono: CreateFunc, OnGet, OnRelease, OnDestroy
            var newPool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject obj = Instantiate(prefab);
                    // Diamo all'oggetto il riferimento al pool così può "suicidarsi" (tornare nel pool)
                    var poolable = obj.GetComponent<IPoolable>();
                    if (poolable != null)
                    {
                        // Attenzione: qui passiamo il pool che stiamo creando!
                        // Nota tecnica: usiamo una lambda o un riferimento ritardato perché 'newPool' non è ancora assegnato completamente qui
                        // Ma in questo setup semplificato, lo gestiamo nel OnGet o qui sotto.
                    }
                    return obj;
                },
                actionOnGet: (obj) =>
                {
                    obj.SetActive(true);
                    obj.GetComponent<IPoolable>()?.OnSpawn();
                },
                actionOnRelease: (obj) =>
                {
                    obj.GetComponent<IPoolable>()?.OnDespawn();
                    obj.SetActive(false);
                },
                actionOnDestroy: (obj) => Destroy(obj), // Se il pool è pieno, distruggi davvero
                                                        //collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );

            _pools.Add(key, newPool);
        }

        // Metodo per restituire l'oggetto (può essere chiamato anche dall'oggetto stesso)
        public void Despawn(GameObject obj, GameObject originalPrefab)
        {
            int key = originalPrefab.GetInstanceID();
            if (_pools.TryGetValue(key, out var pool))
            {
                pool.Release(obj);
            }
            else
            {
                // Se non troviamo il pool (caso raro), distruggiamo e basta
                Destroy(obj);
            }
        }
    }
}