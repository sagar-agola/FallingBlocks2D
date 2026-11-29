using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject fallingBlockPrefab;
    public Vector2 spawanSizeMinMax;
    public float spawanAngleMax;
    public float secondsBetweenSpawan;

    private Vector2 screenHalfWidth;
    private float nextSpawanTime = 0f;

    void Start()
    {
        screenHalfWidth = new Vector2(Camera.main.aspect * Camera.main.orthographicSize, Camera.main.orthographicSize);
    }

    void Update()
    {
        if(nextSpawanTime < Time.time)
        {
            nextSpawanTime = Time.time + secondsBetweenSpawan;
            float spawanSize = Random.Range(spawanSizeMinMax.x, spawanSizeMinMax.y);
            float spawanAngle = Random.Range(-spawanAngleMax, spawanAngleMax);

            Vector2 spawanPosition = new(Random.Range(-screenHalfWidth.x, screenHalfWidth.x), screenHalfWidth.y + spawanSize);
            Quaternion spawanRotation = Quaternion.Euler(Vector3.forward * spawanAngle);

            GameObject newBlock = Instantiate(fallingBlockPrefab, spawanPosition, spawanRotation);

            newBlock.transform.localScale = Vector3.one * spawanSize;
        }
    }
}
