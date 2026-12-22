using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkingSpeed = 5;
    [SerializeField] private float bikeSpeed = 10;
    [SerializeField, Min(1f)] private float skateboardSpeedMultiplier = 1.3f;
    [SerializeField] private SpriteRenderer skateboardVisual;
    [SerializeField] private Sprite skateboardHorizontalSprite;
    [SerializeField] private Sprite skateboardVerticalSprite;
    [SerializeField] private Vector2 skateboardHorizontalOffset = new(0f, -0.04f);
    [SerializeField] private Vector2 skateboardVerticalOffset = new(0f, 0.04f);
    [SerializeField] private float movementThreshold = 0.01f;
    [Space(10)]
    [Tooltip("If false the character can move diagonally.")]
    [SerializeField] private bool fourDirectionMovement = false;
    [Space(10)]
    [Tooltip("If false only horizontal animations are played.")]
    [SerializeField] private bool fourDirectionAnimation = true;

    #region AnimatorHashValues
    private static readonly int HorizontalMovement = Animator.StringToHash("HorizontalMovement");
    private static readonly int VerticalMovement = Animator.StringToHash("VerticalMovement");
    private static readonly int Moving = Animator.StringToHash("Moving");
    private static readonly int PreviousHorizontalMovement = Animator.StringToHash("PreviousHorizontalMovement");
    private static readonly int PreviousVerticalMovement = Animator.StringToHash("PreviousVerticalMovement");
    private static readonly int OnBike = Animator.StringToHash("OnBike");
    #endregion
    
    private Vector2 _movement;
    private Vector2 _previousMovement;
    
    private Rigidbody2D _rb;
    private Animator _animator;
    private CourierMemory memory;

    [SerializeField] private bool _isOnBike = false;
    private bool _isOnSkateboard;
    private float skateCycleTime;
    private bool wasMovingOnSkateboard;
    private const float SkatePushDuration = 0.26f;
    private const float SkateCyclePeriod = 1.15f;

    [SerializeField] private bool _hasBike = false;
    public bool HasBike => _hasBike;
    public bool HasSkateboard => memory != null && memory.HasBoard;
    public bool Cycling => _isOnBike;
    public bool Skating => _isOnSkateboard && HasSkateboard;
    public bool RidesAllowed { get; set; } = true;
    public bool MovingOnStreet => _movement.sqrMagnitude > movementThreshold * movementThreshold;

    public void TuneMovement(float walk, float skate, float bicycle)
    {
        walkingSpeed = Mathf.Max(.1f, walk);
        skateboardSpeedMultiplier = skate / walkingSpeed;
        bikeSpeed = bicycle;
    }

    public void SetBoardArt(SpriteRenderer display, Sprite horizontal, Sprite vertical)
    {
        skateboardVisual = display;
        skateboardHorizontalSprite = horizontal;
        skateboardVerticalSprite = vertical;
    }

    public event Action OnBikeUnlocked;
    public event Action<bool> OnBikeToggled;

    public void UnlockBike()
    {
        if (_hasBike) return;
        _hasBike = true;
        DismountTransport();
        OnBikeUnlocked?.Invoke();
    }

    public void PrepareBorrowedSkateboard()
    {
        DismountTransport();
    }

    public void PutAwaySkateboard()
    {
        if (_isOnSkateboard) DismountTransport();
    }

    public void ResetTransportForMorning()
    {
        _hasBike = false;
        DismountTransport();
    }

    public void DismountTransport()
    {
        _isOnBike = false;
        _isOnSkateboard = false;
        skateCycleTime = 0f;
        wasMovingOnSkateboard = false;
        _movement = Vector2.zero;
        if (skateboardVisual != null)
            skateboardVisual.enabled = false;
        if (_animator != null)
        {
            _animator.SetBool(OnBike, false);
            _animator.SetBool(Moving, false);
        }
    }


    public Vector2 Facing {get; private set;} = Vector2.right;

    private static Vector2 SnapToCardinal(Vector2 v)
    {
        return Mathf.Abs(v.x) >= Mathf.Abs(v.y)
            ? new Vector2(Mathf.Sign(v.x), 0f)
            : new Vector2(0f, Mathf.Sign(v.y)); 
    }
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        memory = GetComponent<CourierMemory>();
        if (skateboardHorizontalSprite == null && skateboardVisual != null)
            skateboardHorizontalSprite = skateboardVisual.sprite;
    }

    private void OnMove(InputValue value)
    {
        _movement = value.Get<Vector2>();
    }

    private void OnToggleBike(InputValue value)
    {
        if (!RidesAllowed || Time.timeScale <= 0f || GameManager.isResetting || !_hasBike) return;

        _isOnBike = !_isOnBike;
        if (_isOnBike) _isOnSkateboard = false;

        _animator.SetBool(OnBike, _isOnBike);
        OnBikeToggled?.Invoke(_isOnBike || _isOnSkateboard);
    }

    private void OnToggleSkateboard(InputValue value)
    {
        if (!RidesAllowed || Time.timeScale <= 0f || GameManager.isResetting || !HasSkateboard) return;

        _isOnSkateboard = !_isOnSkateboard;
        if (_isOnSkateboard) _isOnBike = false;

        _animator.SetBool(OnBike, _isOnBike);
        OnBikeToggled?.Invoke(_isOnBike || _isOnSkateboard);
    }

    private void Update()
    {
        if (fourDirectionMovement)
        {
            if (Math.Abs(_movement.x) > movementThreshold)
            {
                _movement.y = 0;
            }
        }

        if (_movement.sqrMagnitude > movementThreshold * movementThreshold)
        {
            Facing = fourDirectionMovement ? SnapToCardinal(_movement) : _movement.normalized;
        }
    }

    private void FixedUpdate()
    {
        float speed = _isOnBike ? bikeSpeed :
            _isOnSkateboard && memory != null && memory.HasBoard
                ? walkingSpeed * skateboardSpeedMultiplier
                : walkingSpeed;
        float ds = speed * Time.fixedDeltaTime;
        _rb.MovePosition(_rb.position + ds * Vector2.ClampMagnitude(_movement, 1));
    }

    private void LateUpdate()
    {
        bool ridingBoard = _isOnSkateboard && memory != null && memory.HasBoard;
        bool isMoving = _movement.sqrMagnitude > movementThreshold * movementThreshold;
        bool skatePushing = UpdateSkateboardVisual(ridingBoard, isMoving);

        if (fourDirectionAnimation)
        {
            UpdateAnimator(_movement, ridingBoard, skatePushing);
        }
        else
        {
            UpdateAnimatorTwoDirections(_movement);
        }
    }

    private bool UpdateSkateboardVisual(bool ridingBoard, bool isMoving)
    {
        if (skateboardVisual == null) return false;
        skateboardVisual.enabled = ridingBoard;
        if (!ridingBoard)
        {
            skateCycleTime = 0f;
            wasMovingOnSkateboard = false;
            return false;
        }

        if (isMoving)
        {
            if (!wasMovingOnSkateboard)
                skateCycleTime = 0f;
            else
                skateCycleTime = (skateCycleTime + Time.deltaTime) % SkateCyclePeriod;
        }
        else
        {
            skateCycleTime = 0f;
        }
        wasMovingOnSkateboard = isMoving;

        Vector2 dir = isMoving ? _movement : Facing;
        bool vertical = Mathf.Abs(dir.y) > Mathf.Abs(dir.x);

        if (vertical && skateboardVerticalSprite != null)
        {
            skateboardVisual.sprite = skateboardVerticalSprite;
            skateboardVisual.flipX = false;
            skateboardVisual.flipY = dir.y < 0f;
        }
        else if (skateboardHorizontalSprite != null)
        {
            skateboardVisual.sprite = skateboardHorizontalSprite;
            skateboardVisual.flipY = false;
            skateboardVisual.flipX = dir.x < 0f;
        }

        Vector2 baseOffset = vertical ? skateboardVerticalOffset : skateboardHorizontalOffset;
        bool pushing = isMoving && skateCycleTime < SkatePushDuration;
        float bob = isMoving ? Mathf.Sin(Time.time * 16f) * 0.014f : 0f;
        float pushDip = pushing ? -0.015f : 0f;
        skateboardVisual.transform.localPosition = new Vector3(baseOffset.x, baseOffset.y + bob + pushDip, 0f);

        float tilt = 0f;
        if (isMoving)
        {
            if (vertical)
                tilt = -dir.x * 4f + Mathf.Sin(Time.time * 9f) * 1.4f;
            else
                tilt = dir.y * 4f + (pushing ? (dir.x >= 0f ? 2.5f : -2.5f) : Mathf.Sin(Time.time * 9f) * 1.2f);
        }
        skateboardVisual.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
        return pushing;
    }
    
    private void UpdateAnimatorTwoDirections(Vector2 movement)
    {
        bool moving = movement.x!=0 || movement.y!=0;

        if (moving)
        {
            if (movement.y != 0)
            {
                // it is moving vertically so we have to use previous x movement
                _animator.SetFloat(HorizontalMovement,_previousMovement.x);
                print(_previousMovement);
            }
            else
            {
                _animator.SetFloat(HorizontalMovement,movement.x);    
                _previousMovement = movement;
            }
            
        }
        else
        {
            _animator.SetFloat(PreviousHorizontalMovement, _previousMovement.x);
            _animator.SetFloat(PreviousVerticalMovement, 0f);
        }

        _animator.SetBool(Moving,moving);
    }

    private void UpdateAnimator(Vector2 movement, bool ridingBoard = false, bool skatePushing = false)
    {
        bool moving = movement.x != 0 || movement.y != 0;

        if (moving)
        {
            _animator.SetFloat(HorizontalMovement, movement.x);
            _animator.SetFloat(VerticalMovement, movement.y);
            _previousMovement = movement;
            if (ridingBoard)
            {
                _animator.SetFloat(PreviousHorizontalMovement, movement.x);
                _animator.SetFloat(PreviousVerticalMovement, movement.y);
            }
        }
        else
        {
            _animator.SetFloat(PreviousHorizontalMovement, _previousMovement.x);
            _animator.SetFloat(PreviousVerticalMovement, _previousMovement.y);
        }

        _animator.SetBool(Moving, ridingBoard ? skatePushing : moving);
    }

    public void Death()
    {
        GetComponent<SpriteRenderer>().enabled = false;
    }
}
