using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Samurai : MonoBehaviour
{
    public Animator animController;
    public bool onGround = true;
    public int samuraiHealth = 100;
    public TextMeshProUGUI healthText;
    public GameObject hitEffect;
    public GameObject attackEffect;
    public UIManager uimanager;
    public Boss boss;
    public Image endPanelColor;
    public AudioSource music;
    public AudioClip winSound;
    public AudioClip loseSound;
    public Slider samuraiHealthBar;

    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    public int attackDamage = 20;
    public float attackCooldown = 0.5f;
    public float attackRange = 2f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D bossCollider;
    private float moveInput;
    private float buttonMove;
    private float nextAttackTime;
    private bool gameOverStarted = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossCollider = boss.GetComponent<Collider2D>();
    }

    void Start()
    {
        samuraiHealthBar.minValue = 0;
        samuraiHealthBar.maxValue = samuraiHealth;
        samuraiHealthBar.value = samuraiHealth;
    }

    void Update()
    {
        onGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        animController.SetBool("Ground", onGround);

        if (gameOverStarted)
        {
            return;
        }

        if (!uimanager.inGamePanel.activeSelf)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;

        moveInput = buttonMove;
        if (keyboard.aKey.isPressed) moveInput -= 1f;
        if (keyboard.dKey.isPressed) moveInput += 1f;
        moveInput = Mathf.Clamp(moveInput, -1f, 1f);

        animController.SetBool("Run", moveInput != 0f);

        if (moveInput < 0f) spriteRenderer.flipX = true;
        if (moveInput > 0f) spriteRenderer.flipX = false;

        if (keyboard.wKey.wasPressedThisFrame)
        {
            JumpButton();
        }

        if (keyboard.eKey.wasPressedThisFrame) GetAttack();
        if (keyboard.qKey.wasPressedThisFrame) GetAttack2();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void Jump()
    {
        animController.SetTrigger("Jump");
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    public void GetAttack()
    {
        Attack("Attack 1");
    }

    public void GetAttack2()
    {
        Attack("Attack 2");
    }

    void Attack(string triggerName)
    {
        if (gameOverStarted || Time.time < nextAttackTime)
        {
            return;
        }

        nextAttackTime = Time.time + attackCooldown;

        animController.SetTrigger(triggerName);
        TurnAttackEffect();
        PlayEffect(attackEffect);

        HitMinions();

        if (!CanReachBoss())
        {
            return;
        }

        boss.TakeDamage(attackDamage);

        if (boss.IsDead)
        {
            GameOver("YOU WIN", new Color(1f, 0.82f, 0.4f), winSound);
        }
    }

    public void GetHurt()
    {
        TakeDamage(20);
    }

    public void TakeDamage(int damage)
    {
        if (gameOverStarted)
        {
            return;
        }

        samuraiHealth = Mathf.Max(samuraiHealth - damage, 0);
        healthText.text = "Samurai Health: " + samuraiHealth;
        samuraiHealthBar.value = samuraiHealth;
        PlayEffect(hitEffect);

        if (samuraiHealth <= 0)
        {
            animController.SetBool("Death", true);
            GameOver("YOU LOSE", new Color(0.84f, 0.24f, 0.24f), loseSound);
        }
        else
        {
            animController.SetTrigger("Hurt");
        }
    }

    void HitMinions()
    {
        for (int i = Minion.All.Count - 1; i >= 0; i--)
        {
            if (IsInReach(Minion.All[i].transform.position.x))
            {
                Minion.All[i].TakeDamage(attackDamage);
            }
        }
    }

    bool CanReachBoss()
    {
        float targetX = boss.transform.position.x;
        if (bossCollider != null)
        {
            targetX = bossCollider.ClosestPoint(transform.position).x;
        }

        return IsInReach(targetX);
    }

    bool IsInReach(float targetX)
    {
        float distance = targetX - transform.position.x;
        if (Mathf.Abs(distance) < 0.05f)
        {
            return true;
        }

        bool isFacing = spriteRenderer.flipX ? distance < 0f : distance > 0f;
        return isFacing && Mathf.Abs(distance) <= attackRange;
    }

    void TurnAttackEffect()
    {
        if (attackEffect == null)
        {
            return;
        }

        float side = spriteRenderer.flipX ? -1f : 1f;
        Vector3 position = attackEffect.transform.localPosition;
        Vector3 scale = attackEffect.transform.localScale;
        attackEffect.transform.localPosition = new Vector3(Mathf.Abs(position.x) * side, position.y, position.z);
        attackEffect.transform.localScale = new Vector3(Mathf.Abs(scale.x) * side, scale.y, scale.z);
    }

    void PlayEndSound(AudioClip endSound)
    {
        if (music == null)
        {
            return;
        }

        music.Stop();

        if (endSound != null)
        {
            music.PlayOneShot(endSound);
        }
    }

    void PlayEffect(GameObject effect)
    {
        if (effect == null)
        {
            return;
        }

        effect.SetActive(false);
        effect.SetActive(true);
    }

    void GameOver(string message, Color textColor, AudioClip endSound)
    {
        if (gameOverStarted)
        {
            return;
        }

        gameOverStarted = true;
        moveInput = 0f;
        animController.SetBool("Run", false);
        uimanager.gameOverText.text = message;
        StartCoroutine(GameOverDelay(textColor, endSound));
    }

    IEnumerator GameOverDelay(Color textColor, AudioClip endSound)
    {
        yield return new WaitForSeconds(2f);

        uimanager.inGamePanel.SetActive(false);
        endPanelColor.color = new Color(0f, 0f, 0f, 0.75f);
        uimanager.gameOverText.color = textColor;
        uimanager.gameOverPanel.SetActive(true);
        PlayEndSound(endSound);

        samuraiHealthBar.gameObject.SetActive(false);
        boss.healthBar.gameObject.SetActive(false);

        healthText.gameObject.SetActive(false);
        boss.healthText.gameObject.SetActive(false);
    }

    public void MoveButton(float direction)
    {
        buttonMove = direction;
    }

    public void JumpButton()
    {
        if (!gameOverStarted && onGround && rb.linearVelocity.y <= 0.1f)
        {
            Jump();
        }
    }

    public void SamuraiAttack1Button()
    {
        GetAttack();
    }

    public void SamuraiAttack2Button()
    {
        GetAttack2();
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}