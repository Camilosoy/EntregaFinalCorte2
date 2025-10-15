using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    [Header("Wheel Transforms (Visuals)")]
    public Transform frontLeftTransform;
    public Transform frontRightTransform;
    public Transform rearLeftTransform;
    public Transform rearRightTransform;

    [Header("Car Settings")]
    public float motorTorque = 1500f;
    public float maxSteeringAngle = 30f;
    public float normalBrakeForce = 3000f;
    public float handBrakeForce = 5000f;
    public float steerSpeed = 10f;

    private float currentSteerAngle;
    private float currentMotorTorque;
    private float currentBrakeForce;

    private Rigidbody rb;

    [Tooltip("Desplazamiento del Centro de Masa desde el centro geométrico.")]
    public Vector3 centroDeMasaOffset = new Vector3(0f, -0.7f, 0f);

    // ====================================================================================
    // VARIABLES DE AUDIO
    // ====================================================================================

    [Header("Control de Audio")]
    [Tooltip("Arrastra aquí el AudioSource del motor (debe estar en loop)")]
    public AudioSource motorSource;
    [Tooltip("Arrastra aquí el AudioSource del derrape (skid)")]
    public AudioSource skidSource;
    
    public float minPitch = 0.5f;       // Tono mínimo (ralentí)
    public float maxPitch = 2.0f;       // Tono máximo (velocidad tope)
    public float maxSpeed = 100f;       // Velocidad máxima para mapear el Pitch
    public float minSkidSpeed = 5f;     // Velocidad mínima para activar el sonido de derrape

    private bool isSkidding = false;    // Bandera para controlar el estado del derrape sonoro

    // ====================================================================================
    // NUEVAS VARIABLES DE PARTÍCULAS DE DERAPE
    // ====================================================================================

    [Header("Partículas de Derrape")]
    [Tooltip("Arrastra el Prefab del sistema de partículas de humo aquí")]
    public GameObject skidSmokePrefab; 
    [Tooltip("Velocidad mínima para que se vea el humo de derrape")]
    public float minSkidSpeedForSmoke = 5f;

    // Referencias privadas para las instancias de partículas
    private ParticleSystem rearLeftSmoke;
    private ParticleSystem rearRightSmoke;

    // ====================================================================================

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centroDeMasaOffset;

        // Asegura que el motor esté sonando desde el inicio
        if (motorSource != null && !motorSource.isPlaying)
        {
            motorSource.loop = true;
            motorSource.Play();
        }

        // --- INICIALIZACIÓN DE PARTÍCULAS ---
        if (skidSmokePrefab != null)
        {
            if (rearLeftTransform != null)
            {
                // Instanciar el humo en la posición y como hijo de la rueda izquierda
                GameObject leftSmokeObject = Instantiate(skidSmokePrefab, rearLeftTransform.position, Quaternion.identity, rearLeftTransform);
                rearLeftSmoke = leftSmokeObject.GetComponent<ParticleSystem>();
                if (rearLeftSmoke != null) rearLeftSmoke.Stop(); // Asegurarse de que esté detenido al inicio
            }

            if (rearRightTransform != null)
            {
                // Instanciar el humo en la posición y como hijo de la rueda derecha
                GameObject rightSmokeObject = Instantiate(skidSmokePrefab, rearRightTransform.position, Quaternion.identity, rearRightTransform);
                rearRightSmoke = rightSmokeObject.GetComponent<ParticleSystem>();
                if (rearRightSmoke != null) rearRightSmoke.Stop(); // Asegurarse de que esté detenido al inicio
            }
        }
    }

    void Update()
    {
        // LLAMADAS A LAS FUNCIONES DE AUDIO
        HandleMotorSound();
        HandleSkidSound();
    }

    void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
        UpdateWheels();
    }

    // ====================================================================================
    // FUNCIONES DE AUDIO
    // ====================================================================================

    void HandleMotorSound()
    {
        if (motorSource == null) return;

        // Calcula la velocidad actual (en metros por segundo)
        float currentSpeed = rb.linearVelocity.magnitude;

        // Normaliza la velocidad de 0 a 1 (donde 1 es maxSpeed)
        float normalizedSpeed = Mathf.Clamp01(currentSpeed / maxSpeed);

        // Mapea el valor normalizado al rango de tono (pitch)
        float newPitch = Mathf.Lerp(minPitch, maxPitch, normalizedSpeed);

        // Aplica el nuevo tono al AudioSource
        motorSource.pitch = newPitch;
    }

    void HandleSkidSound()
    {
        if (skidSource == null) return;

        bool handBrakeApplied = Input.GetKey(KeyCode.Space);
        float currentSpeed = rb.linearVelocity.magnitude;
        
        bool shouldSkidSoundPlay = handBrakeApplied && currentSpeed > minSkidSpeed;

        if (shouldSkidSoundPlay && !isSkidding)
        {
            skidSource.loop = true;
            skidSource.Play();
            isSkidding = true;
        }
        else if ((!shouldSkidSoundPlay || currentSpeed < 1f) && isSkidding)
        {
            skidSource.Stop();
            skidSource.loop = false;
            isSkidding = false;
        }
    }
    
    // ====================================================================================
    // FUNCIONES EXISTENTES DE CONTROL DEL CARRO
    // ====================================================================================

    void HandleMotor()
    {
        float verticalInput = Input.GetAxis("Vertical");
        currentMotorTorque = verticalInput * motorTorque;

        rearLeftCollider.motorTorque = currentMotorTorque;
        rearRightCollider.motorTorque = currentMotorTorque;
        
        frontLeftCollider.motorTorque = 0f;
        frontRightCollider.motorTorque = 0f;

        ApplyBraking();
    }

    void ApplyBraking()
    {
       bool quiereFrenarNormal = Input.GetKey(KeyCode.LeftControl);
       bool estaAcelerando = (Input.GetAxis("Vertical") != 0);

       float frenoNormal = (quiereFrenarNormal && !estaAcelerando) ? normalBrakeForce : 0f;

       // Lógica de Freno de Mano (Derrape: Space)
       bool frenoDeManoActivo = Input.GetKey(KeyCode.Space);
       // Usamos la misma velocidad mínima para el humo y el sonido para consistencia
       bool carroMoviendoseParaDerrapar = rb.linearVelocity.magnitude > minSkidSpeedForSmoke; 

       if (frenoDeManoActivo) 
       {
           // FRENO DE MANO: Alta fuerza SOLO en las ruedas traseras.
           rearLeftCollider.brakeTorque = handBrakeForce;
           rearRightCollider.brakeTorque = handBrakeForce;
           
           frontLeftCollider.brakeTorque = 0f;
           frontRightCollider.brakeTorque = 0f;
           
           // --- LÓGICA DE CONTROL DE PARTÍCULAS (HUMO DE DERRAPE) ---
           if (carroMoviendoseParaDerrapar)
           {
               if (rearLeftSmoke != null && !rearLeftSmoke.isPlaying) rearLeftSmoke.Play();
               if (rearRightSmoke != null && !rearRightSmoke.isPlaying) rearRightSmoke.Play();
           }
           else // Si el freno de mano está activo pero el carro ya se detuvo o va muy lento
           {
               if (rearLeftSmoke != null && rearLeftSmoke.isPlaying) rearLeftSmoke.Stop();
               if (rearRightSmoke != null && rearRightSmoke.isPlaying) rearRightSmoke.Stop();
           }
           // -----------------------------------------------------------
       }
       else 
       {
           // Freno de Servicio o Cero en las 4 ruedas.
           frontLeftCollider.brakeTorque = frenoNormal;
           frontRightCollider.brakeTorque = frenoNormal;
           rearLeftCollider.brakeTorque = frenoNormal;
           rearRightCollider.brakeTorque = frenoNormal;
           
           // --- LÓGICA DE CONTROL DE PARTÍCULAS (DESACTIVAR) ---
           // Desactivar siempre que el freno de mano NO esté activo
           if (rearLeftSmoke != null && rearLeftSmoke.isPlaying) rearLeftSmoke.Stop();
           if (rearRightSmoke != null && rearRightSmoke.isPlaying) rearRightSmoke.Stop();
           // ----------------------------------------------------
       }
    }

    void HandleSteering()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float targetSteerAngle = horizontalInput * maxSteeringAngle;
        
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteerAngle, Time.deltaTime * steerSpeed);

        frontLeftCollider.steerAngle = currentSteerAngle;
        frontRightCollider.steerAngle = currentSteerAngle;
    }

    void UpdateWheels()
    {
    UpdateSingleWheel(frontLeftCollider, frontLeftTransform);
    UpdateSingleWheel(frontRightCollider, frontRightTransform);
    UpdateSingleWheel(rearLeftCollider, rearLeftTransform);    // <-- CORREGIDO
    UpdateSingleWheel(rearRightCollider, rearRightTransform);
    }

    void UpdateSingleWheel(WheelCollider collider, Transform transform)
    {
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        transform.position = pos;
        transform.rotation = rot;
    }
}