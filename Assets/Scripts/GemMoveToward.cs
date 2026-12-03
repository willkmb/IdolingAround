using UnityEngine;
using UnityEngine.Rendering;

public class GemMoveToward : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float step;
    [SerializeField] float floatDistance;
    public bool isCollected;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Update()
    {
        if (Vector3.Distance(transform.localPosition, Vector3.zero) < floatDistance && Vector3.Distance(transform.localPosition, Vector3.zero) > 0.05f && !isCollected)
        {
            float distPercent = Mathf.Clamp(Vector3.Distance(transform.localPosition, Vector3.zero) / floatDistance, 0.25f, 1f);
            step = speed * distPercent * Time.deltaTime;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, Vector3.zero, step);
        }
    }
}
