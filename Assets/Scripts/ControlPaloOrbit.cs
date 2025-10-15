using UnityEngine;

public class ControlTacoCompleto : MonoBehaviour
{
    [Header("Referencias")]
    // Referencia al Transform de la Bola Blanca (para posicionamiento del Pivote)
    public Transform bolaBlancaTransform; 
    // Referencia al Rigidbody de la Bola Blanca (para aplicar fuerzas)
    public Rigidbody bolaBlancaRb;          
    // Referencia al modelo 3D del palo de billar (el que se mueve y rota)
    public Transform paloMeshTransform;      

    [Header("Control Orbital")]
    public float sensibilidadRotacion = 25f; // Velocidad de rotación con el ratón
    
    [Header("Control de Disparo")]
    public float velocidadRetroceso = 2f;    // Velocidad con que se carga el tiro
    public float maxRetroceso = 0.5f;        // Distancia máxima que el palo puede retroceder
    public float fuerzaMaximaGolpe = 35f;    // La fuerza máxima aplicada (Impulse)
    public float radioOrbita = 1.5f;         // Distancia constante del pivote a la punta del palo

    [Header("Condiciones")]
    public float umbralDeParada = 0.1f;    // Velocidad para considerar que la bola se detuvo

    // --- Variables Internas ---
    private float anguloActualY;
    private float inclinacionX;
    private float inclinacionZ;
    private float retrocesoActual = 0f;
    
    private bool esperandoDisparo = false; 
    private Vector3 direccionDisparoGuardada; // Guarda la Fuerza * Dirección para FixedUpdate

    void Start()
    {
        // Verificación inicial de referencias
        if (bolaBlancaTransform == null || bolaBlancaRb == null || paloMeshTransform == null)
        {
            Debug.LogError("ERROR: Faltan referencias en el Inspector (Transform, Rigidbody o Palo Mesh).");
            enabled = false;
            return;
        }
        
        // Guardar la inclinación original del pivote para mantener el palo horizontal
        inclinacionX = transform.localEulerAngles.x;
        inclinacionZ = transform.localEulerAngles.z;
        
        // Inicializar la posición del Pivote en la posición de la Bola Blanca
        transform.position = bolaBlancaTransform.position;
        
        // Normalizar el ángulo Y inicial
        anguloActualY = transform.localEulerAngles.y;
        if (anguloActualY > 180f) { anguloActualY -= 360f; }
        
        // Establecer la posición Z inicial del palo (radio de órbita)
        paloMeshTransform.localPosition = new Vector3(0, paloMeshTransform.localPosition.y, radioOrbita);
    }

    // ------------------------------------------------------------------

    void Update()
    {
        // VERIFICACIÓN CRÍTICA: Previene MissingReferenceException si la bola es destruida.
        if (bolaBlancaTransform == null || bolaBlancaRb == null)
        {
            // Si la bola ya no existe (por ejemplo, cayó en un agujero), salimos de Update.
            paloMeshTransform.gameObject.SetActive(false);
            return; 
        }

        // 1. El Pivote siempre sigue la posición de la bola (centro de órbita).
        transform.position = bolaBlancaTransform.position;

        // 2. Controlar la visibilidad y el Input
        if (bolaBlancaRb.linearVelocity.magnitude < umbralDeParada)
        {
            // La bola está detenida: Mostrar el palo y permitir control.
            paloMeshTransform.gameObject.SetActive(true);
            ManejarRotacionOrbital();
            ManejarCarga();
            
            // Detección de Disparo: Al soltar la barra espaciadora
            if (Input.GetKeyUp(KeyCode.Space))
            {
                PrepararDisparo();
            }
        }
        else
        {
            // La bola está en movimiento: Ocultar el palo y resetear la carga.
            paloMeshTransform.gameObject.SetActive(false);
            retrocesoActual = 0f;
        }
    }
    
    // ------------------------------------------------------------------

    void FixedUpdate()
    {
        // Verificación de nulidad en FixedUpdate también es buena práctica.
        if (bolaBlancaRb == null) return;

        // Aplicar la fuerza de disparo solo en el ciclo de física (mejora la precisión)
        if (esperandoDisparo)
        {
            EjecutarDisparo();
        }
    }

    // ------------------------------------------------------------------

    // Controla la órbita de 360 grados con el movimiento horizontal del ratón.
    void ManejarRotacionOrbital()
    {
        float movimientoRatonX = Input.GetAxis("Mouse X");
        
        // Ajustar el ángulo de rotación Y
        anguloActualY -= movimientoRatonX * sensibilidadRotacion; 
        
        // Aplicar la rotación al Pivote, usando la inclinación original X/Z y el ángulo Y calculado.
        transform.localRotation = Quaternion.Euler(inclinacionX, anguloActualY, inclinacionZ);
    }

    // Controla la carga de fuerza con las flechas Arriba/Abajo.
    void ManejarCarga()
    {
        float inputVertical = Input.GetAxis("Vertical"); 

        // Acumular el retroceso: Se mueve en dirección contraria al input para cargar.
        retrocesoActual -= inputVertical * velocidadRetroceso * Time.deltaTime; 

        // Limitar la carga al rango [0, maxRetroceso]
        retrocesoActual = Mathf.Clamp(retrocesoActual, 0f, maxRetroceso);

        // La posición local Z del palo se aleja según la carga.
        float posicionZLocal = radioOrbita + retrocesoActual;

        // Aplicar la nueva posición Z al palo (el hijo).
        paloMeshTransform.localPosition = new Vector3(0, paloMeshTransform.localPosition.y, posicionZLocal);
    }

    void PrepararDisparo()
    {
        // 1. Calcular la Fuerza Real (normalizar el retroceso y multiplicarlo por la fuerza máxima)
        float fuerzaAplicada = (retrocesoActual / maxRetroceso) * fuerzaMaximaGolpe;

        // 2. Capturar la dirección REAL del golpe (opuesta a la dirección 'forward' del pivote).
        // Se invierte el signo aquí para usar AddForce sin el signo negativo.
        direccionDisparoGuardada = -transform.forward * fuerzaAplicada; 
        
        // 3. Activar la bandera para que la fuerza se aplique en FixedUpdate
        esperandoDisparo = true;
        
        // 4. Resetear la posición de carga para el siguiente tiro
        retrocesoActual = 0f;
    }

    void EjecutarDisparo()
    {
        // 1. Aplicar la fuerza de impulso a la bola.
        bolaBlancaRb.AddForce(direccionDisparoGuardada, ForceMode.Impulse);

        // 2. Desactivar la bandera
        esperandoDisparo = false;
        
        // 3. Ocultar el palo inmediatamente después de disparar.
        paloMeshTransform.gameObject.SetActive(false); 
    }
}