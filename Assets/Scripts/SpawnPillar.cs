using System;
using UnityEngine;

public class SpawnPillar : MonoBehaviour
{
    public GameObject PillarPrefab;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 2f)
        {
            Debug.Log("Apparition d'un pilier !");
            CreatePillar();
            timer = 0f;
        }
    }

    private void CreatePillar()
    {
        Instantiate(PillarPrefab, transform.position, transform.rotation);
    }
}