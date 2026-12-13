
using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownPlayer : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 4f;
    public float runSpeed = 6f;
    public float frameTime = 0.15f;

    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    public DialogueBox dialogueBox;

    private Vector2 moveInput;
    private Vector2 facingDir = Vector2.down;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite[] currentSprites;

    private int frameIndex = 0;
    private float frameTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        if (moveInput != Vector2.zero)
        {
            facingDir = moveInput;
        }
    }

    void Update()
    {
        // 대화창이 열려 있으면 이동 정지
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            moveInput = Vector2.zero;
        }

        // Shift 키 확인
        bool isRunning = false;

        if (Keyboard.current != null)
        {
            isRunning =
                Keyboard.current.leftShiftKey.isPressed ||
                Keyboard.current.rightShiftKey.isPressed;
        }

        // 걷기 또는 달리기 속도 적용
        float currentSpeed = isRunning ? runSpeed : moveSpeed;

        rb.linearVelocity = moveInput * currentSpeed;

        // 방향에 따른 스프라이트 설정
        if (facingDir.y > 0)
        {
            currentSprites = upSprites;
        }
        else if (facingDir.y < 0)
        {
            currentSprites = downSprites;
        }
        else if (facingDir.x < 0)
        {
            currentSprites = leftSprites;
        }
        else
        {
            currentSprites = rightSprites;
        }

        // 걷기 애니메이션
        if (moveInput != Vector2.zero)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex += 1;

                if (frameIndex >= currentSprites.Length)
                {
                    frameIndex = 0;
                }
            }
        }
        else
        {
            frameIndex = 0;
        }

        if (currentSprites != null && currentSprites.Length > 0)
        {
            sr.sprite = currentSprites[frameIndex];
        }
    }
}
