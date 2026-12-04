using UnityEngine;

public class endTrigger : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<GameManagerScript>().EndGame();
        }
    }
}
