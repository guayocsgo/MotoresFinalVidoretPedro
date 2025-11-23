using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class CinematicManager : MonoBehaviour
{
    [Header("Imágenes de la Cinemática")]
    public Sprite[] imagenesHistoria; 

    [Header("UI Referencias")]
    public Image imagenPantalla; 

    [Header("Configuración")]
    public string escenaSiguiente = "GameScene"; 
    public float tiempoFadeIn = 0.5f;
    public float tiempoFadeOut = 0.5f;
    public KeyCode teclaContinuar = KeyCode.E;

    [Header("Audio (Opcional)")]
    public AudioClip[] sonidosPorImagen;
    public AudioClip musicaFondo;
    private AudioSource audioSource;

    private int indiceActual = 0;
    private bool puedeAvanzar = true;
    private bool cinematicaTerminada = false;

    void Start()
    {
       
        audioSource = gameObject.AddComponent<AudioSource>();

        if (musicaFondo != null)
        {
            audioSource.clip = musicaFondo;
            audioSource.loop = true;
            audioSource.volume = 0.3f;
            audioSource.Play();
        }

        
        if (imagenesHistoria == null || imagenesHistoria.Length == 0)
        {
            Debug.LogError(" No hay imágenes configuradas!");
            return;
        }

        if (imagenPantalla == null)
        {
            Debug.LogError(" No hay imagen de pantalla asignada!");
            return;
        }

        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        
        MostrarImagen(0);

        Debug.Log(" Cinemática iniciada. Presiona E para avanzar, ESC para saltar.");
    }

    void Update()
    {
        if (cinematicaTerminada) return;

        
        if (Input.GetKeyDown(teclaContinuar) && puedeAvanzar)
        {
            AvanzarCinematica();
        }

        
        if (Input.GetMouseButtonDown(0) && puedeAvanzar)
        {
            AvanzarCinematica();
        }

        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SaltarCinematica();
        }
    }

    void AvanzarCinematica()
    {
        indiceActual++;

        if (indiceActual < imagenesHistoria.Length)
        {
            StartCoroutine(TransicionImagen(indiceActual));
        }
        else
        {
            TerminarCinematica();
        }
    }

    void MostrarImagen(int indice)
    {
        if (indice >= imagenesHistoria.Length) return;

        
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        
        if (imagenPantalla != null && imagenesHistoria[indice] != null)
        {
            imagenPantalla.sprite = imagenesHistoria[indice];
            imagenPantalla.color = Color.white;
            Debug.Log(" Mostrando imagen " + (indice + 1) + "/" + imagenesHistoria.Length);
        }

        
        if (sonidosPorImagen != null && sonidosPorImagen.Length > indice && sonidosPorImagen[indice] != null)
        {
            audioSource.PlayOneShot(sonidosPorImagen[indice]);
        }
    }

    IEnumerator TransicionImagen(int nuevoIndice)
    {
        puedeAvanzar = false;

       
        float tiempo = 0;

        while (tiempo < tiempoFadeOut)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, tiempo / tiempoFadeOut);

            if (imagenPantalla != null)
            {
                Color color = imagenPantalla.color;
                imagenPantalla.color = new Color(color.r, color.g, color.b, alpha);
            }

            yield return null;
        }

        
        MostrarImagen(nuevoIndice);

        
        tiempo = 0;
        while (tiempo < tiempoFadeIn)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, tiempo / tiempoFadeIn);

            if (imagenPantalla != null)
            {
                imagenPantalla.color = new Color(1f, 1f, 1f, alpha);
            }

            yield return null;
        }

        puedeAvanzar = true;
    }

    void TerminarCinematica()
    {
        cinematicaTerminada = true;
        Debug.Log(" Cinemática terminada. Cargando juego...");
        StartCoroutine(IrASiguienteEscena());
    }

    IEnumerator IrASiguienteEscena()
    {
        
        if (imagenPantalla != null)
        {
            float tiempo = 0;
            while (tiempo < 1f)
            {
                tiempo += Time.deltaTime;
                Color color = imagenPantalla.color;
                imagenPantalla.color = new Color(color.r, color.g, color.b, Mathf.Lerp(1f, 0f, tiempo));
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.5f);

        
        SceneManager.LoadScene(escenaSiguiente);
    }

    void SaltarCinematica()
    {
        Debug.Log(" Cinemática saltada");
        TerminarCinematica();
    }
}