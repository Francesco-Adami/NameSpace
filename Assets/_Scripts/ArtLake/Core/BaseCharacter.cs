using UnityEngine;

namespace ArtLake.Core.Character
{
    public interface IDamageable
    {
        float MaxHealth { get; set; }
        float CurrentHealth { get; set; }
        void TakeDamage(float amount);
    }

    /*
     * Base class for all characters in the game.
     * has a base implementation of IDamageable interface.
     */
    public class BaseCharacter : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth = 100f;
        public float MaxHealth { get => maxHealth; set => maxHealth = value; }
        public float CurrentHealth { get => currentHealth; set => currentHealth = value; }

        public virtual void TakeDamage(float amount)
        {
            CurrentHealth -= amount;
            if (CurrentHealth <= 0)
            {
                Die();
            }
        }

        public virtual void Die()
        {
            // Default death behavior
            Debug.Log($"{gameObject.name} has died.");
            Destroy(gameObject);
        }
    }
}
