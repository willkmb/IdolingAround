using UnityEngine;

public class BreakVase : MonoBehaviour
{
    [SerializeField] GameObject BrokenVase;
    [SerializeField] float speedToBreak;
   
    [SerializeField] bool decaysOverTime;

    [SerializeField] GameObject gem;
    [SerializeField] bool spawnGem;
    [SerializeField] float gemSpawnAmount;

    bool hasSpawned;
    Vector3 velocityUpdate;

    private void OnCollisionEnter(Collision collision)
    {
        if (!hasSpawned)
        {
            if (velocityUpdate.magnitude >= speedToBreak * 2 || 
                (collision.gameObject.GetComponent<Rigidbody>() != null && collision.gameObject.GetComponent<Rigidbody>().linearVelocity.magnitude >= speedToBreak))
            {
                BrokenVase = Instantiate(BrokenVase, this.transform.position, this.transform.rotation);
                if(spawnGem) 
                {
                    for (int i = 1; i <= gemSpawnAmount; i++)
                    {
                        gem = Instantiate(gem, new Vector3(this.transform.position.x + i / 2, this.transform.position.y + 0.25f, this.transform.position.z + i / 2), Quaternion.identity);
                    }
                }
                BrokenVase.GetComponent<PotSmash>().decaysOverTime = decaysOverTime;
                BrokenVase.GetComponent<PotSmash>().potVelocity = velocityUpdate;
                hasSpawned = true;
                this.gameObject.SetActive(false);

            }
        }
    }

    private void FixedUpdate()
    {
        velocityUpdate = this.GetComponentInParent<Rigidbody>().linearVelocity;
    }
}
