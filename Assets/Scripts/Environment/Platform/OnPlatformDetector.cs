using UnityEngine;

public class OnPlatformDetector : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normal = collision.GetContact(i).normal;

            // Comprueba que el impacto venga desde arriba
            if (Vector3.Dot(normal, Vector3.down) > 0.9f)
            {
                Debug.Log($"{collision.gameObject.name} acaba de subirse a la plataforma");
                break;
            }
        }
    }
}
