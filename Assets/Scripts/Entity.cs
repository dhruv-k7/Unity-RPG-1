using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected Collider2D cd;
    protected Animator anim;
    protected SpriteRenderer sr;

    [Header("Health")]
    [SerializeField] private float maxHealth = 1;
    [SerializeField] private float currentHealth;
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float damageFeedbackDuration = .1f;
    private Coroutine damageFeedbackCoroutine;

    [Header("Attack Details")]
    [SerializeField] protected Transform attackPosition;
    [SerializeField] protected float attackRadius;
    [SerializeField] protected LayerMask whatIsTarget;

    [Header("Collioision Details")]
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float groundCheckDistance;
    protected bool isGrounded;

    protected int facingDir = 1;
    protected bool facingRight = true;
    protected bool canMove = true;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cd = GetComponent<Collider2D>();    
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();

        currentHealth = maxHealth;
    }

    void Start()
    {
        
    }

    protected virtual void Update()
    {
        HandleMovement();
        HandleAnimation();
        HandleFlip();
        HandleCollison();
    }

    public virtual void EnableMovement(bool enable)
    {
        canMove = enable;
    }

    public void DamageTargets()
    {
        Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPosition.position, attackRadius, whatIsTarget);
        foreach (Collider2D enemy in enemyColliders)
        {
            enemy.GetComponent<Entity>().TakeDamage();
        }
    }

    private void TakeDamage()
    {
        currentHealth -= 1;
        PlayDamageFeedback();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine != null)
            StopCoroutine(damageFeedbackCoroutine);
        StartCoroutine(DamageFeedbackCoroutine());
    }

    private IEnumerator DamageFeedbackCoroutine()
    {
        Material originalMaterial = sr.material;
        sr.material = damageMaterial;
        yield return new WaitForSeconds(damageFeedbackDuration);
        sr.material = originalMaterial;
    }

    protected virtual void Die()
    {
        anim.enabled = false;
        cd.enabled = false;
        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2 (rb.linearVelocity.x, 15);

        Destroy(gameObject, 3);
    }

    protected void HandleAnimation()
    {
        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    protected virtual void HandleAttack()
    {
        if (isGrounded)
            anim.SetTrigger("attack");
    }

    protected virtual void HandleMovement()
    {
    }

    protected virtual void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && !facingRight)
            Flip();
        else if (rb.linearVelocity.x < 0 && facingRight)
            Flip();
    }

    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
        facingDir *= -1;
    }

    protected virtual void HandleCollison()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));
        if (attackPosition != null)
            Gizmos.DrawSphere(attackPosition.position, attackRadius);
    }

}
