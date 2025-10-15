using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para gestionar escenas

public class GameManager : MonoBehaviour
{
    // Variables de estado
    public bool estarPausado = false;
    public bool RatonVisible = true;
    
    // Referencia pública al menú para que el GameManager lo pueda activar/desactivar
    [Header("Referencias de UI")]
    public GameObject MainMenu; 
    
    // --- Métodos de Cursor ---
    public void MouseVisible()
    {
        RatonVisible = !RatonVisible;
        Cursor.visible = RatonVisible;
        
        if (RatonVisible)
        {
            Cursor.lockState = CursorLockMode.None; // Desbloqueado (para interactuar con el menú)
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked; // Bloqueado (para jugar)
        }
    }

    // --- Función central de Pausa/Reanudación (Para ESC y Botón Volver) ---
    public void PausarJuego()
    {
        if (MainMenu == null) return; // Chequeo de seguridad

        if (estarPausado)
        {
            // REANUDAR EL JUEGO
            Time.timeScale = 1f;
            AudioListener.pause = false;    
            
            MainMenu.SetActive(false);
            MouseVisible();                 // Oculta el cursor
            
            estarPausado = false;
        }
        else
        {
            // PAUSAR EL JUEGO
            Time.timeScale = 0f;
            AudioListener.pause = true;     
            
            MainMenu.SetActive(true);
            MouseVisible();                 // Muestra el cursor
            
            estarPausado = true;
        }
    }
    
    // ----------------------------------------------------------------------
    // NUEVA FUNCIÓN SOLICITADA: CAMBIAR ESCENA
    // ----------------------------------------------------------------------

    /// <summary>
    /// Carga la escena especificada.
    /// Útil para botones 'Nuevo Juego' o 'Salir'.
    /// </summary>
    /// <param name="nombreEscena">El nombre de la escena a cargar (ej. "MainMenuScene").</param>
    public void CambiarEscena(string nombreEscena)
    {
        // 1. Asegura que el juego esté despausado antes de cargar una nueva escena
        if (estarPausado)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            estarPausado = false;
        }

        // 2. Carga la escena
        SceneManager.LoadScene(nombreEscena);
    }

    /// <summary>
    /// Cierra la aplicación (solo funciona en compilaciones, no en el editor de Unity).
    /// </summary>
    public void SalirJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}