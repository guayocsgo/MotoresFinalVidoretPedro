
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyLife : MonoBehaviour
{
    public int vidaEnemigo = 100;
    public Slider BarraVidaEnemigo;
    public GameObject bloodEffectPrefab;

    public EnemySpawnManager spawnManager;
    public bool canSpawnEnemies = true;

    private bool isDead = false;
    private Animator animator;
    private int vidaMaxima;
    private EnemyAi enemyAi; 

    private void Awake()
    {
        animator = GetComponent<Animator>();
        enemyAi = GetComponent<EnemyAi>(); 
        vidaMaxima = vidaEnemigo;

        ConfigurarSlider();
    }

    void ConfigurarSlider()
    {
        if (BarraVidaEnemigo != null)
        {
            BarraVidaEnemigo.maxValue = vidaMaxima;
            BarraVidaEnemigo.value = vidaEnemigo;
            Debug.Log(" Slider configurado: Max=" + BarraVidaEnemigo.maxValue + ", Value=" + BarraVidaEnemigo.value);
        }
        else
        {
            Debug.LogWarning(" BarraVidaEnemigo NO está asignada en " + gameObject.name);
        }
    }

    private void Update()
    {
        if (BarraVidaEnemigo != null && !isDead)
        {
            BarraVidaEnemigo.value = vidaEnemigo;
        }

        if (vidaEnemigo <= 0 && !isDead)
        {
            Die();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        vidaEnemigo -= damage;
        vidaEnemigo = Mathf.Max(0, vidaEnemigo);

        Debug.Log(" Daño: " + damage + " | Vida: " + vidaEnemigo + "/" + vidaMaxima);

        
        if (enemyAi != null && vidaEnemigo > 0)
        {
            enemyAi.AlRecibirDanio();
        }

        
        if (BarraVidaEnemigo != null)
        {
            BarraVidaEnemigo.value = vidaEnemigo;
        }
        else
        {
            Debug.LogError("Slider NULL en TakeDamage!");
            ConfigurarSlider();
        }

        
        if (bloodEffectPrefab != null)
        {
            Vector3 bloodPosition = transform.position + Vector3.up * 1f;
            GameObject blood = Instantiate(bloodEffectPrefab, bloodPosition, Quaternion.identity);
            ParticleSystem ps = blood.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            Destroy(blood, 2f);
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log(" Enemigo eliminado!");

        if (spawnManager != null)
        {
            spawnManager.OnEnemyDeath(transform.position, canSpawnEnemies);
        }

        
        if (bloodEffectPrefab != null)
        {
            GameObject blood = Instantiate(bloodEffectPrefab, transform.position + Vector3.up * 1f, Quaternion.identity);
            ParticleSystem ps = blood.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var emission = ps.emission;
                emission.SetBurst(0, new ParticleSystem.Burst(0, 30));
            }
            Destroy(blood, 2f);
        }

        
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }

        
        if (BarraVidaEnemigo != null)
        {
            BarraVidaEnemigo.gameObject.SetActive(false);
        }

        
        if (animator != null)
        {
            animator.SetBool("isWalking", false);
        }

        StartCoroutine(DeathAnimation());
    }

    IEnumerator DeathAnimation()
    {
        float duration = 1.5f;
        float elapsed = 0f;
        Vector3 originalScale = transform.localScale;
        Vector3 originalPosition = transform.position;
        Quaternion originalRotation = transform.rotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position = Vector3.Lerp(originalPosition, originalPosition + Vector3.down * 0.5f, t);
            transform.rotation = Quaternion.Lerp(originalRotation, originalRotation * Quaternion.Euler(90, 0, 0), t);
            transform.localScale = Vector3.Lerp(originalScale, originalScale * 0.5f, t);

            yield return null;
        }

        Destroy(gameObject, 1f);
    }
}