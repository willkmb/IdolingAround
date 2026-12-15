using UnityEngine;

public class SpinCookieScript : MonoBehaviour
{
    [Header("Size")]
    public float minAngle = 31f;
    public float maxAngle = 50f;
    public float minSizeSpeed = 0.1f;
    public float maxSizeSpeed = 0.3f;

    [Header("Spin")]
    public float minSpinSpeed = 3f;
    public float maxSpinSpeed = 8f;

    Light spot;
    float phase;
    float offset;

    void Awake()
    {
        spot = GetComponent<Light>();
        offset = Random.value * 1000f;
    }

    void Update()
    {
        float breathSpeed = Mathf.Lerp(minSizeSpeed, maxSizeSpeed, Mathf.PerlinNoise(Time.time * 0.15f, offset));
        phase += breathSpeed * Time.deltaTime;
        spot.spotAngle = Mathf.Lerp(minAngle, maxAngle, Mathf.PerlinNoise(phase, offset + 100f));

        float spinSpeed = Mathf.Lerp(minSpinSpeed, maxSpinSpeed, Mathf.PerlinNoise(Time.time * 0.15f, offset + 200f));
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);
    }
}