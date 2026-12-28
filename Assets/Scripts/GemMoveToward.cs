using System;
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

    CollectGem collectGem;

    GameObject player;
    [SerializeField] float magnetForce;
    [SerializeField] float maxSpeed;
    [SerializeField] float magnetDelay = 1;

    bool canMagnet = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        collectGem = GetComponent<CollectGem>();
        player = GameObject.FindWithTag("Player");
        Invoke("MagnetOn", magnetDelay);
    }


    private void FixedUpdate()
    {
        if (canMagnet && !collectGem.isCollected)
        {
            Vector3 dir = (player.transform.position - transform.position).normalized;
            rb.AddForce(dir * magnetForce, ForceMode.Force);
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
        }

            /* old code
        if (Vector3.Distance(transform.localPosition, Vector3.zero) < floatDistance && Vector3.Distance(transform.localPosition, Vector3.zero) > 0.05f && !isCollected && !isMoving)
        {
            float distPercent = Mathf.Clamp(Vector3.Distance(transform.localPosition, Vector3.zero) / floatDistance, 0.25f, 1f);
            step = speed * distPercent * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.localPosition, Vector3.zero, step);
        }
            */
    }

    void MagnetOn()
    {
        canMagnet = true;
        rb.useGravity = false;
    }

    public void StopForce()
    {
        rb.linearVelocity = Vector3.zero;
    }

    /*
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
    */
}
