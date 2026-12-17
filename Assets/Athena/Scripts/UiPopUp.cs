using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class UiPopUp : MonoBehaviour
{
    public UnityEvent onEnter;
    public UnityEvent onExit;
    public UnityEvent onEnterDelayed;
    public float seconds = 2f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        onEnter.Invoke();
        StartCoroutine(Delay());
        SoundEffectManager.Play("Explosion");
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        onExit.Invoke();
    }
    IEnumerator Delay()
    {
        yield return new WaitForSeconds(seconds);
        onEnterDelayed.Invoke();
    }
}
