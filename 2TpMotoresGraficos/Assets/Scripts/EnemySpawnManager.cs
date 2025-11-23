
//using UnityEngine;
//using UnityEngine.UI;

//public class EnemySpawnManager : MonoBehaviour
//{
//    public GameObject enemyPrefab; 
//    public Transform player;
//    public int enemiesToSpawn = 2; 
//    public float spawnRadius = 10f; 
//    public float minDistanceFromPlayer = 5f; 
//    public float spawnHeight = 0.5f;

//    public GameObject victoryPanel; 

//    private int totalEnemiesAlive = 0;
//    private bool firstEnemyKilled = false;

//    private void Start()
//    {

//        totalEnemiesAlive = 1;


//        if (victoryPanel != null)
//        {
//            victoryPanel.SetActive(false);
//        }
//    }


//    public void OnEnemyDeath(Vector3 deathPosition, bool canSpawn)
//    {
//        totalEnemiesAlive--;
//        Debug.Log("Enemigo eliminado. Enemigos restantes: " + totalEnemiesAlive);


//        if (!firstEnemyKilled && canSpawn)
//        {
//            firstEnemyKilled = true;
//            SpawnNewEnemies();
//        }


//        Invoke("CheckVictory", 0.1f);
//    }

//    void SpawnNewEnemies()
//    {
//        if (enemyPrefab == null)
//        {
//            Debug.LogError("ERROR: enemyPrefab NO está asignado en el SpawnManager!");
//            return;
//        }

//        if (player == null)
//        {
//            Debug.LogError("ERROR: player NO está asignado en el SpawnManager!");
//            return;
//        }

//        Debug.Log("Spawneando " + enemiesToSpawn + " nuevos enemigos...");

//        for (int i = 0; i < enemiesToSpawn; i++)
//        {
//            SpawnEnemy(false); 
//        }
//    }

//    void SpawnEnemy(bool canSpawn)
//    {
//        Vector3 spawnPosition = GetRandomSpawnPosition();

//        Debug.Log("Intentando spawnear enemigo en: " + spawnPosition);


//        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

//        if (newEnemy == null)
//        {
//            Debug.LogError("ERROR: No se pudo instanciar el enemigo!");
//            return;
//        }

//        Debug.Log("Enemigo instanciado exitosamente: " + newEnemy.name);


//        totalEnemiesAlive++;


//        EnemyLife enemyLife = newEnemy.GetComponent<EnemyLife>();
//        if (enemyLife != null)
//        {
//            enemyLife.spawnManager = this;
//            enemyLife.canSpawnEnemies = canSpawn; 
//            Debug.Log("EnemyLife configurado - CanSpawn: " + canSpawn);
//        }
//        else
//        {
//            Debug.LogWarning("El prefab del enemigo no tiene el componente EnemyLife!");
//        }

//        EnemyAi enemyAi = newEnemy.GetComponent<EnemyAi>();
//        if (enemyAi != null)
//        {
//            enemyAi.player = player;
//            Debug.Log("EnemyAi configurado con player: " + player.name);
//        }
//        else
//        {
//            Debug.LogWarning("El prefab del enemigo no tiene el componente EnemyAi!");
//        }

//        Debug.Log("✅ Enemigo completamente spawneado en: " + spawnPosition);
//    }

//    void CheckVictory()
//    {
//        Debug.Log("Verificando victoria. Enemigos vivos: " + totalEnemiesAlive);

//        if (totalEnemiesAlive <= 0)
//        {
//            ShowVictory();
//        }
//    }

//    void ShowVictory()
//    {
//        Debug.Log("🎉 ¡VICTORIA! Todos los enemigos han sido eliminados");

//        if (victoryPanel != null)
//        {
//            victoryPanel.SetActive(true);
//        }
//        else
//        {
//            Debug.LogWarning("Victory Panel no está asignado!");
//        }


//        Time.timeScale = 0f;
//    }


//    public void RestartGame()
//    {
//        Time.timeScale = 1f;
//        UnityEngine.SceneManagement.SceneManager.LoadScene(
//            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
//        );
//    }

//    Vector3 GetRandomSpawnPosition()
//    {
//        Vector3 spawnPos = Vector3.zero;
//        int attempts = 0;
//        int maxAttempts = 30;


//        while (attempts < maxAttempts)
//        {

//            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minDistanceFromPlayer, spawnRadius);
//            spawnPos = player.position + new Vector3(randomCircle.x, spawnHeight, randomCircle.y);


//            float distanceToPlayer = Vector3.Distance(new Vector3(spawnPos.x, player.position.y, spawnPos.z), player.position);

//            if (distanceToPlayer >= minDistanceFromPlayer)
//            {
//                return spawnPos;
//            }

//            attempts++;
//        }


//        return player.position + player.forward * minDistanceFromPlayer + player.right * Random.Range(-3f, 3f);
//    }


//    public void SpawnInitialEnemies(int count)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            SpawnEnemy(true); 
//        }
//    }
//}
//using UnityEngine;
//using UnityEngine.UI;

//public class EnemySpawnManager : MonoBehaviour
//{
//    public GameObject enemyPrefab;
//    public Transform player;
//    public int enemiesToSpawn = 2;
//    public float spawnRadius = 10f;
//    public float minDistanceFromPlayer = 5f;
//    public float spawnHeight = 0.5f;

//    public GameObject victoryPanel;

//    private int totalEnemiesAlive = 0;
//    private bool firstEnemyKilled = false;

//    private void Start()
//    {
//        totalEnemiesAlive = 1;

//        if (victoryPanel != null)
//        {
//            victoryPanel.SetActive(false);
//        }
//    }

//    public void OnEnemyDeath(Vector3 deathPosition, bool canSpawn)
//    {
//        totalEnemiesAlive--;
//        Debug.Log("Enemigo eliminado. Enemigos restantes: " + totalEnemiesAlive);

//        if (!firstEnemyKilled && canSpawn)
//        {
//            firstEnemyKilled = true;
//            SpawnNewEnemies();
//        }

//        Invoke("CheckVictory", 0.1f);
//    }

//    void SpawnNewEnemies()
//    {
//        if (enemyPrefab == null)
//        {
//            Debug.LogError("ERROR: enemyPrefab NO está asignado en el SpawnManager!");
//            return;
//        }

//        if (player == null)
//        {
//            Debug.LogError("ERROR: player NO está asignado en el SpawnManager!");
//            return;
//        }

//        Debug.Log("Spawneando " + enemiesToSpawn + " nuevos enemigos...");

//        for (int i = 0; i < enemiesToSpawn; i++)
//        {
//            SpawnEnemy(false);
//        }
//    }

//    void SpawnEnemy(bool canSpawn)
//    {
//        Vector3 spawnPosition = GetRandomSpawnPosition();

//        Debug.Log("Intentando spawnear enemigo en: " + spawnPosition);

//        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

//        if (newEnemy == null)
//        {
//            Debug.LogError("ERROR: No se pudo instanciar el enemigo!");
//            return;
//        }

//        Debug.Log("Enemigo instanciado exitosamente: " + newEnemy.name);

//        // ⭐ NUEVO: Asignar el tag "Enemy" al enemigo spawneado
//        newEnemy.tag = "Enemy";
//        Debug.Log("Tag asignado: " + newEnemy.tag);

//        totalEnemiesAlive++;

//        // Configurar EnemyLife
//        EnemyLife enemyLife = newEnemy.GetComponent<EnemyLife>();
//        if (enemyLife != null)
//        {
//            enemyLife.spawnManager = this;
//            enemyLife.canSpawnEnemies = canSpawn;
//            Debug.Log("EnemyLife configurado - CanSpawn: " + canSpawn);

//            // ⭐ NUEVO: Verificar que el slider esté asignado
//            if (enemyLife.BarraVidaEnemigo == null)
//            {
//                Debug.LogError("⚠️ El enemigo spawneado NO tiene slider asignado!");
//            }
//            else
//            {
//                Debug.Log("✅ Slider asignado correctamente al enemigo spawneado");
//            }
//        }
//        else
//        {
//            Debug.LogWarning("El prefab del enemigo no tiene el componente EnemyLife!");
//        }

//        // Configurar EnemyAi
//        EnemyAi enemyAi = newEnemy.GetComponent<EnemyAi>();
//        if (enemyAi != null)
//        {
//            enemyAi.player = player;
//            Debug.Log("EnemyAi configurado con player: " + player.name);
//        }
//        else
//        {
//            Debug.LogWarning("El prefab del enemigo no tiene el componente EnemyAi!");
//        }

//        Debug.Log("✅ Enemigo completamente spawneado en: " + spawnPosition);
//    }

//    void CheckVictory()
//    {
//        Debug.Log("Verificando victoria. Enemigos vivos: " + totalEnemiesAlive);

//        if (totalEnemiesAlive <= 0)
//        {
//            ShowVictory();
//        }
//    }

//    void ShowVictory()
//    {
//        Debug.Log("🎉 ¡VICTORIA! Todos los enemigos han sido eliminados");

//        if (victoryPanel != null)
//        {
//            victoryPanel.SetActive(true);
//        }
//        else
//        {
//            Debug.LogWarning("Victory Panel no está asignado!");
//        }

//        Time.timeScale = 0f;
//    }

//    public void RestartGame()
//    {
//        Time.timeScale = 1f;
//        UnityEngine.SceneManagement.SceneManager.LoadScene(
//            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
//        );
//    }

//    Vector3 GetRandomSpawnPosition()
//    {
//        Vector3 spawnPos = Vector3.zero;
//        int attempts = 0;
//        int maxAttempts = 30;

//        while (attempts < maxAttempts)
//        {
//            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minDistanceFromPlayer, spawnRadius);
//            spawnPos = player.position + new Vector3(randomCircle.x, spawnHeight, randomCircle.y);

//            float distanceToPlayer = Vector3.Distance(new Vector3(spawnPos.x, player.position.y, spawnPos.z), player.position);

//            if (distanceToPlayer >= minDistanceFromPlayer)
//            {
//                return spawnPos;
//            }

//            attempts++;
//        }

//        return player.position + player.forward * minDistanceFromPlayer + player.right * Random.Range(-3f, 3f);
//    }

//    public void SpawnInitialEnemies(int count)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            SpawnEnemy(true);
//        }
//    }
//}
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Wave
{
    public string waveName = "Oleada 1"; 
    public GameObject enemyPrefab; 
    public int enemyCount = 1; 
    public float delayBeforeWave = 1f; 
}

public class EnemySpawnManager : MonoBehaviour
{
    [Header("Configuración del Jugador")]
    public Transform player;

    [Header("Configuración de Spawn")]
    public float spawnRadius = 10f;
    public float minDistanceFromPlayer = 5f;
    public float spawnHeight = 0.5f;

    [Header("Oleadas")]
    public Wave[] waves; 

    [Header("UI")]
    public GameObject victoryPanel;
    public Text waveText; 

    private int totalEnemiesAlive = 0;
    private int currentWave = 0;

    private void Start()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        
        if (waves == null || waves.Length == 0)
        {
            Debug.LogError(" No hay oleadas configuradas! Añade oleadas en el Inspector.");
            return;
        }

        
        for (int i = 0; i < waves.Length; i++)
        {
            if (waves[i].enemyPrefab == null)
            {
                Debug.LogError(" La oleada " + (i + 1) + " (" + waves[i].waveName + ") NO tiene prefab asignado!");
            }
        }

        
        Invoke("StartFirstWave", waves[0].delayBeforeWave);
    }

    void StartFirstWave()
    {
        SpawnWave(0);
    }

    public void OnEnemyDeath(Vector3 deathPosition, bool canSpawn)
    {
        totalEnemiesAlive--;
        Debug.Log(" Enemigo eliminado. Enemigos restantes: " + totalEnemiesAlive);

        
        if (totalEnemiesAlive <= 0)
        {
            CheckNextWave();
        }
    }

    void CheckNextWave()
    {
        currentWave++; 

        Debug.Log(" " + waves[currentWave - 1].waveName + " completada!");

        
        if (currentWave < waves.Length)
        {
            
            float delay = waves[currentWave].delayBeforeWave;
            Debug.Log(" Siguiente oleada en " + delay + " segundos...");
            Invoke("SpawnNextWave", delay);
        }
        else
        {
            
            Invoke("ShowVictory", 1f);
        }
    }

    void SpawnNextWave()
    {
        SpawnWave(currentWave);
    }

    void SpawnWave(int waveIndex)
    {
        if (waveIndex >= waves.Length)
        {
            Debug.LogError(" Índice de oleada fuera de rango!");
            return;
        }

        Wave currentWaveData = waves[waveIndex];

        
        if (currentWaveData.enemyPrefab == null)
        {
            Debug.LogError(" La oleada " + (waveIndex + 1) + " NO tiene prefab asignado!");
            return;
        }

        if (player == null)
        {
            Debug.LogError(" player NO está asignado!");
            return;
        }

        int enemiesToSpawn = currentWaveData.enemyCount;

        Debug.Log(" " + currentWaveData.waveName + " - Spawneando " + enemiesToSpawn + " x " + currentWaveData.enemyPrefab.name);

        
        if (waveText != null)
        {
            waveText.text = currentWaveData.waveName + " (" + (waveIndex + 1) + "/" + waves.Length + ")";
        }

        
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnEnemy(currentWaveData.enemyPrefab);
        }
    }

    void SpawnEnemy(GameObject enemyPrefab)
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();

        
        UnityEngine.AI.NavMeshHit hit;
        if (UnityEngine.AI.NavMesh.SamplePosition(spawnPosition, out hit, 10f, UnityEngine.AI.NavMesh.AllAreas))
        {
            spawnPosition = hit.position;
        }
        else
        {
            Debug.LogWarning(" No se encontró NavMesh cercano!");
            return;
        }

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        if (newEnemy == null)
        {
            Debug.LogError(" No se pudo instanciar el enemigo!");
            return;
        }

        
        newEnemy.tag = "Enemy";

        totalEnemiesAlive++;

        
        EnemyLife enemyLife = newEnemy.GetComponent<EnemyLife>();
        if (enemyLife != null)
        {
            enemyLife.spawnManager = this;
            enemyLife.canSpawnEnemies = false;

            if (enemyLife.BarraVidaEnemigo == null)
            {
                Debug.LogWarning(" El enemigo " + newEnemy.name + " NO tiene slider asignado!");
            }
        }
        else
        {
            Debug.LogWarning(" El prefab " + enemyPrefab.name + " no tiene componente EnemyLife!");
        }

        
        EnemyAi enemyAi = newEnemy.GetComponent<EnemyAi>();
        if (enemyAi != null)
        {
            enemyAi.player = player;
        }
        else
        {
            Debug.LogWarning(" El prefab " + enemyPrefab.name + " no tiene componente EnemyAi!");
        }

        Debug.Log(" Enemigo spawneado: " + newEnemy.name + " en " + spawnPosition);
    }

    void ShowVictory()
    {
        Debug.Log(" ¡VICTORIA! Todas las oleadas completadas!");

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    Vector3 GetRandomSpawnPosition()
    {
        Vector3 spawnPos = Vector3.zero;
        int attempts = 0;
        int maxAttempts = 30;

        while (attempts < maxAttempts)
        {
            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minDistanceFromPlayer, spawnRadius);
            spawnPos = player.position + new Vector3(randomCircle.x, spawnHeight, randomCircle.y);

            float distanceToPlayer = Vector3.Distance(new Vector3(spawnPos.x, player.position.y, spawnPos.z), player.position);

            if (distanceToPlayer >= minDistanceFromPlayer)
            {
                return spawnPos;
            }

            attempts++;
        }

        return player.position + player.forward * minDistanceFromPlayer + player.right * Random.Range(-3f, 3f);
    }
}