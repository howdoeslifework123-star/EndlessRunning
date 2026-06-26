using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerController2D : MonoBehaviour
{

    [Header("Lane Settings")]
    [SerializeField] private float laneHeight      = 2f;   
    [SerializeField] private float laneSwitchSpeed = 8f;    

    private int   _currentLane = 1;
    private float _targetY = 0f;
    private float LaneToY(int lane) => laneHeight * (lane - 1);  


    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 3f;
    [SerializeField] private float jumpDuration = 0.55f;

    private bool  _isJumping  = false;
    private float _jumpTimer  = 0f;
    private float _jumpBaseY  = 0f;   

   
    [Header("HP")]
    public  float maxHP = 100f;
    public  float currentHP = 100f;
    [SerializeField] private float regenPerSec = 1f;
    [SerializeField] private float hitDamage = 5f;
    [SerializeField] private float invincibleTime = 0.5f;
    private float _invincibleTimer = 0f;

 
    [Header("UI")]
    [SerializeField] private Slider hpSlider;
    [SerializeField] private Image hpFill;
    [SerializeField] private TMP_Text hpLabel;
    [SerializeField] private Color colourFull = Color.green;
    [SerializeField] private Color colourLow = Color.red;


    [Header("Animation")]
    [SerializeField] private Animator animator;
    private static readonly int AJump = Animator.StringToHash("Jump");
    private static readonly int AMoveUp = Animator.StringToHash("MoveUp");
    private static readonly int AMoveDown = Animator.StringToHash("MoveDown");
    private static readonly int ARun = Animator.StringToHash("Run");


    private Vector2 _pos;

 
    public bool  IsJumping => _isJumping;
    public int   CurrentLane => _currentLane;
    public float CurrentY => _pos.y;

  
    private void Start()
    {
        _pos = transform.position;
        _targetY = LaneToY(_currentLane);
        _pos.y = _targetY;
        currentHP = maxHP;

        if (animator == null) animator = GetComponent<Animator>();

        RefreshUI();
    }


    private void Update()
    {
        ReadInput();
        SlideLane();
        UpdateJump();
        RegenHP();
        TickInvincibility();
        WriteTransform();
        RefreshUI();
        DriveAnimator();
    }


    private bool _movingUp = false;
    private bool _movingDown = false;

    private void ReadInput()
    {

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            if (_currentLane < 2)
            {
                _currentLane++;
                _targetY = LaneToY(_currentLane);
                _movingUp = true;
                _movingDown = false;

         
                if (_isJumping) CancelJump();
            }
        }


        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            if (_currentLane > 0)
            {
                _currentLane--;
                _targetY = LaneToY(_currentLane);
                _movingDown = true;
                _movingUp = false;

                if (_isJumping) CancelJump();
            }
        }


        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) && !_isJumping)
        {
            BeginJump();
        }
    }

    
    private void SlideLane()
    {
        if (_isJumping) return;  

        float diff = _targetY - _pos.y; 
        float step = diff * (laneSwitchSpeed * Time.deltaTime);  

        if (Mathf.Abs(step) > Mathf.Abs(diff)) step = diff;

        _pos.y = _pos.y + step;  


        if (Mathf.Abs(_targetY - _pos.y) < 0.01f)
        {
            _pos.y = _targetY;
            _movingUp = false;
            _movingDown = false;
        }
    }


    private void BeginJump()
    {
        _isJumping = true;
        _jumpTimer = 0f;
        _jumpBaseY = LaneToY(_currentLane);  
        if (animator) animator.SetTrigger(AJump);
    }

    private void CancelJump()
    {
        _isJumping = false;
        _pos.y = LaneToY(_currentLane);
    }

    private void UpdateJump()
    {
        if (!_isJumping) return;

        _jumpTimer = _jumpTimer + Time.deltaTime;
        float t = _jumpTimer / jumpDuration; 

        if (t >= 1f)
        {
            _isJumping = false;
            _pos.y = _jumpBaseY;
            return;
        }


        float arc = Mathf.Sin(Mathf.PI * t);
        _pos.y = _jumpBaseY + (jumpHeight * arc);
    }

   
    private void RegenHP()
    {
        if (currentHP >= maxHP) return;
        currentHP = currentHP + (regenPerSec * Time.deltaTime);  
        if (currentHP > maxHP) currentHP = maxHP;
    }

    private void TickInvincibility()
    {
        if (_invincibleTimer > 0f)
            _invincibleTimer = _invincibleTimer - Time.deltaTime;  
    }

    public void TakeHit()
    {
        if (_invincibleTimer > 0f) return;

        currentHP = currentHP - hitDamage; 
        _invincibleTimer = invincibleTime;

        if (currentHP <= 0f)
        {
            currentHP = 0f;
            OnPlayerDead();
        }
    }

    private void OnPlayerDead()
    {
        Debug.Log("Player HP reached 0 – trigger Game Over.");
    }


    private void WriteTransform()
    {
        transform.position = new Vector3(_pos.x, _pos.y, 0f);
    }


    private void RefreshUI()
    {
        float ratio = currentHP / maxHP;

        if (hpSlider != null) hpSlider.value = ratio;
        if (hpFill != null) hpFill.color   = Color.Lerp(colourLow, colourFull, ratio);
        if (hpLabel != null) hpLabel.text   = $"HP  {Mathf.CeilToInt(currentHP)} / {(int)maxHP}";
    }


    private void DriveAnimator()
    {
        if (animator == null) return;
        animator.SetBool(ARun, true);
        animator.SetBool(AMoveUp,  _movingUp);
        animator.SetBool(AMoveDown, _movingDown);
    }
}
