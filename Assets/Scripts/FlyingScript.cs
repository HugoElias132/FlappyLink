using System;
using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    public float saut = 5f;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * saut;
        }
    }
}
