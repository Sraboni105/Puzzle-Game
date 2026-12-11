using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SlidingDoor : MonoBehaviour
{
    [Min(0.1f)] public float slideDistance = 2f;
    [Min(0.1f)] public float movementSpeed = 1.5f;
    [Min(0f)] public float closedHoldTime = 1.3f;
    [Min(0f)] public float openHoldTime = 2f;
    public float phaseOffset;

    Vector3 closedPosition;
    float elapsed;

    void Awake()
    {
        closedPosition = transform.position;
        GetComponent<BoxCollider>().isTrigger = false;
    }

    void Update()
    {
        float travel = slideDistance / movementSpeed;
        float cycle = closedHoldTime + travel + openHoldTime + travel;
        elapsed = (elapsed + Time.deltaTime) % cycle;
        float time = (elapsed + phaseOffset) % cycle;

        float displacement;
        if (time < closedHoldTime) displacement = 0f;
        else if (time < closedHoldTime + travel)
            displacement = (time - closedHoldTime) * movementSpeed;
        else if (time < closedHoldTime + travel + openHoldTime)
            displacement = slideDistance;
        else
            displacement = slideDistance - (time - closedHoldTime - travel - openHoldTime) * movementSpeed;

        transform.position = closedPosition + Vector3.right * displacement;
    }
}
