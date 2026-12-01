using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject target;
    public float speed = 5f;
    public Vector3 offset;

    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, target.transform.position + offset, Time.deltaTime * speed);
    }
}
