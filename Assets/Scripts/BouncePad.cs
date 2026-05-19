using UnityEngine;

public class BouncePad : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceMultiplier = 1.5f;

    [Header("Flipper Boost")]
    public float flipperVelocityBonus = 0.05f;

    [Header("Cooldown")]
    public float bounceCooldown = 0.2f;

    private float previousAngle;
    private float angularVelocity;
    private float lastBounceTime;

    private void FixedUpdate()
    {
        float currentAngle = transform.localEulerAngles.z;
        if (currentAngle > 180f) currentAngle -= 360f;

        angularVelocity = Mathf.DeltaAngle(previousAngle, currentAngle) / Time.fixedDeltaTime;
        previousAngle = currentAngle;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time - lastBounceTime < bounceCooldown) return;

        Rigidbody rb = collision.rigidbody;
        if (rb == null) return;

        Vector3 contactNormal = Vector3.zero;
        foreach (ContactPoint contact in collision.contacts)
            contactNormal += contact.normal;
        contactNormal.Normalize();

        Vector3 reflectedVelocity = Vector3.Reflect(rb.linearVelocity, contactNormal);

        float flipBonus = Mathf.Abs(angularVelocity) * flipperVelocityBonus;
        Vector3 bounceVelocity = reflectedVelocity * (bounceMultiplier + flipBonus);

        rb.linearVelocity = Vector3.zero;
        rb.AddForce(bounceVelocity, ForceMode.VelocityChange);

        lastBounceTime = Time.time;
    }
}