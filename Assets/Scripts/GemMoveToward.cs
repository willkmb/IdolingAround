using UnityEngine;
using UnityEngine.Rendering;

public class GemMoveToward : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float step;
    [SerializeField] float floatDistance;
    public bool isCollected;
    Rigidbody rb;
    bool isMoving;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    private void Update()
    {
        if (Vector3.Distance(transform.localPosition, Vector3.zero) < floatDistance && Vector3.Distance(transform.localPosition, Vector3.zero) > 0.05f && !isCollected && !isMoving)
        {
            float distPercent = Mathf.Clamp(Vector3.Distance(transform.localPosition, Vector3.zero) / floatDistance, 0.25f, 1f);
            step = speed * distPercent * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.localPosition, Vector3.zero, step);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Gem"))
        {
            Debug.Log("gem collide");
            rb.AddForce(collision.GetContact(0).normal.normalized * 5, ForceMode.Impulse);
            isMoving = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Gem"))
        {
            isMoving = false;
        }
    }
}
