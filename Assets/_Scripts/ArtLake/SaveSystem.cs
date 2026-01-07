using System.IO;
using UnityEngine;

namespace ArtLake
{
    public static class SaveSystem
    {
        // Windows: %user%\AppData\LocalLow\ArtLake\DeathRose
        private static readonly string BasePath = Application.persistentDataPath;

        // --- SALVATAGGIO GENERICO ---
        public static void Save<T>(T data, string fileName)
        {
            string fullPath = Path.Combine(BasePath, fileName + ".json");

            try
            {
                string json = JsonUtility.ToJson(data, true);

                File.WriteAllText(fullPath, json);
                Debug.Log($"[SaveSystem] Salvato con successo in: {fullPath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveSystem] Errore durante il salvataggio di {fileName}: {e.Message}");
            }
        }

        // --- CARICAMENTO GENERICO ---
        public static T Load<T>(string fileName)
        {
            string fullPath = Path.Combine(BasePath, fileName + ".json");

            if (!File.Exists(fullPath))
            {
                Debug.LogWarning($"[SaveSystem] File non trovato: {fullPath}. Ritorno dati vuoti.");
                return default;
            }

            try
            {
                string json = File.ReadAllText(fullPath);
                return JsonUtility.FromJson<T>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveSystem] Errore durante il caricamento di {fileName}: {e.Message}");
                return default;
            }
        }

        // Utile per cancellare i salvataggi (es. Reset Progress)
        public static void DeleteSave(string fileName)
        {
            string fullPath = Path.Combine(BasePath, fileName + ".json");
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
    }
}