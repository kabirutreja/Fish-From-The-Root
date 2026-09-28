using UnityEngine;
using Cainos.InteractivePixelWater;

[RequireComponent(typeof(SpriteRenderer))]
public class MouseWaterInteraction : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Camera used to convert mouse screen position to world position. Defaults to Camera.main.")]
    public Camera mainCamera;

    [Tooltip("Water bodies to check against. Leave empty to auto-find all PixelWater in the scene.")]
    public PixelWater[] waterBodies;

    [Header("Cursor Look")]
    public bool hideHardwareCursor = false;
    public Vector3 normalScale = Vector3.one;
    public Vector3 submergedScale = new Vector3(1.5f, 1.5f, 1.5f);
    public float scaleLerpSpeed = 10f;

    [Header("Ripple / Wave")]
    [Tooltip("Radius of influence the cursor has on the water surface, in world units.")]
    public float rippleRadius = 0.3f;
    [Tooltip("Multiplier applied to vertical mouse speed before feeding it into AddWave.")]
    public float rippleVelocityMul = 1.0f;

    [Header("Splash / Bubble")]
    [Tooltip("Minimum mouse speed (world units/sec) required to trigger a splash on enter/exit.")]
    public float splashMinSpeed = 1.0f;
    public float bubbleDuration = 0.6f;
    public float bubbleBurstCount = 10f;

    [Header("Continuous Underwater Particles (optional)")]
    [Tooltip("A looping Particle System that will play while the mouse is submerged and moving.")]
    public ParticleSystem underwaterTrailParticles;
    public float minMoveSpeedForParticles = 0.5f;

    private SpriteRenderer spriteRenderer;
    private Vector3 lastWorldPos;
    private Vector3 currentVelocity;
    private bool wasSubmerged;
    private PixelWater currentWater;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (mainCamera == null) mainCamera = Camera.main;

        if (waterBodies == null || waterBodies.Length == 0)
        {
            waterBodies = FindObjectsOfType<PixelWater>();
        }

        lastWorldPos = GetMouseWorldPos();

        if (hideHardwareCursor) Cursor.visible = false;
    }

    private void OnDestroy()
    {
        if (hideHardwareCursor) Cursor.visible = true;
    }

    private void Update()
    {
        if (mainCamera == null) return;

        Vector3 worldPos = GetMouseWorldPos();
        worldPos.z = transform.position.z; // preserve our own sorting depth

        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        currentVelocity = (worldPos - lastWorldPos) / dt;
        lastWorldPos = worldPos;

        transform.position = worldPos;

        PixelWater water = FindWaterAt(worldPos);
        bool submerged = water != null;

        // scale the cursor
        Vector3 targetScale = submerged ? submergedScale : normalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, dt * scaleLerpSpeed);

        if (submerged)
        {
            HandleSubmerged(water, worldPos);
        }
        else if (underwaterTrailParticles != null && underwaterTrailParticles.isPlaying)
        {
            underwaterTrailParticles.Stop();
        }

        // enter / exit transitions
        if (submerged && !wasSubmerged)
        {
            OnEnterWater(water, worldPos);
        }
        else if (!submerged && wasSubmerged)
        {
            OnExitWater(currentWater, worldPos);
        }

        wasSubmerged = submerged;
        currentWater = water;
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 screenPos = Input.mousePosition;
        screenPos.z = mainCamera.WorldToScreenPoint(transform.position).z;
        return mainCamera.ScreenToWorldPoint(screenPos);
    }

    private PixelWater FindWaterAt(Vector3 worldPos)
    {
        if (waterBodies == null) return null;

        foreach (var w in waterBodies)
        {
            if (w == null) continue;
            if (worldPos.x < w.LeftPos || worldPos.x > w.RightPos) continue;

            float wavePosY = w.GetWavePos(worldPos.x);
            if (worldPos.y <= wavePosY && worldPos.y >= w.BottomPos)
            {
                return w;
            }
        }
        return null;
    }

    private void HandleSubmerged(PixelWater water, Vector3 worldPos)
    {
        float speed = currentVelocity.magnitude;

        // create a ripple proportional to vertical mouse movement while inside the water
        if (speed > 0.01f)
        {
            water.AddWave(worldPos, rippleRadius, currentVelocity.y * rippleVelocityMul);
        }

        // continuous trail particles while dragging fast enough underwater
        if (underwaterTrailParticles != null)
        {
            if (speed > minMoveSpeedForParticles)
            {
                underwaterTrailParticles.transform.position = worldPos;
                if (!underwaterTrailParticles.isPlaying) underwaterTrailParticles.Play();
            }
            else if (underwaterTrailParticles.isPlaying)
            {
                underwaterTrailParticles.Stop();
            }
        }
    }

    private void OnEnterWater(PixelWater water, Vector3 worldPos)
    {
        water.AddBubble(worldPos, bubbleDuration, bubbleBurstCount);

        float speed = currentVelocity.magnitude;
        if (speed > splashMinSpeed)
        {
            water.AddSplash(worldPos, rippleRadius * 2f, speed);
        }
    }

    private void OnExitWater(PixelWater water, Vector3 worldPos)
    {
        if (water == null) return;

        float speed = currentVelocity.magnitude;
        if (speed > splashMinSpeed)
        {
            water.AddSplash(worldPos, rippleRadius * 2f, speed);
        }
    }
}