
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 100;
    public int vidaActual;

    [Header("UI")]
    public Slider barraVida;
    public GameObject gameOverPanel;

    [Header("Audio")]
    public AudioClip sonidoMuerte; 
    public AudioClip sonidoDanio; 
    private AudioSource audioSource; 

    private bool isDead = false;

    void Start()
    {
        vidaActual = vidaMaxima;

        
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0.7f;

        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaActual;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (barraVida != null)
        {
            barraVida.value = vidaActual;
        }
    }

    public void RecibirDanio(int cantidad)
    {
        if (isDead) return;

        vidaActual -= cantidad;
        vidaActual = Mathf.Max(0, vidaActual);

        Debug.Log(" Jugador recibió " + cantidad + " de daño. Vida: " + vidaActual + "/" + vidaMaxima);

        
        if (sonidoDanio != null && audioSource != null && vidaActual > 0)
        {
            audioSource.PlayOneShot(sonidoDanio);
        }

        if (vidaActual <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log(" JUGADOR MUERTO - Mostrando Game Over...");

        
        if (sonidoMuerte != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoMuerte);
        }

        
        WeaponController weapon = GetComponentInChildren<WeaponController>();
        if (weapon != null)
        {
            weapon.enabled = false;
        }

        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Invoke("RestartLevel", 2f); 
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log(" CONTACTO DIRECTO CON ENEMIGO");
            RecibirDanio(20);
        }
    }
}