
using UnityEngine;
using UnityEngine.SceneManagement;

public class MovingSpikes : MonoBehaviour
{
    [Header("Movement")]
    public float moveDistance = 2f;
    public float moveSpeed = 2f;

    [Header("Direction")]
    public bool startMovingUp = true;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float direction = startMovingUp ? 1f : -1f;

        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        ) * direction;

        transform.position = startPosition +
            Vector3.up * movement;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
