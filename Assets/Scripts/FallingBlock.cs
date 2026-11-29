using UnityEngine;

public class FallingBlock : MonoBehaviour
{
    public float speed = 7f;

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.down);
    }
}
