using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 7f;
    public event Action onPlayerDeath;

    private float screenWidth; 

    void Start()
    {
        screenWidth = Camera.main.aspect * Camera.main.orthographicSize + (transform.localScale.x / 2);
    }

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
        float velocity = input * speed;
        transform.Translate(Time.deltaTime * velocity * Vector2.right);

        if (transform.position.x < -screenWidth)
        {
            transform.position = new Vector2(screenWidth, transform.position.y);
        }

        if(transform.position.x > screenWidth)
        {
            transform.position = new Vector2(-screenWidth, transform.position.y);
        }
    }

    void OnTriggerEnter2D(Collider2D triggerCollider)
    {
        if (triggerCollider.CompareTag("FallingBlock"))
        {
            onPlayerDeath?.Invoke();
            Destroy(gameObject);
        }
    }
}
