using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    [Header(" Settings ")]
    //[Tooltip ("Это поле отвечает за скорость персонажа")]
    private float speed = 7.5f;
    [Tooltip("Этот персонаж изначально повёрнут направо?")]
    [SerializeField] private bool _facingRight = true;
    [Space(20)]

    [Header(" Ground check for jump ")]
    [Tooltip("С центра какого игрового объекта будет идти проверка на наличие земли?")]
    [SerializeField] private Transform groundCheck;
    [Tooltip("Какой будет радиус невидимого круга, который проверяет наличие земли?")]
    [SerializeField] private float groundRadius = 0.2f;
    [Tooltip("Какой слой будет проверять невидимый круг на наличие?")]
    [SerializeField] private LayerMask groundLayer;
    //[Tooltip ("Какой силы будет прыжок?")]
    private float jumpForce = 10f;

    [SerializeField] private GameObject walkingSource;

    [Header(" Player data ")]
    [SerializeField] private PlayerData playerData;

    [Header("__ Bar __")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private Slider staminaBar;

    [Header("__ Death __")]
    [SerializeField] private UnityEvent onDeath;

    private readonly int maxHealth = 100;
    private readonly int maxStamina = 1000;

    private int yourHealth;
    private int yourStamina;

    private bool _isGrounded;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private Vector2 _moveVelocity;
    private Animator _animator;
    private string _animIsRunning = "isRunning";

    private bool _isRunning = false;
    private bool _isActiveWalkingSound = false;

    private void Start()
    {
        yourHealth = maxHealth;
        yourStamina = maxStamina;

        healthBar.maxValue = maxHealth;
        healthBar.value = yourHealth;

        staminaBar.maxValue = maxStamina;
        staminaBar.value = yourStamina;

        speed = playerData._speed;
        jumpForce = playerData._jumpForce;

        _rb = this.GetComponent<Rigidbody2D>();
        _animator = this.GetComponent<Animator>();
    }

    private void Update()
    {
        _moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), 0f);
        _moveVelocity = _moveInput.normalized * speed;

        if (_moveInput.x == 0) { _animator.SetBool(_animIsRunning, false); _isRunning = false; }
        else { _animator.SetBool(_animIsRunning, true); _isRunning = true; }

        if (_isRunning == true && _isActiveWalkingSound == false && _isGrounded) { _isActiveWalkingSound = true; walkingSource.SetActive(true); }
        else if (_isRunning == false && _isActiveWalkingSound == true) { _isActiveWalkingSound = false; walkingSource.SetActive(false); }

        if (!_facingRight && _moveInput.x > 0) { Flip(); }
        else if (_facingRight && _moveInput.x < 0) { Flip(); }

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded == true) { Debug.Log("Space"); Jump(); }
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (yourStamina > 10)
            {
                speed = playerData._speed * 1.5f;
                yourStamina -= 10;
            }
        }
        else
        {
            speed = playerData._speed;
            if (yourStamina <= maxStamina) { yourStamina += 5; }
        }
        staminaBar.value = yourStamina;

        _rb.linearVelocity = new Vector2(_moveVelocity.x, _rb.linearVelocity.y);

        _isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer
        );
    }

    private void Jump() { _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce); }

    private void Flip()
    {
        _facingRight = !_facingRight;
        Vector3 scale = this.transform.localScale;
        scale.x *= -1;
        this.transform.localScale = scale;
    }

    internal void GetDamage(int damage)
    {
        yourHealth -= damage;
        healthBar.value = yourHealth;

        if (yourHealth <= 0)
        {
            onDeath.Invoke();
        }
    }

    public bool Heal(int healing)
    {
        if (yourHealth >= maxHealth) { return false; }
        else
        {
            yourHealth += healing;
            healthBar.value = yourHealth;
            return true;
        }
    }
}
