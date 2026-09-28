using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(AudioSource))] // Ensures an AudioSource is attached
public class DraggableObject : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip grabSound;
    [SerializeField] private AudioClip releaseSound;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Camera mainCamera;
    private bool isDragging = false;
    private Vector2 offset;
    private float originalGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        mainCamera = Camera.main;

        // Optional: Disable play on awake so it doesn't make a sound when the game starts
        audioSource.playOnAwake = false; 
    }

    void OnMouseDown()
    {
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        offset = (Vector2)transform.position - mouseWorldPos;

        isDragging = true;

        originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Play the grab sound
        PlaySound(grabSound);
    }

    void FixedUpdate()
    {
        if (isDragging)
        {
            Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 targetPosition = mouseWorldPos + offset;

            rb.MovePosition(targetPosition);
        }
    }

    void OnMouseUp()
    {
        if (isDragging) // Check ensures it only plays if it was actually being dragged
        {
            isDragging = false;
            rb.gravityScale = originalGravity;

            // Play the release sound
            PlaySound(releaseSound);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            // PlayOneShot allows sounds to overlap without cutting each other off
            audioSource.PlayOneShot(clip);
        }
    }
}
