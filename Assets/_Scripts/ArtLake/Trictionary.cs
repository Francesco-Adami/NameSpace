using System.Collections.Generic;
using UnityEngine;

namespace ArtLake
{
    /*
     * Struttura base Dizionario
     */
    [System.Serializable]
    public struct DictionaryType<TSubKey, TValue>
    {
        public TSubKey Key;
        public TValue Value;
    }

    /*
     * Struttura base Trizionario
     */
    [System.Serializable]
    public struct TrictionaryType<TKey, TSubKey, TValue>
    {
        public TKey key;
        public List<DictionaryType<TSubKey, TValue>> value;
    }


    /*
     * Classe Trictionary
     */
    [System.Serializable]
    public class Trictionary<TKey, TSubKey, TValue> : ISerializationCallbackReceiver
    {
        public Dictionary<TKey, Dictionary<TSubKey, TValue>> _matrix = new();

        [SerializeField]
        internal List<TrictionaryType<TKey, TSubKey, TValue>> _internalData = new();

        public void OnBeforeSerialize()
        {
            // non serve (serve solamente per l'interfaccia)
        }

        public void OnAfterDeserialize()
        {
            _matrix.Clear();
            //Debug.LogWarning("--- Inizio ---");

            foreach (TrictionaryType<TKey, TSubKey, TValue> item in _internalData)
            {
                if (_matrix.ContainsKey(item.key)) continue;
                //Debug.LogWarning($"-> {item.key}");

                Dictionary<TSubKey, TValue> dict = new();
                foreach (DictionaryType<TSubKey, TValue> value in item.value)
                {
                    dict[value.Key] = value.Value;
                    //Debug.LogWarning($"{value.Key} - {value.Value}");
                }
                _matrix.Add(item.key, dict);
            }
            //Debug.LogWarning("--- FINE ---");
        }

        // ===== HELPERS =====
        #region GET
        /// <summary>
        /// Funzione che ritorna il valore del Trictionary alla [key][subKey].
        /// </summary>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        /// <returns></returns>
        public TValue Get(TKey key, TSubKey subKey)
        {
            if (_matrix != null && _matrix.ContainsKey(key) && _matrix[key].ContainsKey(subKey))
            {
                return _matrix[key][subKey];
            }

            Debug.LogWarning($"Trictionary Get: Key '{key}' with SubKey '{subKey}' doesn't exists.");
            return default(TValue);
        }

        /// <summary>
        /// Funzione che ritorna il valore del Trictionary alla [key][subKey].
        /// </summary>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        /// <returns></returns>
        public Dictionary<TSubKey, TValue> Get(TKey key)
        {
            if (_matrix != null && _matrix.ContainsKey(key))
            {
                return _matrix[key];
            }

            Debug.LogWarning($"Trictionary Get: Key '{key}' doesn't exists.");
            return default(Dictionary<TSubKey, TValue>);
        }
        #endregion

        #region ADD
        /// <summary>
        /// Funzione per aggiungere un valore al Trictionary.
        /// NON overrida i valori già esistenti, utilizzare "Set"
        /// </summary>
        /// <param name="key"></param>
        /// <param name="subKey"></param>
        /// <param name="value"></param>
        public void Add(TKey key, TSubKey subKey, TValue value)
        {
            // contiene già un valore in questa Key - SubKey
            if (_matrix.ContainsKey(key) && _matrix[key].ContainsKey(subKey))
            {
                Debug.LogWarning($"Trictionary Add: Key '{key}' with SubKey '{subKey}' already exists. Value not added.");
                return;
            }

            Dictionary<TSubKey, TValue> tmp = new()
            {
                { subKey, value }
            };

            _matrix.Add(key, tmp);
        }

        /// <summary>
        /// Funzione per aggiungere un valore al Trictionary.
        /// NON overrida i valori già esistenti, utilizzare "Set"
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dict"></param>
        public void Add(TKey key, Dictionary<TSubKey, TValue> dict)
        {
            // contiene già un valore in questa Key - SubKey
            if (_matrix.ContainsKey(key))
            {
                Debug.LogWarning($"Trictionary Add: Key '{key}' already exists. Value not added.");
                return;
            }

            _matrix.Add(key, dict);
        }
        #endregion

        #region SET
        /// <summary>
        /// Funzione per modificare un valore al Trictionary.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="subKey"></param>
        /// <param name="value"></param>
        public void Set(TKey key, TSubKey subKey, TValue value)
        {
            if (!_matrix.ContainsKey(key))
            {
                Debug.LogWarning($"Trictionary Set: Key '{key}' does not exist");
                return;
            }

            if (!_matrix[key].ContainsKey(subKey))
            {
                Debug.LogWarning($"Trictionary Set: SubKey '{subKey}' does not exist");
                return;
            }

            _matrix[key][subKey] = value;
        }
        #endregion

        #region REMOVE
        /// <summary>
        /// Funzione per rimuovere valori del Trictionary.
        /// </summary>
        /// <param name="key"></param>
        public void Remove(TKey key)
        {
            if (!_matrix.ContainsKey(key))
            {
                Debug.LogWarning($"Trictionary Remove: Key '{key}' does not exist");
                return;
            }

            _matrix.Remove(key);
        }

        /// <summary>
        /// Funzione per rimuovere valori del Trictionary.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="subKey"></param>
        public void Remove(TKey key, TSubKey subKey)
        {
            if (!_matrix.ContainsKey(key))
            {
                Debug.LogWarning($"Trictionary Remove: Key '{key}' does not exist");
                return;
            }

            if (!_matrix[key].ContainsKey(subKey))
            {
                Debug.LogWarning($"Trictionary Remove: SubKey '{subKey}' does not exist");
                return;
            }

            _matrix[key].Remove(subKey);
        }
        #endregion

        #region COUNT
        /// <summary>
        /// Funzione che restituisce il Count delle chiavi principali del Trictionary
        /// </summary>
        /// <returns></returns>
        public int Count()
        {
            return _matrix.Count;
        }

        /// <summary>
        /// Funzione che restituisce, data una chiave, il Count delle chiavi secondarie del Trictionary
        /// </summary>
        /// <returns></returns>
        public int Count(TKey key)
        {
            if (!_matrix.ContainsKey(key)) return -1;

            return _matrix[key].Count;
        }
        #endregion

        internal void Print()
        {
            foreach (var item in _matrix)
            {
                Debug.Log($"Key: {item.Key}");
                foreach (var item1 in _matrix[item.Key])
                {
                    Debug.Log($"SubKey: {item1.Key} - Value: {item1.Value}");
                }
            }
        }
    }
}
