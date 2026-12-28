using System;
using System.Drawing;
using UnityEngine;
using Random = UnityEngine.Random;

public class BreakVase : MonoBehaviour
{
    [SerializeField] GameObject brokenVase;
    [SerializeField] float speedToBreak;   
    [SerializeField] bool decaysOverTime;
    
    GameObject gem;
    [SerializeField] GameObject[] gems;

    [SerializeField] bool spawnGem;
    [SerializeField] float gemSpawnAmount;

    [SerializeField] GameObject explodeGem;

    bool hasSpawned;
    Vector3 velocityUpdate;

    private void OnCollisionEnter(Collision collision)
    {
        if (!hasSpawned)
        {
            if (velocityUpdate.magnitude >= speedToBreak * 2 || 
                (collision.gameObject.GetComponent<Rigidbody>() != null && collision.gameObject.GetComponent<Rigidbody>().linearVelocity.magnitude >= speedToBreak))
            {
                brokenVase = Instantiate(brokenVase, this.transform.position, this.transform.rotation);
                explodeGem = Instantiate(explodeGem, this.transform.position, this.transform.rotation);

                if (spawnGem) 
                {
                    for (int i = 1; i <= gemSpawnAmount; i++)
                    {
                        /* Distance around the circle */
                        var radians = 2 * Mathf.PI / gemSpawnAmount * i;

                        /* Get the vector direction */
                        var vertical = MathF.Sin(radians);
                        var horizontal = MathF.Cos(radians);

                        var spawnDir = new Vector3(horizontal, 0, vertical);

                        /* Get the spawn position */
                        var spawnPos = transform.position + spawnDir * 0.125f; // Radius is just the distance away from the point

                        /* Now spawn */
                        gem = gems[Random.Range(0, gems.Length)];
                        gem = Instantiate(gem, spawnPos, Quaternion.identity) as GameObject;
                        gem.layer = 7;
                        /* gem = Instantiate(gem, new Vector3(this.transform.position.x + i / 5, this.transform.position.y + 0.25f, this.transform.position.z + i / 5) transform.position, Quaternion.identity);*/
                    }
                }
                brokenVase.GetComponent<PotSmash>().decaysOverTime = decaysOverTime;
                brokenVase.GetComponent<PotSmash>().potVelocity = velocityUpdate;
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
