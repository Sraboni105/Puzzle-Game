
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DisappearingWall : MonoBehaviour
{
    [Header("Wall Renderers")]
    public Renderer[] wallRenderers = new Renderer[3];

    [Header("Wall Colliders")]
    public Collider[] wallColliders = new Collider[3];

    [Header("Visibility Timing")]
    public float minVisibleTime = 1f;
    public float maxVisibleTime = 3f;

    public float minInvisibleTime = 1f;
    public float maxInvisibleTime = 3f;

    private bool isVisible = true;

    void Start()
    {
        SetVisibility(true);
        StartCoroutine(VisibilityCycle());
    }

    IEnumerator VisibilityCycle()
    {
        while (true)
        {
            SetVisibility(true);

            yield return new WaitForSeconds(
                Random.Range(minVisibleTime, maxVisibleTime)
            );

            SetVisibility(false);

            yield return new WaitForSeconds(
                Random.Range(minInvisibleTime, maxInvisibleTime)
            );
        }
    }

    void SetVisibility(bool visible)
    {
        isVisible = visible;

        foreach (Renderer wall in wallRenderers)
        {
            if (wall != null)
                wall.enabled = visible;
        }

        foreach (Collider wall in wallColliders)
        {
            if (wall != null)
                wall.enabled = visible;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isVisible && other.CompareTag("Player"))
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
