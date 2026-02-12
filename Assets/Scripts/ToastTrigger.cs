using UnityEngine;

/// <summary>
/// Displays a toast message when the player enters a trigger zone
/// </summary>
public class ToastTrigger : MonoBehaviour
{
    [Header("Toast Settings")]
    [Tooltip("The message to display when entering the zone")]
    [TextArea(2, 4)]
    [SerializeField] private string message = "Enter your message here";

    [Tooltip("How long the toast will be displayed")]
    [SerializeField] private float duration = 3f;

    [Tooltip("Only trigger once, then destroy this trigger")]
    [SerializeField] private bool triggerOnce = true;

    [Header("Optional: Highlighted Text")]
    [Tooltip("If set, this text will be highlighted in the message")]
    [SerializeField] private string highlightedText = "";

    [Tooltip("Color for the highlighted text")]
    [SerializeField] private ToastColor highlightColor = ToastColor.Yellow;

    [Header("Filter")]
    [Tooltip("Only trigger for objects with this tag")]
    [SerializeField] private string requiredTag = "Player";

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if already triggered
        if (triggerOnce && hasTriggered)
            return;

        // Check tag filter
        if (!string.IsNullOrEmpty(requiredTag) && !collision.CompareTag(requiredTag))
            return;

        // Build the message
        string finalMessage = message;

        // Add highlighting if specified
        if (!string.IsNullOrEmpty(highlightedText) && message.Contains(highlightedText))
        {
            string highlighted = ToastManager.Highlight(highlightedText, highlightColor);
            finalMessage = message.Replace(highlightedText, highlighted);
        }

        // Show the toast
        ToastManager.Show(finalMessage, duration);

        // Mark as triggered
        hasTriggered = true;

        // Optionally destroy the trigger
        if (triggerOnce)
        {
            Destroy(gameObject, 0.1f);
        }
    }

    // Visualize the trigger zone in the editor
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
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
    }
}