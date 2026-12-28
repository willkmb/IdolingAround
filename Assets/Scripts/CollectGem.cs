using System.Collections;
using UnityEngine;

public class CollectGem : MonoBehaviour
{
    [SerializeField] GameObject[] gems;
    [SerializeField] float speed;
    [SerializeField] float step;
    [SerializeField] float floatDistance;
    [SerializeField] MeshCollider meshCol;
    GameObject thisGem;
    GameObject player;
    GemCounter gemCounter;
    public AudioSource sfx;
    public bool isCollected;
    float xOffset;

    Rigidbody rb;

    GemMoveToward gemMove;
    private void Start()
    {
        //rb = thisGem.GetComponent<Rigidbody>();
        gemMove = GetComponent<GemMoveToward>();
        //Physics.IgnoreCollision(meshCol, player.GetComponent<Collider>());
        gameObject.SetActive(true);
        player = GameObject.FindGameObjectWithTag("Player");
        gemCounter = player.GetComponent<GemCounter>();
        sfx = GetComponent<AudioSource>();
        xOffset = Random.Range(-2, 2);
        StartCoroutine(TriggerOn());
    }

    
    private void Update()
    {
        /*
        if (Vector3.Distance(transform.position, player.transform.position) < floatDistance && Vector3.Distance(transform.position, player.transform.position) > 0.05f && !isCollected)
        {
            float distPercent = Mathf.Clamp(Vector3.Distance(transform.position, player.transform.position) / floatDistance, 0.25f, 1f);
            step = speed * distPercent * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, step);
        }
        */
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
                gemMove.StopForce();
                isCollected = true;
            }
        }
    }

    IEnumerator CollectRoutine()
    {
        this.gameObject.GetComponent<Animation>().Play();
        yield return new WaitForSeconds(this.gameObject.GetComponent<Animation>()["GemCollectAnim"].length);
        this.gameObject.SetActive(false);
    }

    IEnumerator TriggerOn()
    {
        yield return new WaitForSeconds(0.75f);
        this.GetComponent<BoxCollider>().enabled = true;
        yield return null;
    }
}
