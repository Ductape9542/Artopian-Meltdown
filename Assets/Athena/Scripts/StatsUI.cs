using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public Image healthbar;
    // Update is called once per frame
    void Update()
    {
        healthbar.fillAmount = playerHealth.health / playerHealth.maxHealth;
    }
}
