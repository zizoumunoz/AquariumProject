using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Poop : MonoBehaviour, IClickableObject
{
    [SerializeField] private float sinkSpeed = 0.5f;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sr;
    public bool landed;
    public float dissolveTimer = 10f;

    public SpriteRenderer highlight => sr;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    private void FixedUpdate()
    {
        if (landed) return;
        rb.linearVelocity = Vector2.down * sinkSpeed;
    }

    private void Update()
    {
        if (!landed)
        {
            return;
        }
        dissolveTimer -= Time.deltaTime;
        if (dissolveTimer < 0f)
        {
            Dissolve();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (landed) return;
        if (!collision.gameObject.CompareTag("Bottom")) return;

        landed = true;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    public void Consume()
    {
        Destroy(gameObject);
    }
    public void Dissolve()
    {
        TankDatabase.instance.activeTank.currentAttibutes.algaeLevel =
            Mathf.Min(100, TankDatabase.instance.activeTank.currentAttibutes.algaeLevel + 1);
        Destroy(gameObject);
    }

    public void Click()
    {
        Destroy(gameObject);
    }
    private void OnDestroy()
    {
        MoneyManager.Instance.AddMoney(MoneyManager.Instance.poopIncome);
    }
}