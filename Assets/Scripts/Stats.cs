using UnityEngine;

public class Stats : MonoBehaviour
{
    internal readonly float damage;
    [Header("Bars")]

   [Tooltip("This entity's max health.")] [Range(1, 100)] public float maxHealth;
    [HideInInspector] public float currentHealth;

    [Tooltip("This entity's max mana.")] [Range(1, 50)] public float maxMana;
    [HideInInspector] public float currentMana;

    [Header("Attack")]

    [Tooltip("This entity's damage output.")] public float attackDamage;
    [Tooltip("This entity's defense. Defense is subtracted from damage.")] public float defense;

    [Header("Miscellaneous")]

    [Tooltip("How much currency this entity has.")] public int currency;
    [Tooltip("Wheter or not this entity is dead.")] public bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        currentMana = maxMana;
    }
    private void Update()
    {
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
        

        if (currentMana > maxMana)
            currentMana = maxMana;
        
    }
}
