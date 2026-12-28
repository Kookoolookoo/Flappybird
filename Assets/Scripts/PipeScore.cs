
using UnityEngine;

public class PipeScore : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FindAnyObjectByType<Score>().UpdateScore(1);
        }
    }
}
