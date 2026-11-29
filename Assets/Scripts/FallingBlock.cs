using UnityEngine;

public class FallingBlock : MonoBehaviour
{
    public Vector2 speedMinMax;

    private Vector2 screenHalfWidth;
    private float speed;
    private float cameraLowBound;

    void Start()
    {
        screenHalfWidth = new Vector2(Camera.main.aspect * Camera.main.orthographicSize, Camera.main.orthographicSize);
        speed = Mathf.Lerp(speedMinMax.x, speedMinMax.y, DifficultyManager.GetCurrentDifficultyPercentage());
        cameraLowBound = -Camera.main.orthographicSize - transform.localScale.y;
    }

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.down);

        float halfBlockWidth = transform.localScale.x / 2;
        float moveDirectionX = -transform.up.x;

        // when difficulty crosses 40% enable edge detection and rotate block when it hits edge
        if (DifficultyManager.GetCurrentDifficultyPercentage() > 0.4f)
        {
            if (
                ((transform.position.x + halfBlockWidth) >= screenHalfWidth.x && moveDirectionX > 0)
                || ((transform.position.x - halfBlockWidth) <= -screenHalfWidth.x && moveDirectionX < 0)
            )
            {
                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, -transform.eulerAngles.z);
            }
        }

        if (transform.position.y < cameraLowBound)
        {
            Destroy(gameObject);
        }
    }
}
