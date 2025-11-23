
using System.Collections;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public float FireRange = 200f;
    public LayerMask hittableLayers;
    public Transform cameraPlayerTransform;
    public GameObject bulletHolePrefab;
    public float recoilForce = 5f;
    public Transform weaponMuzzle;
    public GameObject flashEffect;
    public float fireRate = 0.6f;
    public int maxAmmo = 8;
    private float lastTimeShoot = Mathf.NegativeInfinity;
    public float reloadTime = 1.5f;
    public int currentAmmo { get; private set; }

    [Header("Audio")]
    public AudioClip sonidoDisparo; 
    public AudioClip sonidoRecarga; 
    private AudioSource audioSource; 

    private void Awake()
    {
        currentAmmo = maxAmmo;
        EventManager.current.updateBulletsEvent.Invoke(currentAmmo, maxAmmo);

        
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0.5f;
    }

    private void Start()
    {
        cameraPlayerTransform = GameObject.FindGameObjectWithTag("MainCamera").transform;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryShoot();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }
        transform.localPosition = Vector3.Lerp(transform.localPosition, Vector3.zero, Time.deltaTime * 5f);
    }

    private bool TryShoot()
    {
        if (lastTimeShoot + fireRate < Time.time)
        {
            if (currentAmmo >= 1)
            {
                HandleShoot();
                currentAmmo -= 1;
                EventManager.current.updateBulletsEvent.Invoke(currentAmmo, maxAmmo);
                return true;
            }
        }
        return false;
    }

    private void HandleShoot()
    {
       
        if (sonidoDisparo != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoDisparo);
        }

        GameObject flashClone = Instantiate(flashEffect, weaponMuzzle.position, Quaternion.Euler(weaponMuzzle.forward), transform);
        Destroy(flashClone, 0.5f);
        AddRecoil();

        RaycastHit[] hits = Physics.RaycastAll(cameraPlayerTransform.position, cameraPlayerTransform.forward, FireRange);

        Debug.Log(" Disparo realizado - Impactos detectados: " + hits.Length);

        EnemyLife closestEnemy = null;
        RaycastHit closestEnemyHit = new RaycastHit();
        float closestDistance = Mathf.Infinity;

        foreach (RaycastHit hit in hits)
        {
            Debug.Log("  - Impacto en: " + hit.collider.gameObject.name + " (Tag: " + hit.collider.gameObject.tag + ", Layer: " + LayerMask.LayerToName(hit.collider.gameObject.layer) + ")");

            EnemyLife enemy = hit.collider.GetComponent<EnemyLife>();

            if (enemy != null && hit.distance < closestDistance)
            {
                closestEnemy = enemy;
                closestEnemyHit = hit;
                closestDistance = hit.distance;
                Debug.Log("   Enemigo encontrado a distancia: " + hit.distance);
            }
        }

        if (closestEnemy != null)
        {
            Debug.Log("Aplicando daño al enemigo más cercano");

            GameObject bulletHoleClone = Instantiate(bulletHolePrefab, closestEnemyHit.point + closestEnemyHit.normal * 0.001f, Quaternion.LookRotation(closestEnemyHit.normal));
            Destroy(bulletHoleClone, 5f);

            closestEnemy.TakeDamage(10);

            Debug.Log(" Vida del enemigo: " + closestEnemy.vidaEnemigo);
        }
        else
        {
            Debug.Log(" No se impactó ningún enemigo");

            RaycastHit surfaceHit;
            if (Physics.Raycast(cameraPlayerTransform.position, cameraPlayerTransform.forward, out surfaceHit, FireRange, hittableLayers))
            {
                GameObject bulletHoleClone = Instantiate(bulletHolePrefab, surfaceHit.point + surfaceHit.normal * 0.001f, Quaternion.LookRotation(surfaceHit.normal));
                Destroy(bulletHoleClone, 5f);
            }
        }

        lastTimeShoot = Time.time;
    }

    private void AddRecoil()
    {
        transform.Rotate(-recoilForce, 0f, 0f);
        transform.position = transform.position - transform.forward * (recoilForce / 50f);
    }

    IEnumerator Reload()
    {
        Debug.Log("Recargando...");

        
        if (sonidoRecarga != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoRecarga);
        }

        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        EventManager.current.updateBulletsEvent.Invoke(currentAmmo, maxAmmo);
        Debug.Log("Recargado");
    }
}