using UnityEngine;

public class ObstacleSpawner2D : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] obstaclePrefabs;

    [Header("Lanes")]
    [SerializeField] private float laneHeight = 2f;


    [Header("Spawn timing")]
    [SerializeField] private float minInterval = 0.8f;
    [SerializeField] private float maxInterval = 2.2f;

    [Header("Speed ramp")]
    [SerializeField] private float initialSpeed = 6f;
    [SerializeField] private float speedIncrement = 0.4f;
    [SerializeField] private float maxSpeed = 18f;
    private float _speed;
    private float _rampTimer = 0f;
    private const float RampEvery = 10f;   

    [Header("High obstacle chance")]
    [Range(0f, 1f)]
    [SerializeField] private float highChance = 0.3f;

    private float _spawnTimer = 0f;
    private float _nextInterval  = 1f;

    private float LaneToY(int lane) => laneHeight * (lane - 1);  


    private void Start()
    {
        _speed = initialSpeed;
        _nextInterval  = Random.Range(minInterval, maxInterval);
    }


    private void Update()
    {
        RampSpeed();
        TickSpawn();
    }

 
    private void RampSpeed()
    {
        _rampTimer = _rampTimer + Time.deltaTime;      
        if (_rampTimer >= RampEvery)
        {
            _rampTimer = _rampTimer - RampEvery;        
            _speed  = _speed + speedIncrement;       
            if (_speed > maxSpeed) _speed = maxSpeed;
        }
    }


    private void TickSpawn()
    {
        _spawnTimer = _spawnTimer + Time.deltaTime;   
        if (_spawnTimer >= _nextInterval)
        {
            _spawnTimer = _spawnTimer - _nextInterval;  
            _nextInterval = Random.Range(minInterval, maxInterval);
            Spawn();
        }
    }

    private void Spawn()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("ObstacleSpawner2D: assign prefabs in Inspector!");
            return;
        }

        int  lane = Random.Range(0, 3);
        float laneY = LaneToY(lane);
        bool high = Random.value < highChance;

        int idx = Random.Range(0, obstaclePrefabs.Length);
        GameObject go  = Instantiate(obstaclePrefabs[idx], new Vector3(15f, laneY, 0f), Quaternion.identity);

        Obstacle2D obs = go.GetComponent<Obstacle2D>();
        if (obs != null)
            obs.Initialise(lane, laneY, _speed, high);
    }
}
