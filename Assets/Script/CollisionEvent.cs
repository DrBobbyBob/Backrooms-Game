using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class CollisionEvent : MonoBehaviour
{
    public UnityEvent OnCollide;
    public UnityEvent onEnemyCollide;
    public UnityEvent onPlayerTrigger;


    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            onEnemyCollide.Invoke();
            GameManager.instance.GameOver();
        }
        OnCollide.Invoke();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            onPlayerTrigger.Invoke();
        }

    }


}