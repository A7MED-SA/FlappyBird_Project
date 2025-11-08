using UnityEngine;

public class Repeat : MonoBehaviour
{
    private BoxCollider2D boxCollider;
    private float ground;
    void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        ground = boxCollider.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -ground)
        {
            Reposition();
        }

    }
    private void Reposition()
    {
        Vector2 gr = new Vector2(ground * 2f, 0);
        transform.position=(Vector2) transform.position+ gr;
    }
}
