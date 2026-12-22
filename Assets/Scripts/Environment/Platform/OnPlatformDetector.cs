using UnityEngine;

public class OnPlatformDetector : MonoBehaviour
{
    private MovingPlatform platform;

    private void Awake()
    {
        platform = GetComponent<MovingPlatform>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normal = collision.GetContact(i).normal;
            Rigidbody otherRb = collision.gameObject.GetComponent<Rigidbody>();

            // Comprueba que el impacto venga desde arriba
            if (Vector3.Dot(normal, Vector3.down) > 0.9f)
            {
                Debug.Log($"{collision.gameObject.name} acaba de subirse a la plataforma");
                if (!platform.onPlatformObjects.Contains(otherRb))
                {
                    platform.onPlatformObjects.Add(otherRb);
                }
                break;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        Rigidbody otherRb = collision.gameObject.GetComponent<Rigidbody>();

        Debug.Log($"{collision.gameObject.name} acaba de salir de la plataforma");
        if (platform.onPlatformObjects.Contains(otherRb))
        {
            platform.onPlatformObjects.Remove(otherRb);
        }
    }
}
