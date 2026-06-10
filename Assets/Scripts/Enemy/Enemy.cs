using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Walk();
    }

    private void Walk() 
    {
        if (transform.localScale.x > 0)
        {
            rb.linearVelocityX = moveSpeed;
        }

        else if (transform.localScale.x < 0)
        {
            rb.linearVelocityX = -moveSpeed;
        }
    }
}
