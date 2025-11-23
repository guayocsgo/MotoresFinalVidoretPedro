using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelMenuPrincipal; 
    public GameObject panelOpciones; 

    private void Start()
    {
        
        if (panelMenuPrincipal != null)
        {
            panelMenuPrincipal.SetActive(true);
        }

        if (panelOpciones != null)
        {
            panelOpciones.SetActive(false);
        }
    }

   
    public void Jugar()
    {
        Debug.Log("Iniciando juego...");
        
        SceneManager.LoadScene("Nivel1");
    }

    
    public void AbrirOpciones()
    {
        Debug.Log("Abriendo opciones...");

        if (panelMenuPrincipal != null)
        {
            panelMenuPrincipal.SetActive(false);
        }

        if (panelOpciones != null)
        {
            panelOpciones.SetActive(true);
        }
    }

    
    public void CerrarOpciones()
    {
        Debug.Log("Cerrando opciones...");

        if (panelOpciones != null)
        {
            panelOpciones.SetActive(false);
        }

        if (panelMenuPrincipal != null)
        {
            panelMenuPrincipal.SetActive(true);
        }
    }

    
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}