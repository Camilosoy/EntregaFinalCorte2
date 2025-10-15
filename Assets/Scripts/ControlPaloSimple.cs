using UnityEngine;

public class ControlTaco : MonoBehaviour
{
    // --- Referencias y Parámetros ---
    
    // ASIGNAR EN EL INSPECTOR: El Rigidbody de la Bola Blanca.
    public Rigidbody bolaBlancaRb; 
    
    // ASIGNAR EN EL INSPECTOR: El Transform del modelo 3D del palo (el hijo).
    public Transform paloMeshTransform; 

    [Header("Control de Movimiento")]
    // Invertir el signo de sensibilidadRaton en el Inspector si es necesario.
    public float sensibilidadRaton = 3f; 
    // Invertir el signo de velocidadRetroceso en el Inspector si es necesario.
    public float velocidadRetroceso = 2f; 
    
    [Header("Parámetros de Disparo")]
    public float radioOrbita = 1.5f;         
    public float maxRetroceso = 0.5f;        
    public float fuerzaMaximaGolpe = 25f;    
    public float umbralDeParada = 0.1f;      

    // --- Variables Internas de Estado ---
    private float rotacionInicialX; 
    private float rotacionInicialZ;
    private float anguloActual;
    private float retrocesoActual = 0f;
    private float fuerzaAplicada = 0f;
    private bool esperandoDisparo = false;
    private Vector3 direccionDisparoGuardada; 

    void Start()
    {
        if (bolaBlancaRb == null || paloMeshTransform == null)
        {
            Debug.LogError("Faltan referencias en el Inspector (Bola Blanca o Palo Mesh).");
            return;
        }
        
        // Capturar y preservar la inclinación X y Z del palo desde el editor.
        rotacionInicialX = paloMeshTransform.localEulerAngles.x;
        rotacionInicialZ = paloMeshTransform.localEulerAngles.z;
        
        // Inicializar el ángulo Y con la rotación actual del pivote/palo.
        anguloActual = transform.localEulerAngles.y;
        if (anguloActual > 180f) { anguloActual -= 360f; }
        anguloActual = Mathf.Clamp(anguloActual, -90f, 90f); 

        // Asegurar que el palo esté en la posición de inicio (radio).
        paloMeshTransform.localPosition = new Vector3(0, paloMeshTransform.localPosition.y, radioOrbita);
    }

    void Update()
    {
        if (bolaBlancaRb == null || paloMeshTransform == null) return;
        
        // El pivote sigue a la bola en cada frame
        transform.position = bolaBlancaRb.position;

        if (bolaBlancaRb.linearVelocity.magnitude < umbralDeParada)
        {
            paloMeshTransform.gameObject.SetActive(true);
            ManejarRotacion();  
            ManejarRetroceso(); 
            
            if (Input.GetKeyUp(KeyCode.Space))
            {
                PrepararDisparo();
            }
        }
        else
        {
            paloMeshTransform.gameObject.SetActive(false);
        }
    }
    
    void FixedUpdate()
    {
        if (esperandoDisparo)
        {
            EjecutarDisparo();
        }
    }

    // --- Lógica de Control ---

    void ManejarRotacion()
    {
        float movimientoRatonX = Input.GetAxis("Mouse X");
        
        // CORRECCIÓN: Se invierte la rotación al usar resta (-=)
        anguloActual -= movimientoRatonX * sensibilidadRaton; 
        
        anguloActual = Mathf.Clamp(anguloActual, -90f, 90f); 

        // Preserva la rotación X y Z inicial
        transform.localRotation = Quaternion.Euler(rotacionInicialX, anguloActual, rotacionInicialZ);
    }

    void ManejarRetroceso()
    {
        float inputVertical = Input.GetAxis("Vertical"); 

        // CORRECCIÓN: Se invierte el retroceso al usar resta (-=)
        retrocesoActual -= inputVertical * velocidadRetroceso * Time.deltaTime; 

        retrocesoActual = Mathf.Clamp(retrocesoActual, 0f, maxRetroceso);

        float posicionZLocal = radioOrbita - retrocesoActual;

        // Aplicar la nueva posición al hijo (el palo)
        paloMeshTransform.localPosition = new Vector3(0, paloMeshTransform.localPosition.y, posicionZLocal);
    }

    void PrepararDisparo()
    {
        fuerzaAplicada = (retrocesoActual / maxRetroceso) * fuerzaMaximaGolpe;

        // GUARDAR LA DIRECCIÓN CORRECTA antes de aplicar la fuerza
        direccionDisparoGuardada = transform.forward;
        
        esperandoDisparo = true;
        retrocesoActual = 0f;
    }

    void EjecutarDisparo()
    {
        // Usar la dirección guardada
        bolaBlancaRb.AddForce(direccionDisparoGuardada * fuerzaAplicada, ForceMode.Impulse);

        esperandoDisparo = false;
        
        // Ocultar el palo (en lugar de destruir, para que pueda reaparecer)
        paloMeshTransform.gameObject.SetActive(false); 
        
        // Opcional: Si quieres DESTRUIRLO, usa: Destroy(gameObject);
    }
}