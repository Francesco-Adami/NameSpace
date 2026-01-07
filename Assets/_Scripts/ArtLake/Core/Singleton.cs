using UnityEngine;

namespace ArtLake.Core
{
    public class Singleton<T> : MonoBehaviour where T : Component
    {
        [SerializeField] private bool isPersistent = true;
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = (T)FindAnyObjectByType(typeof(T));

                    if (_instance == null)
                    {
                        Debug.LogWarning($"[Singleton] Instance of {typeof(T)} not found, creating a new one.");
                        // Se non esiste, lo creo (Lazy Instantiation)
                        SetupInstance();
                    }
                }
                return _instance;
            }
        }

        public virtual void Awake()
        {
            RemoveDuplicates();
        }

        private static void SetupInstance()
        {
            // Crea un nuovo GameObject vuoto chiamato come la classe (es. "GameManager")
            GameObject gameObj = new GameObject();
            gameObj.name = typeof(T).Name;

            // Aggiunge il componente e lo assegna all'istanza
            _instance = gameObj.AddComponent<T>();

            // Lo rende persistente tra le scene
            if (((Singleton<T>)(object)_instance).isPersistent)
            {
                DontDestroyOnLoad(gameObj);
            }
        }

        private void RemoveDuplicates()
        {
            if (_instance == null)
            {
                _instance = this as T;
                if (isPersistent)
                {
                    DontDestroyOnLoad(gameObject);
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}