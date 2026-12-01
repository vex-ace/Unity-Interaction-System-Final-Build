using UnityEngine;
using TMPro;

public class ButtonPress : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] AudioSource tomasAudio;     // drag Tomás here
    [SerializeField] Transform tomasVisual;      // drag Tomás (or his model) here
    [SerializeField] int score = 0;

    bool alreadyTriggered;
    bool tomasFlipped;   // tracks whether Tomás is currently rotated

    void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered) return;
        if (!other.CompareTag("Player")) return;

        alreadyTriggered = true;
        score++;
        UpdateScoreText();
        tomasAudio.Play();
        FlipTomas();
        Debug.Log("Button Pressed!: player entered trigger!");
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (tomasFlipped) UnflipTomas();   // only revert if we actually flipped him
        Debug.Log("Button Pressed!: player left trigger!");
    }

    void FlipTomas()
    {
        tomasVisual.localRotation *= Quaternion.Euler(0f, 180f, 0f);
        tomasFlipped = true;
    }

    void UnflipTomas()
    {
        tomasVisual.localRotation *= Quaternion.Euler(0f, 180f, 0f);
        tomasFlipped = false;
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}