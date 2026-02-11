using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Konfiguracja Ruchu")]
    [Tooltip("Moc silnika - jak szybko startuje")]
    public float acceleration = 20f;

    [Tooltip("Prędkość maksymalna - blokada licznika")]
    public float maxSpeed = 10f;

    [Tooltip("Opór podłoża: 0 = lód, 5 = piasek, 10 = beton")]
    public float groundFriction = 3f;

    [Header("Audio - Silnik")]
    public AudioSource engineSource;

    [Tooltip("Wysokość dźwięku na postoju (startowa)")]
    public float minPitch = 0.8f;

    [Tooltip("Wysokość dźwięku przy maksymalnej prędkości")]
    public float maxPitch = 2.0f;

    [Tooltip("Jak szybko dźwięk reaguje na zmianę prędkości")]
    public float soundSmoothSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movementInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (engineSource != null)
        {
            engineSource.loop = true;
            if (!engineSource.isPlaying) engineSource.Play();
        }
    }

    void Update()
    {
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
        movementInput = movementInput.normalized;

        if (rb != null) rb.linearDamping = groundFriction;

        HandleEngineSound();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (movementInput.magnitude > 0)
        {
            rb.AddForce(movementInput * acceleration);
        }

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void HandleEngineSound()
    {
        if (engineSource == null) return;

        float currentSpeed = rb.linearVelocity.magnitude;
        float speedRatio = currentSpeed / maxSpeed;

        float targetVolume = speedRatio;
        if (currentSpeed < 0.1f) targetVolume = 0f;

        float targetPitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);

        engineSource.volume = Mathf.Lerp(engineSource.volume, targetVolume, Time.deltaTime * soundSmoothSpeed);
        engineSource.pitch = Mathf.Lerp(engineSource.pitch, targetPitch, Time.deltaTime * soundSmoothSpeed);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            StopEnginePhysics();
        }
    }

    public void StopEnginePhysics()
    {
        if (engineSource != null)
        {
            engineSource.Stop();
            engineSource.volume = 0;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.isKinematic = true;
        }

        this.enabled = false;
    }
} 