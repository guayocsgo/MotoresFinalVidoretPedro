
using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 20f;
    public float stopDistance = 2f;

    [Header("Ataque")]
    public int danioAtaque = 10;
    public float tiempoEntreAtaques = 1f;
    private float ultimoAtaque = 0f;

    private NavMeshAgent agent;
    private EnemyLife enemyLife;
    private Animator animator;
    private Rigidbody rb;
    private PlayerHealth playerHealth; 

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyLife = GetComponent<EnemyLife>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                Debug.LogError("No se encontró PlayerHealth en el jugador!");
            }
        }

        if (animator == null)
        {
            Debug.LogWarning("No se encontró Animator en el enemigo!");
        }

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 10f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
            agent.Warp(hit.position);
        }
        else
        {
            Debug.LogError("¡El enemigo " + gameObject.name + " está muy lejos del NavMesh!");
        }

        agent.acceleration = 12f;
        agent.angularSpeed = 200f;
        agent.stoppingDistance = stopDistance;
        agent.autoBraking = true;
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        agent.avoidancePriority = 50;
        agent.radius = 0.3f;
    }

    void Update()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
        {
            return;
        }

        if (enemyLife.vidaEnemigo <= 0)
        {
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
            }
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < detectionRange)
        {
            if (distance > stopDistance)
            {
                
                if (agent.isStopped)
                {
                    agent.isStopped = false;
                }

                agent.SetDestination(player.position);

                if (animator != null)
                {
                    animator.SetBool("isWalking", true);
                }

                RotateTowardsPlayer();

                if (agent.velocity.magnitude < 0.5f && agent.remainingDistance > stopDistance + 1f)
                {
                    agent.ResetPath();

                    Vector3 direccionJugador = (player.position - transform.position).normalized;
                    Vector3 puntoIntermedio = transform.position + direccionJugador * 2f;

                    NavMeshHit hit;
                    if (NavMesh.SamplePosition(puntoIntermedio, out hit, 3f, NavMesh.AllAreas))
                    {
                        agent.SetDestination(hit.position);
                    }
                }
            }
            else
            {
                
                agent.isStopped = true;

                if (animator != null)
                {
                    animator.SetBool("isWalking", false);
                }

                RotateTowardsPlayer();

                
                if (Time.time >= ultimoAtaque + tiempoEntreAtaques)
                {
                    AtacarJugador();
                    ultimoAtaque = Time.time;
                }
            }
        }
        else
        {
            agent.isStopped = true;

            if (animator != null)
            {
                animator.SetBool("isWalking", false);
            }
        }
    }

    
    void AtacarJugador()
    {
        if (playerHealth != null)
        {
            playerHealth.RecibirDanio(danioAtaque);
            Debug.Log(" Enemigo atacó al jugador causando " + danioAtaque + " de daño");
        }
        else
        {
            Debug.LogError("PlayerHealth no encontrado!");
        }
    }

    void RotateTowardsPlayer()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;

        if (direction.x > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (agent != null && agent.isOnNavMesh && !agent.isStopped)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance < detectionRange && distance > stopDistance)
            {
                agent.isStopped = false;
            }
        }
    }

    public void AlRecibirDanio()
    {
        if (agent != null && agent.isOnNavMesh)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance < detectionRange && distance > stopDistance)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}