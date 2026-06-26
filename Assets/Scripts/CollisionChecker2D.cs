using UnityEngine;

public class CollisionChecker2D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController2D player;

    [Header("Hit window (world-units in X)")]
    [SerializeField] private float hitXMin = -0.5f;  
    [SerializeField] private float hitXMax =  0.8f;  

    [Header("Lane tolerance")]
    [SerializeField] private float laneYTolerance = 0.6f; 

    [Header("Jump clearance")]
    [SerializeField] private float jumpClearY = 1.0f;  

    [Header("Hit cooldown")]
    [SerializeField] private float cooldown = 0.4f;
    private float _cooldownTimer = 0f;

  
    private void Update()
    {
        TickCooldown();
        ScanObstacles();
    }

    private void TickCooldown()
    {
        if (_cooldownTimer > 0f)
        _cooldownTimer = _cooldownTimer - Time.deltaTime;  
    }

   
    private void ScanObstacles()
    {
        if (_cooldownTimer > 0f) return;

        Obstacle2D[] obstacles = Object.FindObjectsByType<Obstacle2D>(FindObjectsSortMode.None);

        foreach (Obstacle2D obs in obstacles)
        {
            if (Overlaps(obs))
            {
                player.TakeHit();
                _cooldownTimer = cooldown;
                break;
            }
        }
    }

   
    private bool Overlaps(Obstacle2D obs)
    {
        float playerX = player.transform.position.x;
        float playerY = player.CurrentY;

       
        float obsX   = obs.CurrentX;
        float diffMin = obsX - (playerX + hitXMin);  
        float diffMax = obsX - (playerX + hitXMax);   

        
        
        bool inXRange = (diffMin >= 0f) && (diffMax <= 0f);
        if (!inXRange) return false;

       
        float obsY = obs.transform.position.y;
        float yDiff = obsY - playerY;             
        float yDiffAbs  = Mathf.Abs(yDiff);            

        bool sameLane = yDiffAbs < laneYTolerance;
        if (!sameLane) return false;

      
        bool playerAirborne = (playerY - obs.transform.position.y) > jumpClearY;  

        if (obs.isHigh)
        {
         
            return !playerAirborne;
        }
        else
        {
           
            return !playerAirborne;
        }

      
       
    }
}
