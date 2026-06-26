using UnityEngine;


public class Obstacle2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float spawnX  =  12f;  
    [SerializeField] private float despawnX = -12f;   
    [SerializeField] private float speed  =  6f;    

    [Header("Perspective Scale")]
    [SerializeField] private float baseScale = 0.3f; 
    [SerializeField] private float maxScale = 1.2f;  

   
    [HideInInspector] public int  lane = 1;
    [HideInInspector] public bool isHigh = false;   

    private Vector2 _pos;
    private float  _travelWidth; 

    
    public float CurrentX => _pos.x;

    
    private void Start()
    {
        _pos = transform.position;
        _pos.x = spawnX;
        _travelWidth = spawnX - despawnX; 
        transform.position = new Vector3(_pos.x, _pos.y, 0f);
    }

    
    private void Update()
    {
        ScrollLeft();
        ApplyPerspectiveScale();

        if (_pos.x < despawnX)
            Destroy(gameObject);
    }

    
    private void ScrollLeft()
    {
        float delta = speed * Time.deltaTime;       
        _pos.x  = _pos.x - delta;             
        transform.position = new Vector3(_pos.x, _pos.y, 0f);
    }

    
    private void ApplyPerspectiveScale()
    {
        
        float t = (_pos.x - despawnX) / _travelWidth; 
        t = 1f - t;                           

        t = Mathf.Clamp01(t);

       
        float easedT = t * t;                           
        float s = baseScale + ((maxScale - baseScale) * easedT);  

        transform.localScale = new Vector3(s, s, 1f);
    }

    
    public void Initialise(int assignedLane, float laneY, float moveSpeed, bool high = false)
    {
        lane = assignedLane;
        isHigh = high;
        speed = moveSpeed;

        _pos = new Vector2(spawnX, laneY);
        transform.position = new Vector3(_pos.x, _pos.y, 0f);
    }
}
