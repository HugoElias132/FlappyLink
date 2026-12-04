using UnityEngine;

public class SpawnPillar : MonoBehaviour
{
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 2f)
        {   
            Debug.Log("Apparition d'un pilier !");
            
            timer = 0f;
        }
    }
}