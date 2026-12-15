using Unity.VisualScripting;
using UnityEngine;

public class Stats : MonoBehaviour
{
    [Header("Bars")]

   [Tooltip("This entity's max health.")] [Range(1, 100)] public float maxHealth;
    [HideInInspector] public float currentHealth;
    [SerializeField] private AudioClip damageSoundClip;
    [Tooltip("This entity's max mana.")] [Range(1, 50)] public float maxMana;
    [HideInInspector] public float currentMana;

    [Header("Attack")]

    [Tooltip("This entity's damage output.")] public float attackDamage;
    [Tooltip("This entity's defense. Defense is subtracted from damage.")] public float defense;
    

    [Header("Miscellaneous")]

    [Tooltip("How much currency this entity has.")] public int currency;

    [Tooltip("Wheter or not this entity is dead.")] public bool isDead;
}
