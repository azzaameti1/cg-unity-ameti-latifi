using System.Collections;
using UnityEngine;

// Launches the asteroid, explodes it on impact, and respawns it.
[RequireComponent(typeof(Rigidbody))]
public class AsteroidPhysics : MonoBehaviour
{
    [SerializeField] private Vector3 initialVelocity = new Vector3(0f, 0f, 6f);
    [SerializeField] private Vector3 initialSpin = new Vector3(0.5f, 1f, 0.3f);
    [SerializeField] private float bounciness = 0.9f;
    [SerializeField] private float maxDistance = 60f;
    [SerializeField] private ParticleSystem explosion;     // NEW: the burst effect
    [SerializeField] private float respawnDelay = 2f;      // NEW: seconds hidden

    private Rigidbody body;
    private Collider shape;                                // NEW
    private MeshRenderer visual;                           // NEW
    private Vector3 startPosition;
    private bool exploding;                                // NEW

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        shape = GetComponent<Collider>();
        visual = GetComponent<MeshRenderer>();
        body.useGravity = false;
        startPosition = transform.position;
        Launch();

        PhysicsMaterial bouncy = new PhysicsMaterial("Bouncy");
        bouncy.bounciness = bounciness;
        bouncy.bounceCombine = PhysicsMaterialCombine.Maximum;
        shape.material = bouncy;
    }

    private void Launch()
    {
        transform.position = startPosition;
        body.position = startPosition;
        body.linearVelocity = initialVelocity;
        body.angularVelocity = initialSpin;
    }

    private void FixedUpdate()
    {
        if (exploding) return;                             // NEW
        if (body.position.magnitude > maxDistance)
        {
            Launch();
        }
    }

    // Unity calls this when this collider first touches another collider
    private void OnCollisionEnter(Collision collision)
    {
        if (exploding) return;                             // NEW
        Debug.Log("Asteroid hit " + collision.gameObject.name +
                  " at speed " + collision.relativeVelocity.magnitude.ToString("F1"));
        StartCoroutine(ExplodeAndRespawn(collision.GetContact(0).point));  // NEW
    }

    // NEW: hide the rock, play the burst, wait, then launch it again
    private IEnumerator ExplodeAndRespawn(Vector3 hitPoint)
    {
        exploding = true;
        if (explosion != null)
        {
            explosion.transform.position = hitPoint;
            explosion.Play();
        }
        visual.enabled = false;
        shape.enabled = false;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;

        yield return new WaitForSeconds(respawnDelay);

        Launch();
        yield return new WaitForFixedUpdate();

        visual.enabled = true;
        shape.enabled = true;
        body.linearVelocity = initialVelocity;
        exploding = false;
    }
}