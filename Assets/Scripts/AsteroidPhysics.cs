using UnityEngine;

// Launches the asteroid with a starting velocity and spin,
// makes it bouncy, reports collisions, and respawns it when it flies too far.
[RequireComponent(typeof(Rigidbody))]
public class AsteroidPhysics : MonoBehaviour
{
    [SerializeField] private Vector3 initialVelocity = new Vector3(0f, 0f, 3f);
    [SerializeField] private Vector3 initialSpin = new Vector3(0.5f, 1f, 0.3f);
    [SerializeField] private float bounciness = 0.9f;
    [SerializeField] private float maxDistance = 60f;   // NEW: how far it may fly

    private Rigidbody body;                              // NEW: stored for reuse
    private Vector3 startPosition;                       // NEW

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        startPosition = transform.position;              // NEW: remember where we began
        Launch();

        // A bouncy surface, so the asteroid rebounds instead of stopping
        PhysicsMaterial bouncy = new PhysicsMaterial("Bouncy");
        bouncy.bounciness = bounciness;
        bouncy.bounceCombine = PhysicsMaterialCombine.Maximum;
        GetComponent<Collider>().material = bouncy;
    }

    // NEW: puts the asteroid back at the start and shoots it again
    private void Launch()
    {
        body.position = startPosition;
        body.linearVelocity = initialVelocity;
        body.angularVelocity = initialSpin;
    }

    // NEW: FixedUpdate runs on the physics timer, a good place to check physics objects
    private void FixedUpdate()
    {
        if (body.position.magnitude > maxDistance)
        {
            Launch();
        }
    }

    // Unity calls this when this object's collider first touches another collider
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Asteroid hit " + collision.gameObject.name +
                  " at speed " + collision.relativeVelocity.magnitude.ToString("F1"));
    }
}