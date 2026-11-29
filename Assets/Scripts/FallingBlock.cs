using UnityEngine;

public class FallingBlock : MonoBehaviour
{
    public Vector2 speedMinMax;

    private float speed;
    private float cameraLowBound;

    void Start()
    {
        speed = Mathf.Lerp(speedMinMax.x, speedMinMax.y, DifficultyManager.GetCurrentDifficultyPercentage());
        cameraLowBound = -Camera.main.orthographicSize - transform.localScale.y;
    }

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.down);

        if(transform.position.y < cameraLowBound)
        {
            Destroy(gameObject);
        }
    }
}
