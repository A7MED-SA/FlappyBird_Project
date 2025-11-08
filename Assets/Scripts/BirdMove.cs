using UnityEngine;

public class BirdMove : MonoBehaviour
{
    public bool isDead = false;
    private Rigidbody2D rb2d;
    private Animator animator;
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDead)
        {
            if (Input.GetMouseButtonDown(0))
            {
                rb2d.linearVelocity = Vector2.zero;
                rb2d.AddForce(new Vector2(0, 200f));

                animator.SetTrigger("Fly");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Sky"))
            rb2d.linearVelocity = Vector2.zero;
        else
        {
            rb2d.linearVelocity = Vector2.zero;
            isDead = true;
            animator.SetTrigger("Die");
            GameController.instance.birdDead();
        }
            
    }
}
