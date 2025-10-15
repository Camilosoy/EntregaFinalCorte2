using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    // Ya no necesitas la referencia a MainMenu aquí
    public GameManager miGameManager;
    
    void Start()
    {
        // En un juego, al iniciar siempre reanudamos o iniciamos en estado 'jugando'
        Time.timeScale = 1f; 
        
        // Asegúrate de que el GameManager sepa que el juego no está pausado y el ratón está oculto al inicio.
        if (miGameManager != null)
        {
             miGameManager.estarPausado = false; 
             // Si el ratón está visible (true), lo alterna a invisible (false)
             if (miGameManager.RatonVisible)
             {
                 miGameManager.MouseVisible(); 
             }
             // Asegura que el menú esté oculto
             if (miGameManager.MainMenu != null)
             {
                 miGameManager.MainMenu.SetActive(false);
             }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // El PlayerController solo llama a la función central del GameManager
            miGameManager.PausarJuego();
        }
    }
    // La función TogglePause se ha eliminado de aquí
}