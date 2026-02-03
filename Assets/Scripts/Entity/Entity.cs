using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Entity : MonoBehaviour
{
    [Header("Knock Back Info")]
    public Vector2 knockBackDir;
    public bool isKnocked;

    [Header("Collision Info")]
    public Transform attackCheck;
    public float attackCheckRadius;
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckDistance;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckDistance;
    [SerializeField] protected LayerMask groundLayer;

    [SerializeField] private bool facingRight = true;

    #region Components
    public EntityFX fx { get; private set; }
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public SpriteRenderer sr { get; private set; }
    public CharacterStats stats { get; private set; }
    public CapsuleCollider2D cc { get; private set; }
    #endregion

    public UnityAction onFlipped;               // UI·­×ªÊÂ¼þ
    

    protected virtual void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        fx = GetComponent<EntityFX>();
        stats = GetComponent<CharacterStats>();
        cc = GetComponent<CapsuleCollider2D>();
    }

    public virtual void SlowEntityBy(float _slowPercentage,float _slowDuration)
    {

    }

    public virtual void ReturnDefaultSpeed()
    {
        anim.speed = 1;
    }

    public virtual void DamageVisualEffect()
    {
        StartCoroutine(KnockBack());        // KnockBack Effect
    }

    private IEnumerator KnockBack()
    {
        isKnocked = true;
        rb.velocity = new Vector2(knockBackDir.x * -1 * transform.localScale.x, knockBackDir.y);
        yield return new WaitForSeconds(0.2f);
        isKnocked = false;
    }

    protected virtual void Start()
    {

    }

    protected virtual void Update()
    {

    }

    #region Detection
    public virtual bool IsGroundDetected() => Physics2D.OverlapCircle(new Vector2(groundCheck.position.x, groundCheck.position.y - groundCheckDistance), 0.1f, groundLayer);
    public virtual bool IsWallDetected() => Physics2D.OverlapCircle(new Vector2(wallCheck.position.x + wallCheckDistance * transform.localScale.x, wallCheck.position.y), 0.1f, groundLayer);

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.DrawSphere(new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance), 0.1f);
        Gizmos.DrawSphere(new Vector3(wallCheck.position.x + (wallCheckDistance * transform.localScale.x), wallCheck.position.y), 0.1f);

        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);
    }
    #endregion

    #region SetVelocity
    public virtual void SetVelocity(float _xVelocity, float _yVelocity)
    {
        if (isKnocked) return;

        rb.velocity = new Vector2(_xVelocity, _yVelocity);

        FlipController(_xVelocity);
    }
    #endregion

    #region Flip
    public virtual void Flip()
    {
        facingRight = !facingRight;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);

        onFlipped?.Invoke();
    }

    public virtual void FlipController(float _x)
    {
        if (_x > 0 && !facingRight)
            Flip();
        else if (_x < 0 && facingRight)
            Flip();
    }
    #endregion

    public void MakeTransparent(bool _transparent)
    {
        if (_transparent)
            sr.color = Color.clear;
        else
            sr.color = Color.white;
    }

    public virtual void Die()
    {

    }
}
