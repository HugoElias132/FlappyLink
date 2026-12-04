using UnityEngine;

public class PillarMove : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
    }
}
