using System;
using UnityEngine;

public class ScorePoint : MonoBehaviour
{
    [SerializeField]
    int pointValue;

    [SerializeField]
    AudioClip sound;

    GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            gameManager.AddPoints(pointValue);
            AudioSource.PlayClipAtPoint(sound, transform.position);
        }
    }
}
