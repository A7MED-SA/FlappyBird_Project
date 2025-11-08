using UnityEngine;

public class Column : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<BirdMove>() != null)
        {
            GameController.instance.birdScore();
        }
    }
}
