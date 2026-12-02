using UnityEngine;

public class Respawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool useTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!useTrigger) return;
        TryRespawn(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (useTrigger) return;
        TryRespawn(collision.gameObject);
    }

    private void TryRespawn(GameObject target)
    {
        if (!target.CompareTag(playerTag)) return;

        if (startPoint == null)
        {
            Debug.LogWarning("Respawn: Start Point is not assigned.", this);
            return;
        }

        // CharacterController overrides direct transform.position changes unless toggled off briefly
        CharacterController controller = target.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
            target.transform.SetPositionAndRotation(startPoint.position, startPoint.rotation);
            controller.enabled = true;
            return;
        }

        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.position = startPoint.position;
            rb.rotation = startPoint.rotation;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            return;
        }

        target.transform.SetPositionAndRotation(startPoint.position, startPoint.rotation);
    }
}