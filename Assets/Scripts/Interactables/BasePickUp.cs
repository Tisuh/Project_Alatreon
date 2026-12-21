using UnityEngine;

public abstract class BasePickUp : BaseInteractable
{
    private InteractableDetector intDet;
    private Collider col;
    private Rigidbody rb;
    private bool isThrown = false;

    [SerializeField] private float throwForce = 50;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isThrown)
        {
            isThrown = false;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;

            if (collision.collider.TryGetComponent<BaseHealth>(out BaseHealth health))
            {
                health.TakeDamage(20);
            }
        }
    }



    public override void Interact(Transform pickUpPoint)
    {
        PickUpItem(pickUpPoint);
    }



    protected void PickUpItem(Transform pickUpPoint) // Recoger objeto
    {
        transform.SetParent(pickUpPoint); // Emparentar

        transform.localPosition = Vector3.zero; // Reposicionar
        transform.localEulerAngles = Vector3.zero; // Rotar

        col.enabled = false; // Deshabilitar collider
        rb.isKinematic = true; // Habilitar isKinematic
        ChangeLayers("Arms"); // Cambiar capas a Arms

        intDet = GetComponentInParent<InteractableDetector>(); // Guardar referencia al InteractableDetector del player
        intDet.interactableInHand = GetComponent<BasePickUp>();
    }

    public void DropItem()
    {
        transform.SetParent(null);

        col.enabled = true; // Habilitar collider
        rb.isKinematic = false; // Deshabilitar isKinematic
        ChangeLayers("Interactable"); // Cambiar capas a Interactable

        intDet = null; // Eliminar referencia al InteractableDetector del player
    }

    public void ThrowItem() // Lanzar objeto
    {
        DropItem(); // Reutilizar DropItem
        rb.linearVelocity = Vector3.zero; // Poner velocidad a 0 para que no se acumulen fuerzas
        rb.AddForce(Camera.main.transform.forward.normalized * throwForce, ForceMode.VelocityChange); // Aplicar fuerza
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous; // Cambiar modo de deteccion de colisiones a continuous
        isThrown = true;
    }

    public void ChangeLayers(string newLayer)
    {
        Transform[] hierarchyObjects = transform.GetComponentsInChildren<Transform>();

        foreach (Transform hierarchyObj in hierarchyObjects)
        {
            hierarchyObj.gameObject.layer = LayerMask.NameToLayer($"{newLayer}");
        }
    }

    public abstract void TryToShoot();
}
