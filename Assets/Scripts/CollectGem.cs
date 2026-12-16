using System.Collections;
using UnityEngine;

public class CollectGem : MonoBehaviour
{
    [SerializeField] GameObject[] gems;
    [SerializeField] float speed;
    [SerializeField] float step;
    [SerializeField] float floatDistance;
    GameObject thisGem;
    GameObject player;
    GemCounter gemCounter;
    AudioSource sfx;
    bool isCollected;
    float xOffset;

    Rigidbody rb;
    private void Start()
    {
        //rb = thisGem.GetComponent<Rigidbody>();

        thisGem = gems[Random.Range(0, gems.Length)];
        thisGem.SetActive(true);
        player = GameObject.FindGameObjectWithTag("Player");
        gemCounter = player.GetComponent<GemCounter>();
        sfx = GetComponent<AudioSource>();
        xOffset = Random.Range(-2, 2);
        StartCoroutine(TriggerOn());
    }

    
    private void Update()
    {
        if (Vector3.Distance(transform.position, player.transform.position) < floatDistance && Vector3.Distance(transform.position, player.transform.position) > 0.05f && !isCollected)
        {
            float distPercent = Mathf.Clamp(Vector3.Distance(transform.position, player.transform.position) / floatDistance, 0.25f, 1f);
            step = speed * distPercent * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, step);
        }
    }
    
/*
    private void FixedUpdate()
    {
        float distPercent = Mathf.Clamp(Vector3.Distance(transform.position, player.transform.position) / floatDistance, 0.25f, 1f);
        step = speed * distPercent * Time.deltaTime;
        rb.MovePosition(Vector3.MoveTowards(transform.position, player.transform.position, step));
    }
    */
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!isCollected)
            {
                sfx.Play();
                gemCounter.UpdateGemCounter();
                StartCoroutine(CollectRoutine());
                GetComponent<BoxCollider>().enabled = false;
                isCollected = true;
                thisGem.GetComponentInParent<GemMoveToward>().isCollected = true;
            }
        }
    }

    IEnumerator CollectRoutine()
    {
        thisGem.GetComponent<Animation>().Play("GemCollectAnim");
        yield return new WaitForSeconds(thisGem.GetComponent<Animation>()["GemCollectAnim"].length);
        thisGem.SetActive(false);
    }

    IEnumerator TriggerOn()
    {
        yield return new WaitForSeconds(0.75f);
        this.GetComponent<BoxCollider>().enabled = true;
        yield return null;
    }
}
