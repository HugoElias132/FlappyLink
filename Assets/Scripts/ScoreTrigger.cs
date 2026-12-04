using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            
        }
    }
}
