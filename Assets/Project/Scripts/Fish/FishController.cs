
using UnityEngine;

public class FishController : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float minMoveDistance;
    [SerializeField] private float maxMoveDistance;

    public Vector3 Target
    {
        get; set;
    }

    private void OnEnable()
    {
        Target = transform.position;
    }

    private void Update()
    {
        Vector3 delta = Target - transform.position;
        Vector3 forward = Vector3.Slerp(transform.forward, delta, Time.deltaTime * 5);
        transform.forward = forward;

        float maxDelta = moveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, Target, maxDelta);
        if(Vector3.Distance(transform.position, Target) > 0.01f)
            return;

        float moveDistance = Random.Range(minMoveDistance, maxMoveDistance);
        Vector3 newTarget = transform.position + Random.onUnitSphere * moveDistance;
        Target = newTarget;
    }
}