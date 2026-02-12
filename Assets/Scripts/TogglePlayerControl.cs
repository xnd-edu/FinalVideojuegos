using UnityEngine;

/// <summary>
/// Toggles player control when entering a trigger zone.
/// Can disable/enable movement or just toggle jump ability.
/// </summary>
public class TogglePlayerControl : MonoBehaviour
{
    [Header("Control Settings")]
    [Tooltip("Disable all player movement")]
    [SerializeField] private bool disableMovement = false;
    
    [Tooltip("Enable or disable jump ability")]
    [SerializeField] private bool allowJump = true;
    
    [Header("Trigger Settings")]
    [Tooltip("Only trigger once, then destroy this trigger")]
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if already triggered
        if (triggerOnce && hasTriggered)
            return;

        // Check if it's the player
        if (!collision.CompareTag(GameConstants.Tags.Player))
            return;
        Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
        PlayerMovement playerMovement = collision.GetComponent<PlayerMovement>();
        if (playerMovement == null)
        {
            Debug.LogWarning("[TogglePlayerControl] PlayerMovement component not found on Player!");
            return;
        }

        // Toggle movement
        if (disableMovement)
        {
            playerMovement.enabled = false;
            rb.linearVelocityX = 0f;
            Debug.Log("[TogglePlayerControl] Player movement disabled");
        }
        else
        {
            playerMovement.enabled = true;
            playerMovement.ToggleJump(allowJump);
            Debug.Log($"[TogglePlayerControl] Player movement enabled, Jump: {allowJump}");
        }

        hasTriggered = true;

        // Destroy trigger if set to trigger once
        if (triggerOnce)
        {
            Destroy(gameObject, 0.1f);
        }
    }

    // Visualize trigger zone in editor
    private void OnDrawGizmos()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
            return;

        Gizmos.color = disableMovement ? new Color(1, 0, 0, 0.3f) : new Color(0, 1, 0, 0.3f);

        if (col is BoxCollider2D boxCollider)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(boxCollider.offset, boxCollider.size);
        }
        else if (col is CircleCollider2D circleCollider)
        {
            Gizmos.DrawSphere(transform.position + (Vector3)circleCollider.offset, circleCollider.radius);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
            return;

        Gizmos.color = disableMovement ? new Color(1, 0, 0, 0.6f) : new Color(0, 1, 0, 0.6f);

        if (col is BoxCollider2D boxCollider)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(boxCollider.offset, boxCollider.size);
        }
        else if (col is CircleCollider2D circleCollider)
        {
            Gizmos.DrawWireSphere(transform.position + (Vector3)circleCollider.offset, circleCollider.radius);
        }
    }
}
