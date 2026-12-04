using UnityEngine;

public class PillarMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float destroy = -15f;
    
    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);

        if (transform.position.x < destroy)
        {
            Destroy(gameObject);
        }
    }
}
