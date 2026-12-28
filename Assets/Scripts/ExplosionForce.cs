using UnityEngine;

public class ExplosionForce : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float radius = 5.0f;
    public float power = 10.0f;
    public float upwardsModifier = 3.0f;
    public ForceMode forceMode = ForceMode.Force;

    [Header("Optional Settings")]
    public LayerMask affectedLayers = ~0; // All layers by default
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    private void OnEnable()
    {

        Invoke("ApplyExplosionForce", 0.02f);
    }

    public void ApplyExplosionForce()
    {
        Debug.Log("explode");
        Vector3 explosionPosition = transform.position;
        Collider[] colliders = Physics.OverlapSphere(explosionPosition, radius, affectedLayers);

        foreach (Collider collider in colliders)
        {
            Debug.Log(collider.gameObject.name);
            if (collider.gameObject.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                Debug.Log("explode" + collider.gameObject.name);
                rb.AddExplosionForce(power, explosionPosition, radius, upwardsModifier, forceMode);
            }
        }
    }

}
