using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public int damage;
    public PlayerHealth playerHealth;
#pragma warning disable UAC1001 // Public field skipped by serialization due to missing [Serializable]
    public PlatformerMovement playerMovement;
#pragma warning restore UAC1001 // Public field skipped by serialization due to missing [Serializable]

    private void OnCollisionEnter2D(Collision2D collision)
    {
       if(collision.gameObject.tag == "Player")
        {
            playerMovement.KBCounter = playerMovement.KBTotalTime;
            if(collision.transform.position.x <= transform.position.x)
            {
                PlayerMovement.KnockFromRight = true;
                SoundEffectManager.Play("Attack");
            }
            playerMovement.KBCounter = playerMovement.KBTotalTime;
            if (collision.transform.position.x <= transform.position.x)
            {
                PlayerMovement.KnockFromRight = false;
            }
            
        }
    }
}

internal class PlayerMovement
{
    public static bool KnockFromRight { get; internal set; }
}