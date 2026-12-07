using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Disapear : MonoBehaviour
{
    public float seconds = 3f;
    public UnityEvent delayed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Delayed());
    }

    IEnumerator Delayed()
    {
        yield return new WaitForSeconds(seconds);
        delayed.Invoke();
    }
}
