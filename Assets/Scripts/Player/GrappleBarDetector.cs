using UnityEngine;

public class GrappleBarDetector : MonoBehaviour
{
    [SerializeField] private float detectorRange = 1;
    [SerializeField] private float detectorSphereRadius = 0.2f;
    [SerializeField] private Vector3 originOffset = new Vector3(0, 0.5f, 0);
    [SerializeField] private LayerMask detectedLayer;

    private GroundChecker gc;
    private FirstPersonController fpController;

    private void Awake()
    {
        gc = GetComponent<GroundChecker>();
        fpController = GetComponent<FirstPersonController>();
    }

    private void Update()
    {
        if (gc.isGrounded) return;

        if (Physics.SphereCast(transform.position + originOffset, detectorSphereRadius, transform.forward, out RaycastHit hit, detectorRange, detectedLayer))
        {
            fpController.Grapple(hit.collider.transform);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cornflowerBlue;
        Gizmos.DrawRay(transform.position + originOffset, transform.forward);
        Gizmos.DrawWireSphere(transform.position + originOffset + (transform.forward * detectorRange), detectorSphereRadius);
    }
}
