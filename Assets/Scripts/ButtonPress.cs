using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    bool alreadyTriggered;

    void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered) return;
        if (!other.CompareTag("Player")) return;

        alreadyTriggered = true;   // fire-once guard
        Debug.Log("Button Pressed!: player entered trigger!");
    }
}