using UnityEngine;
using TMPro; // NECESARIO para usar TextMeshPro

public class ManejadorPuntuacion : MonoBehaviour
{
    [Header("UI y Configuración")]
    // Asigna aquí tu objeto TextMeshPro (el campo de texto en pantalla)
    public TextMeshProUGUI textoPuntuacion;

    // El Tag que tienen las bolas (ej: "BolaDeColor" o "BolaNumerada")
    public string tagBolaObjetivo = "Bola"; 
    public string tagbolaBlanca = "bolaBlanca";

    [Header("Valores")]
    public int puntosPorBola = 10;
    
    // Variable privada para almacenar y gestionar el puntaje
    private int puntuacionActual = 0; 

    // -------------------------------------------------------------------

    void Start()
    {
        // Verificar que la referencia al texto esté asignada
        if (textoPuntuacion == null)
        {
            Debug.LogError("ERROR: Asigna el objeto TextMeshProUGUI al script ManejadorPuntuacion.");
        }
        
        // Inicializar el texto en pantalla
        ActualizarTextoPuntuacion();
    }

    // Método llamado cuando algo entra en el Trigger (Is Trigger = true)
    private void OnTriggerEnter(Collider other)
    {
        // 1. Verificar si el objeto que entró tiene el Tag correcto
        if (other.CompareTag(tagBolaObjetivo))
        {
            // 2. Sumar el puntaje
            puntuacionActual += puntosPorBola;

            // 3. Actualizar el texto en la interfaz
            ActualizarTextoPuntuacion();

            // 4. (OPCIONAL pero RECOMENDADO): Eliminar la bola de la escena
            // Esto evita que la misma bola puntúe varias veces si rebota en el agujero.
            Destroy(other.gameObject);

            Debug.Log("Bola embocada! Puntuación actual: " + puntuacionActual);
        }
         // 2. Lógica para Bolas que NO PUNTÚAN pero DEBEN DESTRUIRSE (La Bola Blanca)
        else if (other.CompareTag(tagbolaBlanca))
        {
            // Solo destruye la bola, no se añade código de puntuación aquí.
            Destroy(other.gameObject); 
            
            Debug.Log("Bola Blanca embocada. No suma puntos.");
        }
    }

    // Método para mantener el texto actualizado
    void ActualizarTextoPuntuacion()
    {
        if (textoPuntuacion != null)
        {
            textoPuntuacion.text = "Tu puntacion actual es " + puntuacionActual.ToString();
        }
    }
}