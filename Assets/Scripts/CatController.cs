using System.Collections;

using UnityEngine;

public class CatController : MonoBehaviour

{
    [Header("Sounds")]
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioClip hoverSound;

    [Header("References")]

    [SerializeField] private Animator animator;

    [SerializeField] private GameObject outlineObject;

    [Header("Animator States")]

    [SerializeField] private string idleStateName = "Idle";

    [SerializeField] private string attentiveStateName = "Attentive";

    [Header("Idle Actions")]

    [SerializeField] private float idleAnimationInterval = 10f;

    [SerializeField] private string[] idleAnimationTriggers;

    [Header("Click Behaviour")]

    [SerializeField] private string clickAnimationTrigger = "Poke";

    [Header("Hover Detection")]

    [Tooltip("Only objects on these layers can be hovered.")]

    [SerializeField] public LayerMask hoverLayer;

    [Header("Animator Settings")]

    [SerializeField] private int animatorLayer = 0;

    public bool isHovered;
    public bool isFishing = false;

public bool IsHovered => isHovered;
public bool IsFishing => isFishing;

    private Coroutine idleRoutine;

    private void Awake()

    {

        if (animator == null)

        {

            animator = GetComponent<Animator>();

        }

        if (outlineObject != null)

        {

            outlineObject.SetActive(false);

        }

        idleRoutine = StartCoroutine(IdleAnimationLoop());

        //PlayIdle();*

    }

    public void SetFishingActive(bool active)
{
    isFishing = active;

    if (active)
    {
        // Stop any idle behaviour immediately.
        animator.ResetTrigger(idleStateName);

        if (idleAnimationTriggers != null)
        {
            foreach (string trigger in idleAnimationTriggers)
            {
                if (!string.IsNullOrEmpty(trigger))
                    animator.ResetTrigger(trigger);
            }
        }
    }
}

    private void OnDisable()

    {

        if (idleRoutine != null)

        {

            StopCoroutine(idleRoutine);

            idleRoutine = null;

        }

    }

    private void Update()

    {

        CheckMouseHover();

       // if (isHovered && Input.GetMouseButtonDown(0))

       // {

        //    PlayClickAnimation();

       // }

    }

    // ---------------------------------------------------------------------*

   // HOVER DETECTION*

    // ---------------------------------------------------------------------*

    private void CheckMouseHover()

    {

        Vector3 mouseWorldPosition =

            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 mousePosition2D = new Vector2(

            mouseWorldPosition.x,

            mouseWorldPosition.y

        );

        Collider2D hit = Physics2D.OverlapPoint(mousePosition2D, hoverLayer);

        bool currentlyHovered = false;

        if (hit != null)

        {

           // Make sure the collider we hit belongs to this cat.*

            currentlyHovered =

                hit.transform == transform ||

                hit.transform.IsChildOf(transform);

        }

        if (currentlyHovered && !isHovered)

        {

            OnHoverEnter();

        }

        else if (!currentlyHovered && isHovered)

        {

            OnHoverExit();

        }

    }

    private void OnHoverEnter()
{
    isHovered = true;

    SetOutlineVisible(true);
    PlayAttentive();

    if (audioSource != null && hoverSound != null)
    {
        audioSource.PlayOneShot(hoverSound);
    }
}

    private void OnHoverExit()

    {

        isHovered = false;

        SetOutlineVisible(false);

        PlayIdle();

    }

   // ---------------------------------------------------------------------*

    // RANDOM IDLE ANIMATIONS*

    // ---------------------------------------------------------------------*

    private IEnumerator IdleAnimationLoop()

    {

        while (true)

        {

            yield return new WaitForSeconds(idleAnimationInterval);

            if (!isHovered && !isFishing)

            {

                PlayRandomIdleAnimation();

            }

        }

    }

    private void PlayRandomIdleAnimation()

    {

        if (animator == null ||

            idleAnimationTriggers == null ||

            idleAnimationTriggers.Length == 0)

        {

      //     return;*

        }

        int index = Random.Range(0, idleAnimationTriggers.Length);

        string trigger = idleAnimationTriggers[index];

        if (!string.IsNullOrEmpty(trigger))

        {

            animator.SetTrigger(trigger);

        }

    }

   // ---------------------------------------------------------------------*

    // ANIMATIONS*

    // ---------------------------------------------------------------------*

    private void PlayIdle()

    {

        if (animator != null)

        {

            animator.SetTrigger(idleStateName);

        }

    }

    private void PlayAttentive()

    {

        if (animator != null)

        {

            animator.SetTrigger(attentiveStateName);

        }

    }

   // ---------------------------------------------------------------------*

    // CLICK*

    // ---------------------------------------------------------------------*

    public void PlayClickAnimation()

    {

        if (animator != null &&

            !string.IsNullOrEmpty(clickAnimationTrigger))

        {

            animator.SetTrigger(clickAnimationTrigger);

        }

    }

    // ---------------------------------------------------------------------*

    // OUTLINE*

    // ---------------------------------------------------------------------*

    private void SetOutlineVisible(bool visible)

    {

        if (outlineObject != null)

        {

            outlineObject.SetActive(visible);

        }

    }

}