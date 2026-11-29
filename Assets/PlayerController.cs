using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 7f;

    private float screenWidth; 

    void Start()
    {
        screenWidth = Camera.main.aspect * Camera.main.orthographicSize + transform.localScale.x;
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
}
