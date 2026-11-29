using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject fallingBlockPrefab;
    public Vector2 secondsBetweenSpawansMinMax;
    public Vector2 spawanSizeMinMax;
    public float spawanAngleMax;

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
            float difficulty = DifficultyManager.GetCurrentDifficultyPercentage();
            float spawanSize = Random.Range(spawanSizeMinMax.x, spawanSizeMinMax.y);
            float spawanAngle = Random.Range(-spawanAngleMax, spawanAngleMax);

            nextSpawanTime = Time.time + Mathf.Lerp(secondsBetweenSpawansMinMax.y, secondsBetweenSpawansMinMax.x, difficulty);

            Vector2 spawanPosition = new(Random.Range(-screenHalfWidth.x, screenHalfWidth.x), screenHalfWidth.y + spawanSize);
            Quaternion spawanRotation = Quaternion.Euler(Vector3.forward * spawanAngle);

            GameObject newBlock = Instantiate(fallingBlockPrefab, spawanPosition, spawanRotation);

            newBlock.transform.localScale = Vector3.one * spawanSize;
        }
    }
}
