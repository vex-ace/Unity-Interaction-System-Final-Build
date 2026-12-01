using UnityEngine;
using TMPro;

public class ButtonPress : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] int score = 0;

    bool alreadyTriggered;

    void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered) return;
        if (!other.CompareTag("Player")) return;

        alreadyTriggered = true;   // fire-once guard
        score++;
        UpdateScoreText();
        Debug.Log("Button Pressed!: player entered trigger!");
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        Debug.Log("Button Pressed!: player left trigger!");
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}