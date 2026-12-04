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
        Vector3 calculatedOffset = new Vector3(0f, Random.Range(-2f, 2f), 0f);
        Instantiate(PillarPrefab, transform.position + calculatedOffset, transform.rotation);
    }
}