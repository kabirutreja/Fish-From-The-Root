using System.Threading;
using System.Xml.Schema;
using System;
using UnityEngine;

public class fish : MonoBehaviour
{
    [Header("Fish Settings")]
    [SerializeField] private float speed = 1.5f;

     [SerializeField] private float acceleration = 2f;

      [SerializeField] private float speedVariation = 0.25f;

    [Header("Fish Data")]
    [SerializeField] private float weight = 1f;
    [SerializeField] private int points = 10;

    private SpriteRenderer spriteRenderer;

    private int direction;
    private float targetSpeed;
    private float currentSpeed;

    private bool initialized;
    private bool isCaught = false;

    public float Weight => weight;
    public int Points => points;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(
        int movementDirection)
    {
        direction = movementDirection;


        initialized = true;
        targetSpeed = speed + UnityEngine.Random.Range(-speedVariation,speedVariation);
        currentSpeed = 0f;
       // transform.rotation = Quaternion.Euler(0f, 0f, -310f);

        UpdateFacing();
    }
    public void FreezeForCatch()
{
    isCaught = true;
}

public void ReleaseFromCatch()
{
    isCaught = false;
}

    private void Update()
    {
        if (!initialized)
            return;

        Move();
        UpdateSpeed();
    }
    private void UpdateSpeed()
    {
        currentSpeed = Mathf.MoveTowards(currentSpeed,targetSpeed,acceleration*Time.deltaTime);
    }

    private void Move()
    {
        if (isCaught)
    return;
        transform.position +=
            Vector3.right *
            direction *
            speed *
            Time.deltaTime;
    }


    private void UpdateFacing()
    {
        if (spriteRenderer == null)
            return;

        // Change this if your sprite's default facing direction is opposite.
        spriteRenderer.flipX = direction > 0;
        float targetZRotation = (direction > 0) ? -410f : -310f;
        transform.rotation = Quaternion.Euler(0f, 0f, targetZRotation);
    }
}