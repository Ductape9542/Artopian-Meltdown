using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnHitbox : MonoBehaviour
{
    public float attackRadius = 1.5f;
    public LayerMask attackLayer;

    private PlatformerMovement platformer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        platformer = GetComponent<PlatformerMovement>();
    }


   

}
