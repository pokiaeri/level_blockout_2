using UnityEngine;

/// <summary>Gently floats in place, then pops away when the assigned player reaches it.</summary>
public class CakeRabbitCollectible : MonoBehaviour
{
    [Tooltip("The CharacterController on the playable character.")]
    [SerializeField] private CharacterController player;
    [Tooltip("Distance in world units from the rabbit to the player's capsule. The teapot doorway needs a little extra reach.")]
    [SerializeField, Min(0.01f)] private float pickupRadius = 1f;
    [SerializeField, Min(0f)] private float bobHeight = 0.08f;
    [SerializeField, Min(0f)] private float bobCyclesPerSecond = 0.8f;
    [SerializeField, Min(0.01f)] private float pickupDuration = 0.45f;
    [SerializeField, Min(0f)] private float pickupRise = 0.35f;
    [SerializeField] private GameObject pickupVfxPrefab;

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            Instantiate(pickupVfxPrefab, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }

    private Vector3 startLocalPosition;
    private Vector3 startLocalScale;
    private Quaternion startLocalRotation;
    private Vector3 pickupStartPosition;
    private float elapsed;
    private bool collecting;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
        startLocalScale = transform.localScale;
        startLocalRotation = transform.localRotation;
    }

    private void Update()
    {
        Tick(Time.deltaTime);
    }

    private void Tick(float deltaTime)
    {
        if (!collecting)
        {
            elapsed += deltaTime;
            transform.localPosition = startLocalPosition + Vector3.up *
                (Mathf.Sin(elapsed * bobCyclesPerSecond * Mathf.PI * 2f) * bobHeight);

            // CharacterController.ClosestPoint works even when neither object has a Rigidbody.
            if (player != null && player.enabled && player.gameObject.activeInHierarchy)
            {
                Vector3 closest = player.ClosestPoint(transform.position);
                if ((closest - transform.position).sqrMagnitude <= pickupRadius * pickupRadius)
                {
                    collecting = true;
                    elapsed = 0f;
                    pickupStartPosition = transform.localPosition;
                }
            }
            return;
        }

        elapsed += deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, pickupDuration));
        float eased = t * t * (3f - 2f * t);
        transform.localPosition = pickupStartPosition + Vector3.up * (pickupRise * eased);
        transform.localScale = startLocalScale * (1f - eased);
        transform.localRotation = startLocalRotation * Quaternion.Euler(0f, 180f * eased, 0f);
        if (t >= 1f) Destroy(gameObject);
    }
}
